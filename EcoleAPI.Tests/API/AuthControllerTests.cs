using EcoleAPI.API.Controllers;
using EcoleAPI.Application.Common;
using EcoleAPI.Application.DTOs.Auth;
using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace EcoleAPI.Tests.API;

[TestFixture]
public class AuthControllerTests
{
    private Mock<UserManager<AppUser>> _userManagerMock = null!;
    private Mock<RoleManager<IdentityRole>> _roleManagerMock = null!;
    private Mock<SignInManager<AppUser>> _signInManagerMock = null!;
    private Mock<ITokenService> _tokenServiceMock = null!;
    private Mock<ILogger<AuthController>> _loggerMock = null!;
    private AuthController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        var userStoreMock = new Mock<IUserStore<AppUser>>();
        _userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var roleStoreMock = new Mock<IRoleStore<IdentityRole>>();
        _roleManagerMock = new Mock<RoleManager<IdentityRole>>(
            roleStoreMock.Object, null!, null!, null!, null!);

        var contextAccessorMock = new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
        var userPrincipalFactoryMock = new Mock<IUserClaimsPrincipalFactory<AppUser>>();
        _signInManagerMock = new Mock<SignInManager<AppUser>>(
            _userManagerMock.Object,
            contextAccessorMock.Object,
            userPrincipalFactoryMock.Object,
            null!, null!, null!, null!);

        _tokenServiceMock = new Mock<ITokenService>();
        _loggerMock = new Mock<ILogger<AuthController>>();

        _controller = new AuthController(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _signInManagerMock.Object,
            _tokenServiceMock.Object,
            _loggerMock.Object);
    }

    [Test]
    public async Task Register_WithValidData_ShouldReturn200WithToken()
    {
        var request = new RegisterRequest
        {
            Email = "test@ecole.fr",
            Password = "Password1!",
            Prenom = "Jean",
            Nom = "Dupont",
            Role = "Etudiant"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((AppUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _roleManagerMock
            .Setup(x => x.RoleExistsAsync("Etudiant"))
            .ReturnsAsync(true);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(It.IsAny<AppUser>(), "Etudiant"))
            .ReturnsAsync(IdentityResult.Success);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(It.IsAny<AppUser>(), "Etudiant"))
            .Returns("fake-jwt-token");

        var result = await _controller.Register(request);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as ApiResponse<AuthResponse>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data!.Token.Should().Be("fake-jwt-token");
        response.Data.Email.Should().Be(request.Email);
    }

    [Test]
    public async Task Register_WithExistingEmail_ShouldReturn400()
    {
        var request = new RegisterRequest
        {
            Email = "existing@ecole.fr",
            Password = "Password1!",
            Prenom = "Jean",
            Nom = "Dupont",
            Role = "Etudiant"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(new AppUser { Email = request.Email });

        var result = await _controller.Register(request);

        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);

        var response = badRequestResult.Value as ApiResponse<AuthResponse>;
        response.Should().NotBeNull();
        response!.Success.Should().BeFalse();
    }

    [Test]
    public async Task Login_WithValidCredentials_ShouldReturn200WithToken()
    {
        var request = new LoginRequest
        {
            Email = "test@ecole.fr",
            Password = "Password1!"
        };

        var user = new AppUser
        {
            Email = request.Email,
            UserName = request.Email,
            Nom = "Dupont",
            Prenom = "Jean",
            Role = "Etudiant"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _signInManagerMock
            .Setup(x => x.CheckPasswordSignInAsync(user, request.Password, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Etudiant" });

        _tokenServiceMock
            .Setup(x => x.GenerateToken(user, "Etudiant"))
            .Returns("fake-jwt-token");

        var result = await _controller.Login(request);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as ApiResponse<AuthResponse>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data!.Token.Should().Be("fake-jwt-token");
    }

    [Test]
    public async Task Login_WithWrongPassword_ShouldReturn401()
    {
        var request = new LoginRequest
        {
            Email = "test@ecole.fr",
            Password = "WrongPassword1!"
        };

        var user = new AppUser
        {
            Email = request.Email,
            UserName = request.Email,
            Nom = "Dupont",
            Prenom = "Jean",
            Role = "Etudiant"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _signInManagerMock
            .Setup(x => x.CheckPasswordSignInAsync(user, request.Password, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

        var result = await _controller.Login(request);

        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        unauthorizedResult.Should().NotBeNull();
        unauthorizedResult!.StatusCode.Should().Be(401);

        var response = unauthorizedResult.Value as ApiResponse<AuthResponse>;
        response.Should().NotBeNull();
        response!.Success.Should().BeFalse();
    }

    [Test]
    public async Task Register_WithInvalidRole_ShouldReturn400()
    {
        var request = new RegisterRequest
        {
            Email = "test@ecole.fr",
            Password = "Password1!",
            Prenom = "Jean",
            Nom = "Dupont",
            Role = "Hacker"
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((AppUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<AppUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _roleManagerMock
            .Setup(x => x.RoleExistsAsync("Hacker"))
            .ReturnsAsync(false);

        var result = await _controller.Register(request);

        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);

        var response = badRequestResult.Value as ApiResponse<AuthResponse>;
        response.Should().NotBeNull();
        response!.Success.Should().BeFalse();
    }
}
