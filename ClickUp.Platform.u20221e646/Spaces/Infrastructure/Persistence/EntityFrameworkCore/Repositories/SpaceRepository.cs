using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Spaces.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class SpaceRepository(AppDbContext context) : BaseRepository<Space>(context), ISpaceRepository
{
    public async Task<Space?> FindByIdAsync(SpaceId id, CancellationToken cancellationToken)
    {
        return await Context.Set<Space>()
            .FirstOrDefaultAsync(space => space.Id == id, cancellationToken);
    }
}