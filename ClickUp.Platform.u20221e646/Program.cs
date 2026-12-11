using Acme.Center.Platform.Resources.Errors;
using Acme.Center.Platform.Resources.Shared;
using ClickUp.Platform.u20221e646.Folders.Application.CommandServices;
using ClickUp.Platform.u20221e646.Folders.Application.Internal.CommandServices;
using ClickUp.Platform.u20221e646.Folders.Domain.Repositories;
using ClickUp.Platform.u20221e646.Folders.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u20221e646.Shared.Domain.Repositories;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Mediator.Cortex.Configuration;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Pipeline.Middleware.Components;
using ClickUp.Platform.u20221e646.Spaces.Application.Acl;
using ClickUp.Platform.u20221e646.Spaces.Application.Internal.QueryServices;
using ClickUp.Platform.u20221e646.Spaces.Application.QueryServices;
using ClickUp.Platform.u20221e646.Spaces.Domain.Repositories;
using ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Alc;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using ProblemDetailsFactory = ClickUp.Platform.u20221e646.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// ProblemDetails and exception handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Database context
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Localization (en, es)
builder.Services.AddLocalization();
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<ProblemDetailsFactory>();

// OpenAPI documentation
builder.Services.AddOpenApi();

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

// Spaces Bounded Context
builder.Services.AddScoped<ISpaceRepository, SpaceRepository>();
builder.Services.AddScoped<ISpaceQueryService, SpaceQueryService>();
builder.Services.AddScoped<ISpacesContextFacade, SpacesContextFacade>();

// Folders Bounded Context
builder.Services.AddScoped<IFolderRepository, FolderRepository>();
builder.Services.AddScoped<IFolderCommandService, FolderCommandService>();

// Mediator
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

// Create the database and its tables on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();