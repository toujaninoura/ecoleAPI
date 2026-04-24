using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using EcoleAPI.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Tests.Infrastructure;

[TestFixture]
public class EtudiantRepositoryTests
{
    private EcoleDbContext _context = null!;
    private EtudiantRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<EcoleDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new EcoleDbContext(options);
        _repository = new EtudiantRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task should_return_etudiant_when_found_by_id()
    {
        var etudiant = new Etudiant
        {
            Nom = "Dupont",
            Prenom = "Alice",
            Email = "alice.dupont@test.fr",
            DateNaissance = new DateTime(2001, 3, 10),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };
        await _context.Etudiants.AddAsync(etudiant);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(etudiant.Id);

        result.Should().NotBeNull();
        result!.Nom.Should().Be("Dupont");
        result.Email.Should().Be("alice.dupont@test.fr");
    }

    [Test]
    public async Task should_return_null_when_etudiant_not_found_by_id()
    {
        var result = await _repository.GetByIdAsync(9999);

        result.Should().BeNull();
    }

    [Test]
    public async Task should_return_etudiant_when_found_by_email()
    {
        var etudiant = new Etudiant
        {
            Nom = "Martin",
            Prenom = "Paul",
            Email = "paul.martin@test.fr",
            DateNaissance = new DateTime(2000, 6, 20),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };
        await _context.Etudiants.AddAsync(etudiant);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByEmailAsync("paul.martin@test.fr");

        result.Should().NotBeNull();
        result!.Prenom.Should().Be("Paul");
    }

    [Test]
    public async Task should_return_null_when_email_not_found()
    {
        var result = await _repository.GetByEmailAsync("inexistant@test.fr");

        result.Should().BeNull();
    }

    [Test]
    public async Task should_return_paged_result_with_correct_total_count()
    {
        for (int i = 1; i <= 5; i++)
        {
            await _context.Etudiants.AddAsync(new Etudiant
            {
                Nom = $"Nom{i:D2}",
                Prenom = $"Prenom{i}",
                Email = $"etudiant{i}@test.fr",
                DateNaissance = new DateTime(2000, 1, 1),
                DateInscription = DateTime.UtcNow,
                IsActive = true
            });
        }
        await _context.SaveChangesAsync();

        var (items, totalCount) = await _repository.GetPagedAsync(page: 1, pageSize: 3);

        totalCount.Should().Be(5);
        items.Should().HaveCount(3);
    }

    [Test]
    public async Task should_return_second_page_with_remaining_items()
    {
        for (int i = 1; i <= 5; i++)
        {
            await _context.Etudiants.AddAsync(new Etudiant
            {
                Nom = $"Nom{i:D2}",
                Prenom = $"Prenom{i}",
                Email = $"page2etudiant{i}@test.fr",
                DateNaissance = new DateTime(2000, 1, 1),
                DateInscription = DateTime.UtcNow,
                IsActive = true
            });
        }
        await _context.SaveChangesAsync();

        var (items, totalCount) = await _repository.GetPagedAsync(page: 2, pageSize: 3);

        totalCount.Should().Be(5);
        items.Should().HaveCount(2);
    }

    [Test]
    public async Task should_add_and_persist_etudiant()
    {
        var etudiant = new Etudiant
        {
            Nom = "Bernard",
            Prenom = "Luc",
            Email = "luc.bernard@test.fr",
            DateNaissance = new DateTime(1999, 12, 1),
            DateInscription = DateTime.UtcNow,
            IsActive = true
        };

        await _repository.AddAsync(etudiant);
        await _context.SaveChangesAsync();

        var saved = await _context.Etudiants.FindAsync(etudiant.Id);
        saved.Should().NotBeNull();
        saved!.Email.Should().Be("luc.bernard@test.fr");
    }
}
