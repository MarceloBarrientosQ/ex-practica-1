using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Queries;

namespace ClickUp.Platform.u20221e646.Spaces.Application.QueryServices;

/// <summary>
///     Read operations of the Spaces bounded context.
/// </summary>
public interface ISpaceQueryService
{
    Task<IEnumerable<Space>> Handle(GetAllSpacesQuery query, CancellationToken cancellationToken = default);
    
    Task<Space?> Handle(GetSpaceByIdQuery query, CancellationToken cancellationToken);
}