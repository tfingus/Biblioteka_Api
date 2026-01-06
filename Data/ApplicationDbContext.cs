using Microsoft.EntityFrameworkCore;
using Biblioteka_Api.Models;

namespace Biblioteka_Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Autor> Autorzy { get; set; }
        public DbSet<Ksiazka> Ksiazki { get; set; }
        public DbSet<Egzemplarz> Egzemplarze { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Autor>()
                .HasMany(a => a.Ksiazki)
                .WithOne(b => b.Autor)
                .HasForeignKey(b => b.AutorId);

            modelBuilder.Entity<Ksiazka>()
                .HasMany(b => b.Egzemplarze)
                .WithOne(c => c.Ksiazka)
                .HasForeignKey(c => c.KsiazkaId);
        }
    }
}