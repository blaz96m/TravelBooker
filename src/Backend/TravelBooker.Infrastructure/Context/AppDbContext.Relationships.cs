using Microsoft.EntityFrameworkCore;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.Context
{
    public partial class AppDbContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccountLoginEntity>()
            .HasMany(login => login.UserAccountRoles)
            .WithMany()
            .UsingEntity<UserAccountLoginRoleEntity>(
                junction => junction.HasOne(x => x.UserAccountRole).WithMany().HasForeignKey(x => x.UserAccountRoleId),
                junction => junction.HasOne(x => x.UserAccountLogin).WithMany().HasForeignKey(x => x.UserAccountLoginId)
             );
        }
    }
}
