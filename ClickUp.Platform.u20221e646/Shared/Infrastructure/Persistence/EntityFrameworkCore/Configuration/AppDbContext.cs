using ClickUp.Platform.u20221e646.Folders.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ClickUp.Platform.u20221e646.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());
        
        // Apply seeding for the Spaces bounded context
        builder.AddInterceptors(new AuditableEntityInterceptor());
        builder.UseSeeding((context, _) => SpacesSeeder.Seed(context))
            .UseAsyncSeeding((context, _, cancellationToken) => SpacesSeeder.SeedAsync(context, cancellationToken));
        
        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Spaces Context
        builder.ApplySpacesConfiguration();
        
        // Folders Context
        builder.ApplyFoldersConfiguration();

        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}