using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Object-relational mapping of the Spaces bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    public static void ApplySpacesConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Space>().HasKey(s => s.Id);
        builder.Entity<Space>().Property(space => space.Id)
            .HasConversion(new StronglyTypedIdConverter<SpaceId, int>(id => id.Value, value => new SpaceId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Space>().Property(s => s.WorkSpaceId).IsRequired();
        builder.Entity<Space>().Property(space => space.Name).IsRequired().HasMaxLength(50);
        builder.Entity<Space>().Property(space => space.State).IsRequired().HasColumnName("status");
        builder.Entity<Space>().Property(space => space.ColorTag).IsRequired().HasMaxLength(7);
    }
}