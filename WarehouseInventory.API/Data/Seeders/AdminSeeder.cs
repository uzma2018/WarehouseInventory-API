using Microsoft.EntityFrameworkCore;
using System.Text;
using WarehouseInventory.API.Models;

namespace WarehouseInventory.API.Data.Seeders
{
    public class AdminSeeder
    {
        public static async Task SeedAdminAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var email = configuration["InitialAdmin:Email"];
            var name = configuration["InitialAdmin:Name"];
            var password = configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
               string.IsNullOrWhiteSpace(name) ||
               string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                "Initial Admin credentials are missing from configuration.");

            }

            if (Encoding.UTF8.GetByteCount(password) > 72)
            {
                throw new InvalidOperationException(
                "Initial Admin password exceeds BCrypt's 72-byte limit.");

            }

            var db = services.GetRequiredService<ApplicationDbContext>();

            var existingUser = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
            if(existingUser != null)
            {
                if(existingUser.Role != "Admin")
                {
                    throw new InvalidOperationException(
                        "The configured Admin email already belongs to a non-Admin user.");
                }

                //existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
                //existingUser.UpdatedAtUtc = DateTime.UtcNow;

                //await db.SaveChangesAsync();
                return;
            }

            var adminUser = new User
            {
                Email = email.Trim().ToLowerInvariant(),
                Name = name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Admin",
                CreatedAtUtc = DateTime.UtcNow 
            };

            db.Users.Add(adminUser);
            await db.SaveChangesAsync();
        }
    }
}
