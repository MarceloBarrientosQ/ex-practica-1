using ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Transform;

public static class FolderResourceFromEntityAssembler
{
    public static FolderResource ToResourceFromEntity(Folder entity) =>
        new(entity.Id, entity.SpaceId, entity.Name, entity.Description,
            entity.VisibilityType.ToString().ToUpperInvariant(),
            entity.CreatedBy.Value,
            entity.GeneratedAt.ToString(CreateFolderCommandFromResourceAssembler.DateFormat));
}