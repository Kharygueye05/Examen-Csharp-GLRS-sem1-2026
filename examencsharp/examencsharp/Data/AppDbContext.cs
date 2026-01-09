using Microsoft.EntityFrameworkCore;
using examencsharp.Models;

namespace examencsharp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AnneeScolaire> AnneeScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire
                {
                    Id = 1,
                    Code = "2025-2026",
                    Libelle = "Année scolaire 2025-2026",
                    Statut = Statut.EnCours
                }
            );

            modelBuilder.Entity<Classe>().HasData(
                new Classe { Id = 1, Code = "L3CDSD", Libelle = "L3 CDSD" },
                new Classe { Id = 2, Code = "L3GLRS", Libelle = "L3 GLRS" },
                new Classe { Id = 3, Code = "L3IAGE", Libelle = "L3 IAGE" },
                new Classe { Id = 4, Code = "L3MAIE", Libelle = "L3 MAIE" }

            );
        }
    }
}