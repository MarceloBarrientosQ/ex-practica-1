using ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;

namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.Commands;

/// <summary>
///     Intention of registering a new folder.
/// </summary>
///
/// El comando no lleva el Id del folder porque este se genera en el momento de la creación y no es necesario que el cliente lo envíe. El Id se genera en el backend y se devuelve al cliente como parte de la respuesta.
/// Y tampoco lleva createdAt y updatedAt porque estos se generan automáticamente en el backend y no es necesario que el cliente los envíe. El backend se encarga de asignar estos valores al momento de crear o actualizar el folder.
public record CreateFolderCommand(
    int SpaceId,
    string Name,
    string Description,
    EVisibilityType VisibilityType,
    string  CreatedBy,
    DateTime GeneratedAt);
