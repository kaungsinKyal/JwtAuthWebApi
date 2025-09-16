using JwtAuthWebApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthWebApi.AppDatabases
{
    public class SqlServerDbConnection : IdentityDbContext<AppUser>
    {
        public SqlServerDbConnection(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            
        }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
            });
            // how to add role?
                builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "bd7a3f9f-29b1-4773-9a78-03f1be65d33f", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "f72b5033-0137-4a5f-bf18-1a30368a1831", Name = "User", NormalizedName = "USER" }
                );


        }
    }
}
