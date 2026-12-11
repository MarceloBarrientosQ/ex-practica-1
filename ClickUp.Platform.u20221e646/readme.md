# Guía EB1 — Aplicaciones Web (ASP.NET Core + DDD)

Mi receta para el examen final. Base: el **learning center**, que se puede usar como material de referencia.
Ejemplo practicado: **ClickUp** (Space con `GET`, Folder con `POST`, ACL y evento de integración).

---

## 0. Antes de escribir código (minutos 0–10)

1. Leer **todo** el enunciado.
2. Subrayar cada viñeta de *"Como reglas de negocio…"*: cada una tiene que terminar en una línea de código.
3. Escribir en papel la **lista de archivos** por bounded context, siguiendo esta guía.

### Cómo leer el enunciado

| Busco… | Me dice… |
|---|---|
| *"la información que se desea preservar…"* | Las **propiedades del agregado** y las columnas de la tabla |
| El verbo de la operación: agregar, registrar, actualizar, eliminar (`POST`, `PUT`, `DELETE`) | Es un **command** |
| `GET`, obtener, listar, consultar | Es una **query** |
| Lista de "información a preservar" − `id` − auditoría | Los **parámetros del command** |
| *"al momento del request… como string"* | Qué campos llegan como **texto** en el resource (los convierte el assembler) |
| *"emitir… event"*, *"Event Handler"* | Hay un **evento** |
| *"Anti-Corruption Layer (ACL)"* | Un contexto le **pregunta** algo a otro mediante un **facade** |
| *"poblada de forma automática"*, *UseSeeding* | Hay **seeding** |
| *"atributos de auditoría"*, restricción técnica de auditoría | `CreatedAt` y `UpdatedAt` en los aggregate roots |

---

## 1. Base del proyecto (minutos 10–30)

1. **Rider → New Solution → ASP.NET Core Web API**
    - Solution: `eb<NRC>u<código>.API`
    - Project: `<Empresa>.Platform.u<código>`
2. **`.csproj`**: copiar los `PackageReference` del learning center.
    - Borrar los de JWT y BCrypt (`BCrypt.Net-Next`, `System.IdentityModel.Tokens.Jwt`, `JwtBearer`, `Microsoft.IdentityModel.Tokens`).
    - Borrar **todos** los `<EmbeddedResource>` y `<Compile Update>` que mencionen `Iam`, `Profiles` o `Publishing`.
3. **Copiar `Shared`** del learning center.
    - Reemplazar `Acme.Center.Platform` → mi namespace (**⌘ + ⇧ + R**).
    - Si Rider ofrece *Adjust Namespaces*: **Next**.
    - **Borrar `BearerSecuritySchemeTransformer.cs`**: depende de JWT y no compila.
4. **`Program.cs`**: copiar el del learning center y luego:
    - Borrar los `using` y registros de `Iam`, `Profiles` y `Publishing` (incluido `TokenSettings`).
    - Borrar CORS (no entra en el examen).
    - `builder.Services.AddOpenApi();` sin el transformer.
    - `context.Database.Migrate()` → **`context.Database.EnsureCreated()`** (no hacen falta migraciones).
    - `AddLocalization()` y los `using` de `ErrorMessages` y `CommonMessages`: el namespace es el que diga la primera línea de esos archivos.
5. **`AppDbContext`**: borrar los 3 `using` y las 3 líneas `builder.Apply...Configuration()` de los contextos del learning center.
6. **`appsettings.json`**:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "server=localhost;port=3306;user=root;password=XXXX;database=nombre-db"
   }
   ```
7. **Run** → `http://localhost:5191/scalar`. Si abre Scalar vacío, la base está lista.

---

## 2. Receta de un bounded context

Siempre **de adentro hacia afuera**: Domain → Infrastructure → Application → Interfaces → `Program.cs`.

### 2.1 Domain (en este orden: así nunca uso algo que todavía no existe)

| # | Pieza | Carpeta | Notas |
|---|---|---|---|
| 1 | Value objects y enums | `Domain/Model/ValueObjects` | `XxxId` como `readonly record struct ... : IEntityId<int>` |
| 2 | Commands y queries | `Domain/Model/Commands`, `Domain/Model/Queries` | Records. El command lleva tipos del dominio (enum, `DateTime`); los textos van en el resource |
| 3 | Events | Integración → `Shared/Domain/Model/Events`; dominio → `Domain/Model/Events` | Solo si el enunciado lo pide. `class XxxEvent(...) : IEvent` |
| 4 | Aggregate + Audit | `Domain/Model/Aggregates` | Ver 2.2 |
| 5 | Errors | `Domain/Model/Errors` | Ver 2.3 |
| 6 | Repository | `Domain/Repositories` | `interface IXxxRepository : IBaseRepository<Xxx>` |

