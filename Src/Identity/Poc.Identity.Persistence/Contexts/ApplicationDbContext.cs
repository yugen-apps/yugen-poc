using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Poc.Identity.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Domain.Entities;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Entities;
using Yugen.Common.Persistence.Extensions;

namespace Poc.Identity.Persistence.Contexts;

public class ApplicationDbContext : IdentityDbContext<
    ApplicationUser,
    ApplicationRole,
    Guid,
    ApplicationUserClaim,
    ApplicationUserRole,
    ApplicationUserLogin,
    ApplicationRoleClaim,
    ApplicationUserToken>, IDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantUser> TenantUsers { get; set; }
    public DbSet<ToDo> ToDos { get; set; }

    public Task<bool> CanConnectAsync() => Database
        .CanConnectAsync();

    public Task<bool> EnsureCreatedAsync() => Database
        .EnsureCreatedAsync();

    public Task MigrateAsync() => Database
        .MigrateAsync();

    public new DbSet<TEntity> Set<TEntity>()
        where TEntity : BaseEntity => base.Set<TEntity>();

    public ValueTask<EntityEntry<TEntity>> AddAsync<TEntity>(TEntity entity)
        where TEntity : BaseEntity => Set<TEntity>()
            .AddAsync(entity);

    public EntityEntry<TEntity> DeleteAsync<TEntity>(TEntity entity)
        where TEntity : BaseEntity => Set<TEntity>()
            .Remove(entity);

    public Task<int> DeleteHardAsync<TEntity>(Guid id)
        where TEntity : BaseEntity => Set<TEntity>()
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

    public async Task<TEntity?> GetBydIdAsync<TEntity>(Guid id)
        where TEntity : BaseEntity
    {
        if (id == Guid.Empty)
        {
            return null;
        }

        return await Set<TEntity>()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        //ApplicationUserConfiguration.Map(modelBuilder.Entity<ApplicationUser>());

        //modelBuilder.Entity<ToDo>().HasQueryFilter(s => s.DeletedAt == null);
        modelBuilder.ApplyGlobalFilters<BaseEntity>(s => s.DeletedAt == null);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        DateTime utcNow = DateTime.UtcNow;

        UpdateBaseEntities(utcNow);

        return await base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateBaseEntities(DateTime utcNow)
    {
        // <IAuditableEntity>
        foreach (EntityEntry<BaseEntity> entityEntry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entityEntry.State)
            {
                //case EntityState.Added:
                //    entityEntry.Property(nameof(BaseEntity.CreatedOnUtc)).CurrentValue = utcNow;
                //    break;
                //case EntityState.Modified:
                //    entityEntry.Property(nameof(BaseEntity.ModifiedOnUtc)).CurrentValue = utcNow;
                //    break;
                //case EntityState.Detached:
                //    break;
                //case EntityState.Unchanged:
                //    break;
                case EntityState.Deleted:
                    SetDeletionAuditInfo(entityEntry, null, utcNow);
                    break;
            }
        }
    }

    // TODO: userId
    private static void SetDeletionAuditInfo(EntityEntry<BaseEntity> entityEntry, Guid? userId, DateTime now)
    {
        entityEntry.Entity.DeletedById = userId;
        entityEntry.Entity.DeletedAt = now;
        entityEntry.State = EntityState.Modified;
    }
}
