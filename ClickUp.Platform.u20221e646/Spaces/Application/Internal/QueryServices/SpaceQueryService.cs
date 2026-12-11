using ClickUp.Platform.u20221e646.Spaces.Application.QueryServices;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Queries;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Spaces.Domain.Repositories;

namespace ClickUp.Platform.u20221e646.Spaces.Application.Internal.QueryServices;

public class SpaceQueryService(ISpaceRepository spaceRepository) : ISpaceQueryService
{
    public async Task<IEnumerable<Space>> Handle(GetAllSpacesQuery query, CancellationToken cancellationToken = default)
    {
        return await spaceRepository.ListAsNoTrackingAsync(cancellationToken);
    }
    
    public async Task<Space?> Handle(GetSpaceByIdQuery query, CancellationToken cancellationToken)
    {
        return await spaceRepository.FindByIdAsync(new SpaceId(query.SpaceId), cancellationToken);
    }
}