### 2.2 Aggregate root

```csharp
public partial class Xxx : AggregateRoot      // siempre partial + AggregateRoot
{
    public XxxId Id { get; private set; }
    // propiedades con private set

    protected Xxx() { /* solo para EF */ }

    public Xxx(CreateXxxCommand command)       // crear → constructor que recibe el command
    {
        // validar las reglas del enunciado (throw ArgumentException)
        // asignar propiedades
        // AddDomainEvent(new XxxRegisteredEvent(...));   // solo si el enunciado lo pide
    }

    public void UpdateAlgo(...) { }            // modificar → método, no constructor
}
```

- **Dos constructores, siempre**, en cada clase que es tabla:
    - `protected Xxx()` → lo usa **EF** al leer de la base.
    - `public Xxx(...)` → lo usa **mi código** para crear algo nuevo y válido.
- **Qué va dentro del `protected`:**
    - `string` → `string.Empty`
    - listas → `[]`
    - value object declarado como `record` o `class` → `new Xxx()`
    - `int`, `bool`, `DateTime`, enum, `record struct` → **nada** (nunca son `null`)
- **Campo obligatorio → sin `?`**. Opcional → con `?`.
- **Enum válido:** `if (!Enum.IsDefined(valor)) throw ...`
- **Auditoría** en archivo aparte (`XxxAudit.cs`):
  ```csharp
  public partial class Xxx : IAuditableEntity
  {
      public DateTimeOffset? CreatedAt { get; set; }
      public DateTimeOffset? UpdatedAt { get; set; }
  }
  ```
  No todo agregado la lleva: va **cuando el enunciado la pide** (en ClickUp, todos).
- **Constructores según el command:**

| Command | Dónde lo recibe el agregado |
|---|---|
| Crear | Un **constructor** |
| Modificar | Un **método** del agregado |
| Eliminar | Ninguno: `repository.Remove(...)` en el servicio |

### 2.3 Errors

Se crean cuando una operación **puede fallar por una razón esperable**:
- **Commands** → casi siempre (validaciones, recurso relacionado que no existe).
- **Queries por id** → *NotFound*.
- **Queries de listas** → normalmente no.

```csharp
public static class XxxErrors
{
    public static readonly Error YyyNotFound = Error.NotFound("Xxx.YyyNotFound", "...");
    public static readonly Error InvalidXxx  = Error.Validation("Xxx.InvalidXxx", "...");
}
```

### 2.4 Infrastructure

| Archivo | Contenido |
|---|---|
| `Infrastructure/Persistence/EntityFrameworkCore/Configuration/Extensions/ModelBuilderExtensions.cs` | `ApplyXxxConfiguration(this ModelBuilder builder)` con Fluent API |
| `.../Repositories/XxxRepository.cs` | `class XxxRepository(AppDbContext context) : BaseRepository<Xxx>(context), IXxxRepository` |
| `.../Seeding/XxxSeeder.cs` | **Solo si el enunciado pide datos iniciales** |

Fluent API típico:
```csharp
builder.Entity<Xxx>().HasKey(x => x.Id);
builder.Entity<Xxx>().Property(x => x.Id)
    .HasConversion(new StronglyTypedIdConverter<XxxId, int>(id => id.Value, value => new XxxId(value)))
    .IsRequired().ValueGeneratedOnAdd();
builder.Entity<Xxx>().Property(x => x.Name).IsRequired().HasMaxLength(50);
// value object de un solo valor:
builder.Entity<Xxx>().Property(x => x.CreatedBy)
    .HasConversion(v => v.Value, s => new CreatedBy(s)).IsRequired();
// nombre de columna distinto al de la propiedad:
builder.Entity<Xxx>().Property(x => x.State).HasColumnName("status");
```

