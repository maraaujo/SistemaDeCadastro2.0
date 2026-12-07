using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Validators;
using SistemaDeCadastro.Infra.Interface;

namespace SistemaDeCadastro.APP.APP
{
    public class LoginAccountApp : ILoginAccountApp
    {
        public const string AdminRole = "Administrador";

        private readonly ILoginAccountRepository _repo;
        private readonly ICurrentUserServiceContext _currentUser;

        public LoginAccountApp(ILoginAccountRepository repo, ICurrentUserServiceContext currentUser)
        {
            _repo = repo;
            _currentUser = currentUser;
        }

        private bool IsAdmin =>
            string.Equals(_currentUser.Role, AdminRole, StringComparison.OrdinalIgnoreCase);

        private bool IsPlatformAdmin => _currentUser.IsPlatformAdmin;

        private bool IsInstitutionAdmin => IsAdmin && _currentUser.InstitutionId.HasValue;

        private bool IsOwnAccount(LoginAccount account) =>
            _currentUser.UserId.HasValue && account.UserId == _currentUser.UserId.Value;

        private bool CanManage(LoginAccount account) =>
            IsPlatformAdmin ||
            (IsInstitutionAdmin && account.InstitutionId == _currentUser.InstitutionId);

        private bool CanView(LoginAccount account) => CanManage(account) || IsOwnAccount(account);

        public async Task<List<LoginAccountDTO>> GetAll()
        {
            List<LoginAccount> accounts;

            if (IsPlatformAdmin)
            {
                accounts = await _repo.GetAllReadOnly();
            }
            else if (IsInstitutionAdmin)
            {
                var institutionId = _currentUser.InstitutionId;
                accounts = await _repo.FindBy(l => l.InstitutionId == institutionId);
            }
            else if (_currentUser.UserId.HasValue)
            {
                var userId = _currentUser.UserId.Value;
                accounts = await _repo.FindBy(l => l.UserId == userId);
            }
            else
            {
                accounts = new List<LoginAccount>();
            }

            return accounts.Select(ToDTO).ToList();
        }

        public async Task<LoginAccountDTO> GetById(long id)
        {
            var account = (await _repo.FindBy(l => l.Id == id)).FirstOrDefault();

            return account == null || !CanView(account) ? null : ToDTO(account);
        }

        public async Task<LoginAccountDTO> GetByUserId(long userId)
        {
            var account = await _repo.GetByUserId(userId);

            return account == null || !CanView(account) ? null : ToDTO(account);
        }

        private static LoginAccountDTO ToDTO(LoginAccount account) => new()
        {
            Id = account.Id,
            UserId = account.UserId,
            Name = account.Name,
            Email = account.Email,
            UserType = account.UserType,
            InstitutionId = account.InstitutionId,
            LastLogin = account.LastLogin,
            Active = account.Active
        };

        public async Task<ApiResponse> Create(CreateLoginAccountDTO entity)
        {
            var ret = new ApiResponse();

            try
            {
                if (!IsAdmin)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Somente administradores podem criar contas de acesso.";
                    return ret;
                }

                if (string.IsNullOrWhiteSpace(entity.Email) || string.IsNullOrWhiteSpace(entity.Password))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Email e Senha devem ser preenchidos.";
                    return ret;
                }

                if (!PasswordValidator.IsValid(entity.Password))
                {
                    ret.Success = false;
                    ret.ErrorMessage = PasswordValidator.MensagemInvalido;
                    return ret;
                }

                if (string.IsNullOrWhiteSpace(entity.Nome))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Nome deve ser preenchido.";
                    return ret;
                }

                long? institutionId = IsPlatformAdmin
                    ? (entity.InstitutionId is > 0 ? entity.InstitutionId : null)
                    : _currentUser.InstitutionId;

                var existing = await _repo.FindBy(l => l.Email == entity.Email);

                if (existing.Any())
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Já existe uma conta com este email.";
                    return ret;
                }

                var hashed = BCrypt.Net.BCrypt.HashPassword(entity.Password);

                var newId = await _repo.GetNextAccountId();

                var loginAccount = new LoginAccount
                {
                    Id = newId,
                    UserId = newId,
                    Name = entity.Nome.Trim(),
                    Email = entity.Email,
                    PasswordHash = hashed,

                    UserType = entity.UserType,
                    InstitutionId = institutionId,
                    LastLogin = null,
                    Active = true
                };

                await _repo.Create(loginAccount);
                ret.Success = true;
                ret.Message = "Usuário criado com sucesso.";
                ret.Data = new
                {
                    Id = loginAccount.Id,
                    UserId = loginAccount.UserId,
                    Name = loginAccount.Name,
                    Email = loginAccount.Email,
                    UserType = loginAccount.UserType,
                    InstitutionId = loginAccount.InstitutionId,
                    Active = loginAccount.Active
                };
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
            }

            return ret;
        }
        public async Task<ApiResponse> Update(UpdateLoginAccountDTO entity)
        {
            var ret = new ApiResponse();
            try
            {
                var existing = (await _repo.FindBy(l => l.Id == entity.Id)).FirstOrDefault();
                if (existing == null || !CanView(existing))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Conta não encontrada.";
                    return ret;
                }

                if (!string.IsNullOrWhiteSpace(entity.Email) &&
                    !string.Equals(entity.Email.Trim(), existing.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var newEmail = entity.Email.Trim();
                    if (await _repo.Any(l => l.Email == newEmail && l.Id != existing.Id))
                    {
                        ret.Success = false;
                        ret.ErrorMessage = "Já existe uma conta com este email.";
                        return ret;
                    }
                    existing.Email = newEmail;
                }

                if (!string.IsNullOrWhiteSpace(entity.Name))
                    existing.Name = entity.Name.Trim();

                if (CanManage(existing))
                {
                    if (!string.IsNullOrWhiteSpace(entity.UserType))
                        existing.UserType = entity.UserType;

                    if (entity.Active.HasValue)
                        existing.Active = entity.Active.Value;

                    if (!string.IsNullOrWhiteSpace(entity.Password))
                    {
                        if (!PasswordValidator.IsValid(entity.Password))
                        {
                            ret.Success = false;
                            ret.ErrorMessage = PasswordValidator.MensagemInvalido;
                            return ret;
                        }
                        existing.PasswordHash = BCrypt.Net.BCrypt.HashPassword(entity.Password);
                    }
                }

                await _repo.Update(existing);

                ret.Success = true;
                ret.Message = "Usuário atualizado com sucesso.";
                ret.Data = ToDTO(existing);
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
            }
            return ret;
        }

        public async Task<ApiResponse> Delete(long id)
        {
            var ret = new ApiResponse();
            try
            {
                var existing = (await _repo.FindBy(l => l.Id == id)).FirstOrDefault();
                if (existing == null || !CanManage(existing))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Conta não encontrada.";
                    return ret;
                }

                if (await _repo.HasDependencies(existing.UserId))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Esta conta tem histórico no sistema e não pode ser excluída. Inative-a para bloquear o acesso.";
                    return ret;
                }

                await _repo.Delete(existing);
                ret.Success = true;
                ret.Message = "Conta removida com sucesso.";
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
            }
            return ret;
        }
    }
}
