namespace ClickUp.Platform.u20221e646.Shared.Domain.Model.Events;

/// <summary>
///     Integration event emitted when a folder is registered.
/// </summary>
public class FolderRegisteredEvent(int spaceId, string name) : IEvent
{
    public int SpaceId { get; } = spaceId;
    public string Name { get; } = name;
}