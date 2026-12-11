using ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u20221e646.Folders.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Object-relational mapping of the Folders bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    public static void ApplyFoldersConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Folder>().HasKey(folder => folder.Id);
        builder.Entity<Folder>().Property(folder => folder.Id)
            .HasConversion(new StronglyTypedIdConverter<FolderId, int>(id => id.Value, value => new FolderId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Folder>().Property(folder => folder.SpaceId).IsRequired();
        builder.Entity<Folder>().Property(folder => folder.Name).IsRequired().HasMaxLength(50);
        builder.Entity<Folder>().Property(folder => folder.Description).IsRequired().HasMaxLength(200);
        builder.Entity<Folder>().Property(folder => folder.VisibilityType).IsRequired();
        builder.Entity<Folder>().Property(folder => folder.CreatedBy)
            .HasConversion(createdBy => createdBy.Value, value => new CreatedBy(value))
            .IsRequired()
            .HasMaxLength(100);
        builder.Entity<Folder>().Property(folder => folder.GeneratedAt).IsRequired();
    }
}