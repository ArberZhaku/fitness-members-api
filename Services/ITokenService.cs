using Microsoft.AspNetCore.Identity;

namespace FitnessMembersAPI.Services
{
    public interface ITokenService
    {
        Task<string> CreateToken(IdentityUser user);
    }
}