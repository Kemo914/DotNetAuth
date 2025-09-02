using Azure;
using DotNetAuth.Domain.Contracts;

namespace DotNetAuth.Services
{
    public interface IUserService
    {
        Task<UserResponse> RegisterAsync(UserRegistestrationRequest request);
        Task<CurrentUserResponse> GetCurrentUserAsync();
        Task<UserResponse> GetByIdAsync(Guid id);
        Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request);
        Task DeleteAsync(Guid id);
        Task<RevokeRefreshTokenRespond> RevokeRefreshToken(RefressTokenRequest refreshTokeneRemoveRequest);
        Task<CurrentUserResponse> RefreshTokenAsync(RefressTokenRequest request);
        Task<UserResponse> LoginAsync(UserLoginRequest request);
        
    }
}
