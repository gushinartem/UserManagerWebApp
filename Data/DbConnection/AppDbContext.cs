using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserManager.Data.Models;

namespace UserManager.Data.DbConnection
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            // creating unique index in database as AspNetUsers.NormalizedEmail field 
            builder.Entity<AppUser>()
                .HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("uidx_aspnetusers_normalizedemail")
                .IsUnique();
        }
    }
}
