using OrderManagement.Shared.Application.Interfaces.Authentication;

namespace OrderManagement.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var context = _httpContextAccessor.HttpContext;
                if (context != null && context.Items.TryGetValue("UserId", out var id) && id is Guid guid)
                {
                    return guid;
                }
                return Guid.Empty;
            }
        }

        public bool IsAuthenticated => UserId != Guid.Empty;
    }
}