**Conectar:**
- `AppDbContext.OnModelCreating` → `builder.ApplyXxxConfiguration();` **antes** de `UseSnakeCaseNamingConvention()` (que ya pone plural y snake_case).
- Seeding en `AppDbContext.OnConfiguring`, debajo del interceptor:
  ```csharp
  builder.UseSeeding((context, _) => XxxSeeder.Seed(context))
         .UseAsyncSeeding((context, _, ct) => XxxSeeder.SeedAsync(context, ct));
  ```
  En el seeder: `if (set.Any()) return;` para no duplicar.
- `Program.cs` → `AddScoped<IXxxRepository, XxxRepository>();`

### 2.5 Application

| Si es… | Interfaz | Implementación |
|---|---|---|
| Query | `Application/QueryServices/IXxxQueryService.cs` | `Application/Internal/QueryServices/XxxQueryService.cs` |
| Command | `Application/CommandServices/IXxxCommandService.cs` | `Application/Internal/CommandServices/XxxCommandService.cs` |
| Handler de evento | — | `Application/Internal/EventHandlers/XxxEventHandler.cs` (no se registra: Cortex lo encuentra solo) |
| Facade que **ofrece** el contexto | `Interfaces/Acl/IXxxContextFacade.cs` | `Application/Acl/XxxContextFacade.cs` |

**`Handle` de un command, siempre 3 pasos:**
1. Validar lo externo (el ACL: ¿existe el recurso del otro contexto?) → si no, `Result<T>.Failure(Errors.XxxNotFound)`.
2. Crear el agregado dentro de `try/catch (ArgumentException)` → `Result<T>.Failure(Error.Validation(...))`.
3. `repository.AddAsync(...)` + `unitOfWork.CompleteAsync(...)` → `Result<T>.Success(entidad)`.

### 2.6 Interfaces

| Archivo | Para qué |
|---|---|
| `Interfaces/Rest/Resources/CreateXxxResource.cs` | Lo que **llega**: sin `id` ni auditoría; enums y fechas como `string` |
| `Interfaces/Rest/Resources/XxxResource.cs` | Lo que **responde**: con `id`, **sin** auditoría |
| `Interfaces/Rest/Transform/CreateXxxCommandFromResourceAssembler.cs` | Resource → command (convierte los strings) |
| `Interfaces/Rest/Transform/XxxResourceFromEntityAssembler.cs` | Entidad → resource |
| `Interfaces/Rest/XxxController.cs` | Endpoints |

Conversiones del assembler:
```csharp
// enum que llega como texto ("PUBLIC"); rechazar números como "1"
if (!Enum.TryParse<EVisibilityType>(value, true, out var v) || !Enum.IsDefined(v) || int.TryParse(value, out _))
    throw new ArgumentException("...");

// fecha con formato fijo
if (!DateTime.TryParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
    throw new ArgumentException("...");
```

Controller:
- `GET` → `Ok(lista.Select(Assembler.ToResourceFromEntity))` → **200**.
- `POST` → `StatusCode(StatusCodes.Status201Created, resource)` → **201**.
- Errores → `problemDetailsFactory.CreateProblemDetails(this, status, (Enum?)null, mensaje)`.
    - *NotFound* → 404; validación → 400.
- XML comments + `/// <remarks>Mi nombre completo</remarks>` en el controller.
- `[EndpointSummary]`, `[EndpointDescription]` y `[ProducesResponseType]` para OpenAPI.

`Program.cs` → registrar query/command services y facades.

---

## 3. Command, query, evento y ACL

- **Query:** lee, no cambia nada (`GET`).
- **Command:** cambia el estado (`POST`, `PUT`, `PATCH`, `DELETE`).
- **El command no es "la información a preservar":** es el *formulario* (la intención y sus datos). El agregado es el *expediente archivado* (con `id` y auditoría).
- **Evento:** solo si alguien más necesita reaccionar y **el enunciado lo pide**. No todo command tiene evento.
    - De **integración** (otro contexto) → en **Shared**.
    - Lo **emite** el agregado (`AddDomainEvent` en el constructor).
    - El **handler** va en el contexto que **reacciona**.
    - El interceptor publica los eventos **justo antes de guardar**: el handler solo modifica el agregado y el mismo `SaveChanges` lo guarda.
- **ACL:** el contexto dueño **ofrece** un facade (`Interfaces/Acl`), el otro lo **consume**. Nunca se usa el repositorio de otro contexto ni sus tipos (Folder guarda `int SpaceId`, no `SpaceId`).

