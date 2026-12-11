using ClickUp.Platform.u20221e646.Shared.Domain.Repositories;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;

namespace ClickUp.Platform.u20221e646.Spaces.Domain.Repositories;

public interface ISpaceRepository : IBaseRepository<Space>
{
    Task<Space?> FindByIdAsync(SpaceId id, CancellationToken cancellationToken);
}
