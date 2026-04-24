using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Tests.Infrastructure;

[TestFixture]
public class EcoleDbContextTests
{
    private EcoleDbContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<EcoleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new EcoleDbContext(options);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task should_add_and_retrieve_etudiant()
    {
        var etudiant = new Etudiant
        {
            Nom = "Dupont",
            Prenom = "Marie",
            Email = "marie.dupont@test.fr",
            DateNaissance = new DateTime(2001, 5, 15),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };

        await _context.Etudiants.AddAsync(etudiant);
        await _context.SaveChangesAsync();

        var retrieved = await _context.Etudiants.FirstOrDefaultAsync(e => e.Email == "marie.dupont@test.fr");

        retrieved.Should().NotBeNull();
        retrieved!.Nom.Should().Be("Dupont");
        retrieved.Prenom.Should().Be("Marie");
    }

    [Test]
    public async Task should_add_cours_with_professeur()
    {
        var professeur = new Professeur
        {
            Nom = "Martin",
            Prenom = "Jean",
            Email = "jean.martin@test.fr",
            Specialite = "Informatique",
            DateEmbauche = new DateTime(2019, 1, 1),
            IsActive = true
        };
        await _context.Professeurs.AddAsync(professeur);
        await _context.SaveChangesAsync();

        var cours = new Cours
        {
            Titre = "C# Avance",
            Description = "Cours avance de C#",
            Credits = 4,
            MaxEtudiants = 20,
            ProfesseurId = professeur.Id
        };
        await _context.Cours.AddAsync(cours);
        await _context.SaveChangesAsync();

        var retrieved = await _context.Cours
            .Include(c => c.Professeur)
            .FirstOrDefaultAsync(c => c.Titre == "C# Avance");

        retrieved.Should().NotBeNull();
        retrieved!.Professeur.Should().NotBeNull();
        retrieved.Professeur!.Nom.Should().Be("Martin");
    }

    [Test]
    public async Task should_return_not_null_when_etudiant_not_found()
    {
        var result = await _context.Etudiants.FirstOrDefaultAsync(e => e.Id == 9999);
        result.Should().BeNull();
    }

    [Test]
    public async Task should_add_inscription_linking_etudiant_and_cours()
    {
        var etudiant = new Etudiant
        {
            Nom = "Simon",
            Prenom = "Emma",
            Email = "emma.simon@test.fr",
            DateNaissance = new DateTime(2000, 11, 5),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };
        var cours = new Cours { Titre = "Algebre", Credits = 5 };

        await _context.Etudiants.AddAsync(etudiant);
        await _context.Cours.AddAsync(cours);
        await _context.SaveChangesAsync();

        var inscription = new Inscription
        {
            EtudiantId = etudiant.Id,
            CoursId = cours.Id,
            DateInscription = DateTime.UtcNow
        };
        await _context.Inscriptions.AddAsync(inscription);
        await _context.SaveChangesAsync();

        var count = await _context.Inscriptions.CountAsync();
        count.Should().Be(1);
    }

    [Test]
    public async Task should_store_note_with_decimal_precision()
    {
        var etudiant = new Etudiant
        {
            Nom = "Test",
            Prenom = "User",
            Email = "test.user@test.fr",
            DateNaissance = new DateTime(2002, 1, 1),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };
        var cours = new Cours { Titre = "Test Cours", Credits = 3 };

        await _context.Etudiants.AddAsync(etudiant);
        await _context.Cours.AddAsync(cours);
        await _context.SaveChangesAsync();

        var note = new Note
        {
            EtudiantId = etudiant.Id,
            CoursId = cours.Id,
            Valeur = 18.75m,
            DateAttribution = DateTime.UtcNow
        };
        await _context.Notes.AddAsync(note);
        await _context.SaveChangesAsync();

        var retrieved = await _context.Notes.FirstOrDefaultAsync(n => n.EtudiantId == etudiant.Id);
        retrieved.Should().NotBeNull();
        retrieved!.Valeur.Should().Be(18.75m);
    }
}
