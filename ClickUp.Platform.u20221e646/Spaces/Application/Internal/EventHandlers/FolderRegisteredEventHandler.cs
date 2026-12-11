using ClickUp.Platform.u20221e646.Shared.Application.Internal.EventHandlers;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Events;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Spaces.Domain.Repositories;

namespace ClickUp.Platform.u20221e646.Spaces.Application.Internal.EventHandlers;

/// <summary>
///     Renames the referenced space when a folder is registered with a different name.
/// </summary>
public class FolderRegisteredEventHandler(
    ISpaceRepository spaceRepository,
    ILogger<FolderRegisteredEventHandler> logger) : IEventHandler<FolderRegisteredEvent>
{
    public async Task Handle(FolderRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        var space = await spaceRepository.FindByIdAsync(new SpaceId(domainEvent.SpaceId), cancellationToken);
        if (space is null || space.Name == domainEvent.Name) return;

        space.UpdateName(domainEvent.Name);
        logger.LogInformation("Space {SpaceId} renamed to {Name}", domainEvent.SpaceId, domainEvent.Name);
    }
}