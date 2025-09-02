using DotNetAuth.Domain.Entities;

namespace DotNetAuth.Services
{
    public interface ITokenServices
    {
        Task<string> GenerateToken(ApplicationUser user);
        string GenerateRefreshToken();



    }
}
