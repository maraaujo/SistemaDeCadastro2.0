
using Microsoft.EntityFrameworkCore;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.SistemaCadastroContext;
using SistemaDeCadastro.Infra.Interface;
using System.Threading.Tasks;

namespace SistemaDeCadastro.Infra.Repository
{
    public class LoginAccountRepository : BaseRepository<LoginAccount>, ILoginAccountRepository
    {
        private readonly SistemaDeCadastroContext _context;

        public LoginAccountRepository(SistemaDeCadastroContext context) : base(context)
        {
            _context = context;
        }

        public async Task<LoginAccount?> GetById(long id)
        {
            return await _context.LoginAccounts.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<LoginAccount?> GetByUserId(long userId)
        {
            return await _context.LoginAccounts.FirstOrDefaultAsync(l => l.UserId == userId);
        }
        public async Task<LoginAccount?> GetByEmail(string email)
        {
            return await _context.LoginAccounts
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<long> GetNextAccountId()
        {
            var maxId = await _context.LoginAccounts.MaxAsync(l => (long?)l.Id) ?? 0;
            var maxUserId = await _context.LoginAccounts.MaxAsync(l => (long?)l.UserId) ?? 0;

            return System.Math.Max(maxId, maxUserId) + 1;
        }

        public async Task<bool> HasDependencies(long userId) =>
            await _context.AccessLogs.IgnoreQueryFilters().AnyAsync(a => a.UserId == userId)
            || await _context.Appointments.IgnoreQueryFilters().AnyAsync(a => a.UserId == userId)
            || await _context.Payments.IgnoreQueryFilters().AnyAsync(p => p.UserId == userId)
            || await _context.UserPermissions.IgnoreQueryFilters().AnyAsync(u => u.UserId == userId);
    }
}
