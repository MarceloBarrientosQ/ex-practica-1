namespace ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Resources;

/// <summary>
///     Folder returned by the API.
/// </summary>
public record FolderResource(
    int Id,
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);