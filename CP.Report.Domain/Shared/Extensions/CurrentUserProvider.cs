using System.Security.Claims;
using Casper.Library.Services;
using Microsoft.AspNetCore.Http;

namespace CP.Report.Domain.Shared.Extensions
{
    public interface ICurrentUserProvider
    {
        long? GetUserId();
        string? GetUserName();
    }
    [Service]
    public class CurrentUserProvider : ICurrentUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public long? GetUserId()
        {
            var context = _httpContextAccessor.HttpContext;
            var user = context?.User;

            var idClaim = user?.FindFirst("user_id")
                       ?? user?.FindFirst(ClaimTypes.NameIdentifier)
                       ?? user?.FindFirst("sub");

            if (idClaim != null && long.TryParse(idClaim.Value, out var id))
                return id;

            return null;
        }

        public string? GetUserName()
        {
            var context = _httpContextAccessor.HttpContext;
            var user = context?.User;

            var nameClaim = user?.FindFirst("name")
                          ?? user?.FindFirst(ClaimTypes.Name)
                          ?? user?.FindFirst("email");

            if (nameClaim != null)
                return nameClaim.Value;
            return null;
        }
    }
}
