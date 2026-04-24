using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(AppUser user, string role);
}
