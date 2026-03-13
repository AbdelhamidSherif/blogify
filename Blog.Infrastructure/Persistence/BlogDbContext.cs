using Blog.Domain.Entities;
using Blog.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Persistence
{
    public class BlogDbContext : DbContext
    {

        const string ConnectionString = "Server=.;Database=BlogDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";
        public DbSet<User> Users => Set<User>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Reaction> Reactions => Set<Reaction>();
        public DbSet<Follow> Follows => Set<Follow>();

        public BlogDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //We made this
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlogDbContext).Assembly);

            /*foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.IsOwned())
                {
                    continue;
                }

                var entity = modelBuilder.Entity(entityType.ClrType);

                ///<summary>
                ///We apply this configuration in the 'ApplyAuditColumns()' method
                ///</summary>
                //entity.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETUTCDATE()").ValueGeneratedOnAdd();
                ///<summary>
                ///This method 'ValueGeneratedOnUpdate()' not supported in sql, if we need to apply this we will make it's using Trigger in sql or Override the SaveChanges() method
                /// </summary>
                //entity.Property<DateTime?>("UpdatedAt").HasDefaultValueSql("GETUTCDATE()").ValueGeneratedOnUpdate();
            }*/
        }

        public override int SaveChanges()
        {
            ApplyAuditColumns();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)
        {
            ApplyAuditColumns();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditColumns()
        {
            var now = DateTime.UtcNow;

            foreach (var entity in ChangeTracker.Entries().Where(e => e.State == EntityState.Added))
            {
                if (entity.Properties.FirstOrDefault(p => p.Metadata.Name == "CreatedAt") is { } created)
                    created.CurrentValue = now;
            }

            foreach (var entity in ChangeTracker.Entries().Where(e => e.State == EntityState.Modified))
            {
                if (entity.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt") is { } updated)
                    updated.CurrentValue = now;
            }
        }
    }
}
