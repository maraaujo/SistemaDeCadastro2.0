using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SistemaDeCadastro.APP.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.APP
{
    public class CurrentUserServiceContext : ICurrentUserServiceContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string[] _adminRoles;
        public CurrentUserServiceContext(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;

            var roles = configuration.GetSection("AdminBackoffice:Roles").Get<string[]>();
            _adminRoles = roles == null || roles.Length == 0 ? new[] { "Administrador" } : roles;
        }

        public long? InstitutionId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;

                var value =
                    user?.FindFirst("institutionId")?.Value ??
                    user?.FindFirst("InstitutionId")?.Value ??
                    user?.FindFirst("id_instituicao")?.Value;

                if (long.TryParse(value, out var institutionId))
                    return institutionId;

                return null;
            }
        }

        public long? UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;

                if (long.TryParse(value, out var userId))
                    return userId;

                return null;
            }
        }

        public string? Role
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
                return string.IsNullOrWhiteSpace(value) ? null : value;
            }
        }

        public bool IsPlatformAdmin
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user?.Identity?.IsAuthenticated != true || InstitutionId.HasValue)
                    return false;

                return _adminRoles.Any(role => user.IsInRole(role));
            }
        }

        public string? IpAddress
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null)
                    return null;

                var forwarded = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
                var remote = httpContext.Connection.RemoteIpAddress;
                if (remote != null && remote.IsIPv4MappedToIPv6)
                    remote = remote.MapToIPv4();

                var ip = !string.IsNullOrWhiteSpace(forwarded)
                    ? forwarded.Split(',')[0].Trim()
                    : remote?.ToString();

                if (string.IsNullOrWhiteSpace(ip))
                    return null;

                return ip.Length > 45 ? ip[..45] : ip;
            }
        }
    }
}
