using EcoleAPI.Domain.Entities;
using FluentAssertions;

namespace EcoleAPI.Tests.Domain;

[TestFixture]
public class EntitiesTests
{
    [Test]
    public void Etudiant_should_have_correct_default_values()
    {
        var etudiant = new Etudiant
        {
            Nom = "Lefebvre",
            Prenom = "Alice",
            Email = "alice@test.fr",
            DateNaissance = new DateTime(2000, 1, 1),
            DateInscription = DateTime.UtcNow
        };

        etudiant.IsActive.Should().BeTrue();
        etudiant.Inscriptions.Should().NotBeNull();
        etudiant.Notes.Should().NotBeNull();
    }

    [Test]
    public void Cours_should_have_default_MaxEtudiants_of_30()
    {
        var cours = new Cours
        {
            Titre = "Maths",
            Description = "Cours de maths",
            Credits = 3
        };

        cours.MaxEtudiants.Should().Be(30);
        cours.ProfesseurId.Should().BeNull();
    }

    [Test]
    public void Professeur_should_have_correct_default_values()
    {
        var professeur = new Professeur
        {
            Nom = "Martin",
            Prenom = "Jean",
            Email = "jean@test.fr",
            Specialite = "Maths",
            DateEmbauche = new DateTime(2020, 1, 1)
        };

        professeur.IsActive.Should().BeTrue();
        professeur.Cours.Should().NotBeNull();
    }

    [Test]
    public void Note_Valeur_should_accept_decimal_values()
    {
        var note = new Note
        {
            EtudiantId = 1,
            CoursId = 1,
            Valeur = 15.5m,
            DateAttribution = DateTime.UtcNow
        };

        note.Valeur.Should().Be(15.5m);
    }

    [Test]
    public void Inscription_should_hold_etudiant_and_cours_references()
    {
        var etudiant = new Etudiant { Id = 1, Nom = "Test", Prenom = "User", Email = "t@t.fr", DateInscription = DateTime.UtcNow, DateNaissance = new DateTime(2000, 1, 1) };
        var cours = new Cours { Id = 1, Titre = "Test Cours", Credits = 3 };

        var inscription = new Inscription
        {
            Id = 1,
            EtudiantId = etudiant.Id,
            CoursId = cours.Id,
            DateInscription = DateTime.UtcNow,
            Etudiant = etudiant,
            Cours = cours
        };

        inscription.Etudiant.Should().BeEquivalentTo(etudiant);
        inscription.Cours.Should().BeEquivalentTo(cours);
    }
}
