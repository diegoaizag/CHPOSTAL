using CHPostal.Models;
using Microsoft.EntityFrameworkCore;

namespace CHPostal.Data
{
    public static class SeedData
    {
        public static async Task RunAsync(AppDbContext db)
        {
            if (!await db.Dolls.AnyAsync())
            {
                db.Dolls.AddRange(
                    new Doll { Name = "Violet", Age = 18, IsActive = true },
                    new Doll { Name = "Cattleya", Age = 22, IsActive = true }
                );
            }

            if (!await db.Clients.AnyAsync())
            {
                db.Clients.AddRange(
                    new Client { Name = "Anne", City = "Leiden", Reason = "Carta a su hija", Contact = "anne@example.com" },
                    new Client { Name = "Oscar", City = "Evergarden", Reason = "Obra teatral", Contact = "oscar@example.com" }
                );
            }

            await db.SaveChangesAsync();
        }
    }
}