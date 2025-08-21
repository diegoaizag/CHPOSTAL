using CHPostal.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CHPostal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Doll> Dolls => Set<Doll>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Letter> Letters => Set<Letter>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Doll>()
                .HasMany(d => d.Letters)
                .WithOne(l => l.Doll)
                .HasForeignKey(l => l.DollId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Client>()
                .HasMany(c => c.Letters)
                .WithOne(l => l.Client)
                .HasForeignKey(l => l.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Letter>()
                .Property(l => l.State)
                .HasConversion<int>();
        }
    }
}