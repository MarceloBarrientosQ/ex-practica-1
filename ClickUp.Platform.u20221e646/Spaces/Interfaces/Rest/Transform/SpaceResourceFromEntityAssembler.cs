using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest.Transform;

public static class SpaceResourceFromEntityAssembler
{
    public static SpaceResource ToResourceFromEntity(Space entity) => 
        new(entity.Id, entity.WorkSpaceId, entity.Name, entity.State.ToString().ToUpperInvariant(), entity.ColorTag);
}