using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseInventory.API.Models;

namespace WarehouseInventory.API.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> modelBuilder)
        {
            modelBuilder.HasIndex(u => u.Email).IsUnique();
            modelBuilder.Property(u => u.Email)
                .HasMaxLength(254)
                .IsRequired();

            modelBuilder.Property(u => u.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Property(u => u.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Property(u => u.Role)
                .HasMaxLength(50)
                 .IsRequired();

        }
    }
}