---

## 4. Trampas conocidas (ya me pasaron)

| Síntoma | Causa | Arreglo |
|---|---|---|
| Errores en el `.csproj` | Bloques `<EmbeddedResource>` del learning center | Borrarlos |
| `JwtBearerDefaults` no existe | `BearerSecuritySchemeTransformer.cs` | Borrar el archivo y usar `AddOpenApi()` |
| `Cannot resolve symbol 'CommonMessages'` | Namespace de `Resources` distinto | Usar el de la primera línea del archivo |
| `Ambiguous invocation` en `CreateProblemDetails` | `null` encaja en dos versiones | `(Enum?)null` |
| 500 *Invalid cast from 'Int32' to 'XxxId'* | `FindByIdAsync` y `FindByIdAsNoTrackingAsync` del `BaseRepository` no sirven con ids tipados | Agregar `FindByIdAsync(XxxId id)` propio al repositorio (`FirstOrDefaultAsync(x => x.Id == id)`) |
| No se crea la tabla nueva | `EnsureCreated()` solo crea tablas si la base está vacía | Cambiar el nombre de la base en `appsettings.json` |
| `AddDomainEvent` en rojo | Falta `: AggregateRoot` o `partial` | `public partial class Xxx : AggregateRoot` |
| El evento no compila | Le falta `: IEvent` o el `using` | Revisar los dos |
| 500 en Scalar | Algo explotó | Mirar `fail:` en la consola de Rider: ahí está la causa real |
| Cambios que no aparecen | La API vieja sigue corriendo | Detener (■) y volver a correr |

**Sobre `EnsureCreated` en el examen:** el profesor ejecuta el proyecto con una base nueva, así que a él no le pasa. A mí solo me pasa si agrego un agregado después del primer Run. Para evitarlo: crear todos los agregados antes del primer Run, o cambiar el nombre de la base.

---

## 5. Plan de los 170 minutos

| Minuto | Qué | Rúbrica |
|---|---|---|
| 0–10 | Leer, subrayar reglas, lista de archivos en papel | — |
| 10–30 | Base del proyecto compilando | C01 (2) |
| 30–65 | Primer contexto completo con su endpoint (el más simple primero, normalmente el `GET`) | C03 (4) |
| 65–120 | Segundo contexto con su endpoint y reglas | C02 + C04 (8) |
| 120–145 | ACL y evento | C04 |
| 145–160 | i18n, XML comments, README | C05–C07 |
| 160–170 | **Zip y subir**. Nunca en el último minuto | Todo |

- Si me trabo **más de 10 minutos** en algo: lo salto y sigo.
- **Compilar seguido.** Mejor algo incompleto que funciona que algo perfecto a medias.
- Entrega: `eb<NRC>u<código>.zip`, **solo .zip**.

## 6. Checklist antes de entregar

- [ ] Compila y arranca sin errores.
- [ ] Cada endpoint responde lo esperado en Scalar (200, 201) y rechaza lo inválido (400, 404).
- [ ] Cada viñeta de reglas de negocio tiene su código.
- [ ] URLs en minúsculas y kebab-case (`/api/v1/folders`).
- [ ] Responses sin campos de auditoría.
- [ ] XML comments con `<remarks>` con mi nombre.
- [ ] README.md en inglés: descripción y autor.
- [ ] Nombres en inglés y PascalCase.

## 7. Atajos de Rider (Mac)

| Qué | Atajo |
|---|---|
| Reemplazar en todo el proyecto | ⌘ + ⇧ + R (o Edit → Find → Replace in Files…) |
| Buscar en todo el proyecto | ⌘ + ⇧ + F |
| Ir a un archivo | ⌘ + ⇧ + O |
| Renombrar | F2 o ⇧ + F6 (o clic derecho → Refactor → Rename…) |
| Arreglo rápido / agregar `using` | ⌥ + Enter (Alt + Enter en Windows) |
| Compilar | ⌘ + F9 |

En algunas Mac las teclas F necesitan **fn**.

---

## Pendiente

- [ ] Mensajes de error en inglés y español (`Accept-Language`).
- [ ] README del proyecto.
- [ ] Tarea extra: `POST /api/v1/spaces` con `CreateSpaceCommand`, para practicar un command en Space.
- [ ] **Rehacer todo desde cero con reloj**, sin mirar el código de hoy.