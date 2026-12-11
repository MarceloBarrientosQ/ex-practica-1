using ClickUp.Platform.u20221e646.Shared.Domain.Model.Entities;

namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;

public partial class Folder : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}