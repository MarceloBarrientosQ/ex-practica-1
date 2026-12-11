using ClickUp.Platform.u20221e646.Folders.Domain.Model.Commands;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Aggregates.Internal;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Events;

namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;

public partial class Folder : AggregateRoot
{
    public FolderId Id { get; private set; }
    public int SpaceId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public EVisibilityType VisibilityType { get; private set; }
    public CreatedBy CreatedBy { get; private set; }
    public DateTime GeneratedAt { get; private set; }

    /// <summary>
    ///  Constructor for EF Core. Do not use directly.
    /// </summary>
    protected Folder()
    {
        Name = string.Empty;
        Description = string.Empty;
        CreatedBy = new CreatedBy();
    }
    
    public Folder(CreateFolderCommand command)
    {
        if (command.SpaceId <= 0) throw new ArgumentException("SpaceId is required.");
        ArgumentException.ThrowIfNullOrWhiteSpace(command.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.Description);
        if (!Enum.IsDefined(command.VisibilityType)) throw new ArgumentException("Invalid visibility type.");
        if (command.GeneratedAt > DateTime.Now) throw new ArgumentException("GeneratedAt cannot be in the future.");

        SpaceId = command.SpaceId;
        Name = command.Name;
        Description = command.Description;
        VisibilityType = command.VisibilityType;
        CreatedBy = new CreatedBy(command.CreatedBy);
        GeneratedAt = command.GeneratedAt;
        
        AddDomainEvent(new FolderRegisteredEvent(SpaceId, Name));
    }
}