namespace ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Resources;

/// <summary>
///     Request body to register a folder.
/// </summary>
/// <param name="VisibilityType">PUBLIC, INTERNAL or PRIVATE.</param>
/// <param name="GeneratedAt">Date in the format yyyy-MM-dd HH:mm:ss.</param>
public record CreateFolderResource(
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);