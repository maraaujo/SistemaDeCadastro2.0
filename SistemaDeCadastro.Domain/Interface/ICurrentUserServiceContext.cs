using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.Interface
{
    public interface ICurrentUserServiceContext
    {
        long? InstitutionId { get; }

        long? UserId => null;

        string? IpAddress => null;

        string? Role => null;

        bool IsPlatformAdmin =>
            !InstitutionId.HasValue &&
            string.Equals(Role, "Administrador", StringComparison.OrdinalIgnoreCase);
    }
}
