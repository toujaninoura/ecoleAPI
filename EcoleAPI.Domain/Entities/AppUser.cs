using Microsoft.AspNetCore.Identity;

namespace EcoleAPI.Domain.Entities;

public class AppUser : IdentityUser
{
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
