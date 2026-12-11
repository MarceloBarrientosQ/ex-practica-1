using ClickUp.Platform.u20221e646.Shared.Domain.Model.Entities;

namespace ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;

public class SpaceAudit : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}