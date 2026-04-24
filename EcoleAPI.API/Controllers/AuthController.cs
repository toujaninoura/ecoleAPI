using EcoleAPI.Application.Common;
using EcoleAPI.Application.DTOs.Auth;
using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcoleAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<AppUser> signInManager,
        ITokenService tokenService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return BadRequest(ApiResponse<AuthResponse>.ErrorResult($"Un utilisateur avec l'email '{request.Email}' existe deja."));

        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            Prenom = request.Prenom,
            Nom = request.Nom,
            Role = request.Role
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.ToDictionary(
                e => e.Code,
                e => new[] { e.Description });
            return BadRequest(ApiResponse<AuthResponse>.ErrorResult("La creation du compte a echoue.", errors));
        }

        var roleExists = await _roleManager.RoleExistsAsync(request.Role);
        if (!roleExists)
        {
            await _userManager.DeleteAsync(user);
            return BadRequest(ApiResponse<AuthResponse>.ErrorResult($"Le role '{request.Role}' n'existe pas."));
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        var token = _tokenService.GenerateToken(user, request.Role);
        var expiration = DateTime.UtcNow.AddHours(24);

        _logger.LogInformation("Nouvel utilisateur enregistre : {Email} avec le role {Role}", user.Email, request.Role);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Role = request.Role,
            Expiration = expiration
        };

        return Ok(ApiResponse<AuthResponse>.SuccessResult(response, "Compte cree avec succes."));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Unauthorized(ApiResponse<AuthResponse>.ErrorResult("Email ou mot de passe incorrect."));

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded)
            return Unauthorized(ApiResponse<AuthResponse>.ErrorResult("Email ou mot de passe incorrect."));

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? user.Role;

        var token = _tokenService.GenerateToken(user, role);
        var expiration = DateTime.UtcNow.AddHours(24);

        _logger.LogInformation("Connexion reussie pour : {Email}", user.Email);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email!,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Role = role,
            Expiration = expiration
        };

        return Ok(ApiResponse<AuthResponse>.SuccessResult(response, "Connexion reussie."));
    }
}
