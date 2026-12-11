using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
///     Populates the spaces table when it is empty.
/// </summary>
public static class SpacesSeeder
{
    private static Space[] InitialSpaces() =>
    [
        new(4, "school", EState.Active, "AABBCC"),
        new(3, "family", EState.Inactive, "A52019"),
        new(2, "friends", EState.Active, "00913F"),
        new(6, "sport", EState.Active, "F5F5DC")
    ];
    
    public static void Seed(DbContext context)
    {
        var spaces = context.Set<Space>();
        if (spaces.Any()) return;
        spaces.AddRange(InitialSpaces());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var spaces = context.Set<Space>();
        if (await spaces.AnyAsync(cancellationToken)) return;
        spaces.AddRange(InitialSpaces());
        await context.SaveChangesAsync(cancellationToken);
    }
}