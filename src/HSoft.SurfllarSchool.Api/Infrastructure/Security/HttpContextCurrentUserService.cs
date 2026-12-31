using HSoft.SurfllarSchool.Application.Services;
using System.Security.Claims;

namespace HSoft.SurfllarSchool.Api.Infrastructure.Security
{
    public sealed class HttpContextCurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public Guid? UserId
        {
            get
            {
                var value = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(value, out var id) ? id : null;
            }
        }
    }
}
