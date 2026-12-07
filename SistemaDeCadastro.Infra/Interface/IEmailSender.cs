using System.Threading;
using System.Threading.Tasks;

namespace SistemaDeCadastro.Infra.Interface
{
    public interface IEmailSender
    {
        Task<bool> SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
    }
}
