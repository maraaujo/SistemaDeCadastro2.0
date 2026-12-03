using Microsoft.AspNetCore.Http;
using SistemaDeCadastro.APP.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.APP
{
    public class CurrentUserServiceApp : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserServiceApp(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public long? UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?
                    .FindFirst("UserId")?.Value;
                if (long.TryParse(value, out var userId))
                    return UserId;
                return null;
            }
        }
        public long? InstitutionId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User ?
                       .FindFirst("institutionId")?.Value;
                if (long.TryParse(value, out var institutionId))
                    return institutionId;

                return null;
            }
        }
    }
    }

