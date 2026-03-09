using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace AspDotNetCoreIdentity.ApiService.Data
{

    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(b =>
            {
                b.Property(u => u.EnableNotification).HasDefaultValue(false);
                b.Property(u => u.Initials).HasMaxLength(5);
            });

            builder.HasDefaultSchema("identity");
        }
    }
}
