using System.Security.Claims;

namespace DotNetAuth.Services
{
    public class CurrentUserService : ICurrentUserServices
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService() { }
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetUserID()
        {
            var UserID = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return UserID;
        }
    }

}
