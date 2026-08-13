using Teretane.Application.Common;

namespace Teretane.API.Services
{
    public class CurrentTenantService : ICurrentTenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int TeretanaId
        {
            get
            {
                var routeValue = _httpContextAccessor.HttpContext?.Request.RouteValues["teretanaId"];

                if (routeValue is null || !int.TryParse(routeValue.ToString(), out var teretanaId))
                {
                    throw new InvalidOperationException("Route ne sadrži validan 'teretanaId' parametar.");
                }

                return teretanaId;
            }
        }
    }
}
