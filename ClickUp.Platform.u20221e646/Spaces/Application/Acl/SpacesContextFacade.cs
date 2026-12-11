using ClickUp.Platform.u20221e646.Spaces.Application.QueryServices;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Queries;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Alc;

namespace ClickUp.Platform.u20221e646.Spaces.Application.Acl;

public class SpacesContextFacade(ISpaceQueryService spaceQueryService) : ISpacesContextFacade
{
    public async Task<bool> ExistsSpaceByIdAsync(int spaceId, CancellationToken cancellationToken)
    {
        var space = await spaceQueryService.Handle(new GetSpaceByIdQuery(spaceId), cancellationToken);
        return space is not null;
    }
}