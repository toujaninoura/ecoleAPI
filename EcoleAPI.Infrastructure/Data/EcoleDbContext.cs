using EcoleAPI.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Data;

public class EcoleDbContext : IdentityDbContext<AppUser>
{
    public EcoleDbContext(DbContextOptions<EcoleDbContext> options) : base(options)
    {
    }

    public DbSet<Etudiant> Etudiants { get; set; } = null!;
    public DbSet<Professeur> Professeurs { get; set; } = null!;
    public DbSet<Cours> Cours { get; set; } = null!;
    public DbSet<Inscription> Inscriptions { get; set; } = null!;
    public DbSet<Note> Notes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Etudiant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Prenom).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Professeur>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nom).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Prenom).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Email).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Specialite).IsRequired().HasMaxLength(200);
            entity.HasIndex(p => p.Email).IsUnique();
        });

        modelBuilder.Entity<Cours>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Titre).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.Property(c => c.MaxEtudiants).HasDefaultValue(30);
            entity.HasOne(c => c.Professeur)
                .WithMany(p => p.Cours)
                .HasForeignKey(c => c.ProfesseurId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        });

        modelBuilder.Entity<Inscription>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => new { i.EtudiantId, i.CoursId }).IsUnique();
            entity.HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.Cours)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.CoursId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Valeur).HasPrecision(4, 2);
            entity.HasOne(n => n.Etudiant)
                .WithMany(e => e.Notes)
                .HasForeignKey(n => n.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(n => n.Cours)
                .WithMany(c => c.Notes)
                .HasForeignKey(n => n.CoursId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var professeurs = new[]
        {
            new Professeur { Id = 1, Nom = "Martin", Prenom = "Jean", Email = "jean.martin@ecole.fr", Specialite = "Mathematiques", DateEmbauche = new DateTime(2018, 9, 1), IsActive = true },
            new Professeur { Id = 2, Nom = "Dupont", Prenom = "Marie", Email = "marie.dupont@ecole.fr", Specialite = "Informatique", DateEmbauche = new DateTime(2019, 1, 15), IsActive = true },
            new Professeur { Id = 3, Nom = "Bernard", Prenom = "Luc", Email = "luc.bernard@ecole.fr", Specialite = "Physique", DateEmbauche = new DateTime(2020, 9, 1), IsActive = true }
        };

        var etudiants = new[]
        {
            new Etudiant { Id = 1, Nom = "Lefebvre", Prenom = "Alice", Email = "alice.lefebvre@student.fr", DateNaissance = new DateTime(2000, 3, 15), DateInscription = new DateTime(2022, 9, 1), IsActive = true },
            new Etudiant { Id = 2, Nom = "Moreau", Prenom = "Thomas", Email = "thomas.moreau@student.fr", DateNaissance = new DateTime(2001, 7, 22), DateInscription = new DateTime(2022, 9, 1), IsActive = true },
            new Etudiant { Id = 3, Nom = "Simon", Prenom = "Emma", Email = "emma.simon@student.fr", DateNaissance = new DateTime(2000, 11, 5), DateInscription = new DateTime(2022, 9, 1), IsActive = true },
            new Etudiant { Id = 4, Nom = "Laurent", Prenom = "Hugo", Email = "hugo.laurent@student.fr", DateNaissance = new DateTime(2001, 4, 18), DateInscription = new DateTime(2023, 9, 1), IsActive = true },
            new Etudiant { Id = 5, Nom = "Michel", Prenom = "Lea", Email = "lea.michel@student.fr", DateNaissance = new DateTime(2002, 8, 30), DateInscription = new DateTime(2023, 9, 1), IsActive = true }
        };

        var cours = new[]
        {
            new Cours { Id = 1, Titre = "Algebre Lineaire", Description = "Cours d'algebre lineaire avance", Credits = 6, MaxEtudiants = 30, ProfesseurId = 1 },
            new Cours { Id = 2, Titre = "Programmation C#", Description = "Introduction a la programmation orientee objet en C#", Credits = 4, MaxEtudiants = 25, ProfesseurId = 2 },
            new Cours { Id = 3, Titre = "Mecanique Quantique", Description = "Principes de la mecanique quantique", Credits = 5, MaxEtudiants = 20, ProfesseurId = null },
            new Cours { Id = 4, Titre = "Bases de Donnees", Description = "Conception et requetage de bases de donnees relationnelles", Credits = 4, MaxEtudiants = 30, ProfesseurId = null }
        };

        var inscriptions = new[]
        {
            new Inscription { Id = 1, EtudiantId = 1, CoursId = 1, DateInscription = new DateTime(2022, 9, 5) },
            new Inscription { Id = 2, EtudiantId = 1, CoursId = 2, DateInscription = new DateTime(2022, 9, 5) },
            new Inscription { Id = 3, EtudiantId = 2, CoursId = 2, DateInscription = new DateTime(2022, 9, 6) }
        };

        var notes = new[]
        {
            new Note { Id = 1, EtudiantId = 1, CoursId = 1, Valeur = 15.5m, DateAttribution = new DateTime(2022, 12, 15) },
            new Note { Id = 2, EtudiantId = 1, CoursId = 2, Valeur = 17.0m, DateAttribution = new DateTime(2022, 12, 16) }
        };

        modelBuilder.Entity<Professeur>().HasData(professeurs);
        modelBuilder.Entity<Etudiant>().HasData(etudiants);
        modelBuilder.Entity<Cours>().HasData(cours);
        modelBuilder.Entity<Inscription>().HasData(inscriptions);
        modelBuilder.Entity<Note>().HasData(notes);
    }
}
