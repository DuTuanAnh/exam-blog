using ExamBlog.Core.Domain.Content;
using ExamBlog.Core.Domain.identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamBlog.Data
{
    public class ExamBlogContext : IdentityDbContext<AppUser, AppRole, Guid>
    {
        public ExamBlogContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }

        public DbSet<PostCategory> PostCategories { get; set; }

        public DbSet<PostTag> PostTags { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<PostActivityLog> PostActivityLogs { get; set; }

        public DbSet<Series> Series { get; set; }

        public DbSet<PostInSeries> PostInSeries { get; set; }
        public object SystemConsts { get; private set; }

        protected override void OnModelCreating( ModelBuilder builder)
        {
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("AppUserClaims").HasKey(x => x.Id);

            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("AppRoleClaims").HasKey(x => x.Id);

            builder.Entity<IdentityUserLogin<Guid>>().ToTable("AppUserLogins").HasKey(x => x.UserId);

            builder.Entity<IdentityUserRole<Guid>>().ToTable("AppUserRoles").HasKey(x => new { x.RoleId, x.UserId });

            builder.Entity<IdentityUserToken<Guid>>().ToTable("AppUserTokens").HasKey(x => new {x.UserId});
        }

        public override Task<int> SaveChangesAsync(bool acceptALlChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entityEntry in entries) 
            {
                var dateCreatedProp = entityEntry.Entity.GetType().GetProperty("DateCreated");
                if (entityEntry.State == EntityState.Added && dateCreatedProp != null) 
                {
                    dateCreatedProp.SetValue(entityEntry.Entity, DateTime.Now);
                }

                var modifieldDateProp = entityEntry.Entity.GetType().GetProperty("ModifielDate");
                if (entityEntry.State == EntityState.Added && modifieldDateProp != null)
                {
                    modifieldDateProp.SetValue(entityEntry.Entity, DateTime.Now);
                }
            }
            return base.SaveChangesAsync(acceptALlChangesOnSuccess,cancellationToken);
        }

        protected ExamBlogContext()
        {
        }
    }
}
