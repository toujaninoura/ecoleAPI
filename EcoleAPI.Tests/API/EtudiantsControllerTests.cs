using AutoMapper;
using EcoleAPI.API.Controllers;
using EcoleAPI.Application.Common;
using EcoleAPI.Application.DTOs;
using EcoleAPI.Application.Interfaces;
using EcoleAPI.Application.Mappings;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Domain.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EcoleAPI.Tests.API;

[TestFixture]
public class EtudiantsControllerTests
{
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;
    private Mock<IEtudiantRepository> _etudiantRepoMock = null!;
    private IMapper _mapper = null!;
    private EtudiantsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _etudiantRepoMock = new Mock<IEtudiantRepository>();
        _unitOfWorkMock.Setup(u => u.Etudiants).Returns(_etudiantRepoMock.Object);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _controller = new EtudiantsController(
            _unitOfWorkMock.Object,
            _mapper,
            NullLogger<EtudiantsController>.Instance);
    }

    // --- GET /api/etudiants ---

    [Test]
    public async Task GetAll_should_return_paged_result_when_valid()
    {
        var etudiants = new List<Etudiant>
        {
            new() { Id = 1, Nom = "Dupont", Prenom = "Alice", Email = "alice@test.fr",
                    DateNaissance = new DateTime(2001, 1, 1), DateInscription = DateTime.UtcNow, IsActive = true },
            new() { Id = 2, Nom = "Martin", Prenom = "Bob",   Email = "bob@test.fr",
                    DateNaissance = new DateTime(2000, 5, 5),   DateInscription = DateTime.UtcNow, IsActive = true }
        };
        _etudiantRepoMock
            .Setup(r => r.GetPagedAsync(1, 10))
            .ReturnsAsync((etudiants, 2));

        var result = await _controller.GetAll(page: 1, pageSize: 10);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        var response = ok!.Value as ApiResponse<PagedResult<EtudiantDto>>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data!.TotalCount.Should().Be(2);
        response.Data.Items.Should().HaveCount(2);
    }

    [Test]
    public async Task GetAll_should_clamp_invalid_page_to_1()
    {
        _etudiantRepoMock
            .Setup(r => r.GetPagedAsync(1, 10))
            .ReturnsAsync((new List<Etudiant>(), 0));

        var result = await _controller.GetAll(page: -5, pageSize: 10);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        _etudiantRepoMock.Verify(r => r.GetPagedAsync(1, 10), Times.Once);
    }

    [Test]
    public async Task GetAll_should_clamp_oversized_pageSize_to_10()
    {
        _etudiantRepoMock
            .Setup(r => r.GetPagedAsync(1, 10))
            .ReturnsAsync((new List<Etudiant>(), 0));

        var result = await _controller.GetAll(page: 1, pageSize: 999);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        _etudiantRepoMock.Verify(r => r.GetPagedAsync(1, 10), Times.Once);
    }

    // --- GET /api/etudiants/{id} ---

    [Test]
    public async Task GetById_should_return_etudiant_when_found()
    {
        var etudiant = new Etudiant
        {
            Id = 1, Nom = "Dupont", Prenom = "Alice", Email = "alice@test.fr",
            DateNaissance = new DateTime(2001, 1, 1), DateInscription = DateTime.UtcNow, IsActive = true
        };
        _etudiantRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(etudiant);

        var result = await _controller.GetById(1);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        var response = ok!.Value as ApiResponse<EtudiantDto>;
        response!.Success.Should().BeTrue();
        response.Data!.Nom.Should().Be("Dupont");
    }

    [Test]
    public async Task GetById_should_throw_notfound_when_etudiant_missing()
    {
        _etudiantRepoMock.Setup(r => r.GetByIdAsync(9999)).ReturnsAsync((Etudiant?)null);

        Func<Task> act = async () => await _controller.GetById(9999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // --- POST /api/etudiants ---

    [Test]
    public async Task Create_should_return_201_when_valid_request()
    {
        var request = new CreateEtudiantRequest("Durand", "Claire", "claire@test.fr", new DateTime(2002, 3, 15));

        _etudiantRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync((Etudiant?)null);
        _etudiantRepoMock.Setup(r => r.AddAsync(It.IsAny<Etudiant>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _controller.Create(request);

        var created = result.Result as CreatedAtActionResult;
        created.Should().NotBeNull();
        var response = created!.Value as ApiResponse<EtudiantDto>;
        response!.Success.Should().BeTrue();
        response.Data!.Email.Should().Be("claire@test.fr");
    }

    [Test]
    public async Task Create_should_return_conflict_when_email_already_exists()
    {
        var existing = new Etudiant
        {
            Id = 5, Nom = "Ancien", Prenom = "User", Email = "exist@test.fr",
            DateNaissance = new DateTime(1999, 1, 1), DateInscription = DateTime.UtcNow, IsActive = true
        };
        var request = new CreateEtudiantRequest("Autre", "User", "exist@test.fr", new DateTime(2001, 1, 1));
        _etudiantRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(existing);

        var result = await _controller.Create(request);

        var conflict = result.Result as ConflictObjectResult;
        conflict.Should().NotBeNull();
        var response = conflict!.Value as ApiResponse<EtudiantDto>;
        response!.Success.Should().BeFalse();
    }

    // --- DELETE /api/etudiants/{id} ---

    [Test]
    public async Task Delete_should_return_ok_when_etudiant_exists()
    {
        var etudiant = new Etudiant
        {
            Id = 3, Nom = "Test", Prenom = "Delete", Email = "del@test.fr",
            DateNaissance = new DateTime(2000, 1, 1), DateInscription = DateTime.UtcNow, IsActive = true
        };
        _etudiantRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(etudiant);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _controller.Delete(3);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        var response = ok!.Value as ApiResponse<bool>;
        response!.Success.Should().BeTrue();
        response.Data.Should().BeTrue();
    }

    [Test]
    public async Task Delete_should_throw_notfound_when_etudiant_missing()
    {
        _etudiantRepoMock.Setup(r => r.GetByIdAsync(9999)).ReturnsAsync((Etudiant?)null);

        Func<Task> act = async () => await _controller.Delete(9999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // --- PUT /api/etudiants/{id} ---

    [Test]
    public async Task Update_should_return_ok_when_etudiant_exists()
    {
        var etudiant = new Etudiant
        {
            Id = 4, Nom = "Ancien", Prenom = "Nom", Email = "update@test.fr",
            DateNaissance = new DateTime(2001, 1, 1), DateInscription = DateTime.UtcNow, IsActive = true
        };
        var request = new UpdateEtudiantRequest("Nouveau", "Nom", "update@test.fr", new DateTime(2001, 1, 1), true);
        _etudiantRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(etudiant);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _controller.Update(4, request);

        var ok = result.Result as OkObjectResult;
        ok.Should().NotBeNull();
        var response = ok!.Value as ApiResponse<EtudiantDto>;
        response!.Success.Should().BeTrue();
        response.Data!.Nom.Should().Be("Nouveau");
    }
}
