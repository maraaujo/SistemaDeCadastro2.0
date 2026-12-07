using Azure;
using Microsoft.Extensions.Configuration;
using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Validators;
using SistemaDeCadastro.Infra.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.APP
{
    public class AuthApp : IAuthApp
    {
        private readonly ILoginAccountRepository _loginAccountRepository;
        private readonly IConfiguration _configuration;
        private readonly ILoginAttemptGuard _attemptGuard;
        private readonly IEmailSender _emailSender;

        private const string InvalidCredentials = "E-mail ou senha inválidos.";

        private const string ForgotPasswordNeutralMessage =
            "Se o e-mail estiver cadastrado, você receberá um código para redefinir a senha.";

        private static readonly TimeSpan ResetTokenLifetime = TimeSpan.FromMinutes(15);

        private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("conta-inexistente-0");

        public AuthApp(ILoginAccountRepository loginAccountRepository, IConfiguration configuration, ILoginAttemptGuard attemptGuard, IEmailSender emailSender)
        {
            _loginAccountRepository = loginAccountRepository;
            _configuration = configuration;
            _attemptGuard = attemptGuard;
            _emailSender = emailSender;
        }

        public async Task<bool> IsSessionValid(System.Security.Claims.ClaimsPrincipal principal)
        {
            if (!long.TryParse(principal.FindFirst("UserId")?.Value, out var userId))
                return false;

            var account = await _loginAccountRepository.GetByUserId(userId);
            if (account == null || !account.Active)
                return false;

            var role = principal.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
            if (!string.Equals(account.UserType ?? string.Empty, role, StringComparison.Ordinal))
                return false;

            var institutionClaim = principal.FindFirst("institutionId")?.Value;
            long? tokenInstitutionId = long.TryParse(institutionClaim, out var parsed) ? parsed : null;
            return account.InstitutionId == tokenInstitutionId;
        }

        public async Task<ApiResponse> Login(LoginRequestDTO login)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(login?.Email) || string.IsNullOrEmpty(login.Password))
                {
                    response.Success = false;
                    response.Message = InvalidCredentials;
                    return response;
                }

                var remaining = _attemptGuard.GetRemainingLockout(login.Email);
                if (remaining != null)
                {
                    response.Success = false;
                    response.Message =
                        $"Muitas tentativas de login. Tente novamente em {Math.Ceiling(remaining.Value.TotalMinutes)} minuto(s).";
                    return response;
                }

                LoginAccount? user = await _loginAccountRepository.GetByEmail(login.Email);

                var passwordOk = BCrypt.Net.BCrypt.Verify(login.Password, user?.PasswordHash ?? DummyHash);
                if (user == null || !passwordOk)
                {
                    _attemptGuard.RegisterFailure(login.Email);
                    response.Success = false;
                    response.Message = InvalidCredentials;
                    return response;
                }

                _attemptGuard.Reset(login.Email);

                if (user.Active == false)
                {
                    response.Success = false;
                    response.Message = "Usuário inativo.";
                    return response;
                }
                
                    user.LastLogin = DateTime.Now;
                await _loginAccountRepository.Update(user);

                response.Success = true;
                response.Message = "Login realizado com sucesso.";
                var token = GenerateJwtToken(user);
                response.Data = new LoginResponseDTO
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Name = user.Name,
                    UserType = user.UserType,
                    InstitutionId = user.InstitutionId,
                    Token = token
                };
                return response;
            }
            catch (Exception ex) {
                response.Success = false;
                response.Message = ApiErrors.From(ex);
                return response;
            }
        }

        public async Task<ApiResponse> RequestPasswordReset(ForgotPasswordRequestDTO request)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(request?.Email))
                {
                    response.Success = true;
                    response.Message = ForgotPasswordNeutralMessage;
                    return response;
                }

                var user = await _loginAccountRepository.GetByEmail(request.Email.Trim());

                if (user != null && user.Active)
                {
                    var code = GenerateResetCode();
                    user.PasswordResetTokenHash = HashCode(code);
                    user.PasswordResetTokenExpiresAt = DateTime.UtcNow.Add(ResetTokenLifetime);
                    await _loginAccountRepository.Update(user);

                    await _emailSender.SendAsync(
                        user.Email,
                        "Redefinição de senha",
                        BuildResetEmailBody(user.Name, code));
                }

                response.Success = true;
                response.Message = ForgotPasswordNeutralMessage;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ApiErrors.From(ex);
                return response;
            }
        }

        public async Task<ApiResponse> ResetPassword(ResetPasswordRequestDTO request)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Code) ||
                    string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Success = false;
                    response.Message = "Código ou nova senha inválidos.";
                    return response;
                }

                if (!PasswordValidator.IsValid(request.NewPassword))
                {
                    response.Success = false;
                    response.Message = PasswordValidator.MensagemInvalido;
                    return response;
                }

                var user = await _loginAccountRepository.GetByEmail(request.Email.Trim());

                var providedHash = HashCode(request.Code.Trim());
                var tokenMatches =
                    user?.PasswordResetTokenHash != null &&
                    CryptographicOperations.FixedTimeEquals(
                        Encoding.UTF8.GetBytes(user.PasswordResetTokenHash),
                        Encoding.UTF8.GetBytes(providedHash));

                var tokenValid =
                    tokenMatches &&
                    user!.PasswordResetTokenExpiresAt != null &&
                    user.PasswordResetTokenExpiresAt.Value > DateTime.UtcNow;

                if (user == null || !user.Active || !tokenValid)
                {
                    response.Success = false;
                    response.Message = "Código inválido ou expirado. Solicite um novo.";
                    return response;
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                user.PasswordResetTokenHash = null;
                user.PasswordResetTokenExpiresAt = null;
                await _loginAccountRepository.Update(user);

                _attemptGuard.Reset(user.Email);

                response.Success = true;
                response.Message = "Senha redefinida com sucesso. Faça login com a nova senha.";
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ApiErrors.From(ex);
                return response;
            }
        }

        public async Task<ApiResponse> ChangePassword(long userId, ChangePasswordRequestDTO request)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (request == null ||
                    string.IsNullOrEmpty(request.CurrentPassword) ||
                    string.IsNullOrEmpty(request.NewPassword))
                {
                    response.Success = false;
                    response.Message = "Informe a senha atual e a nova senha.";
                    return response;
                }

                if (!PasswordValidator.IsValid(request.NewPassword))
                {
                    response.Success = false;
                    response.Message = PasswordValidator.MensagemInvalido;
                    return response;
                }

                var user = await _loginAccountRepository.GetByUserId(userId);

                if (user == null || !user.Active)
                {
                    response.Success = false;
                    response.Message = "Usuário não encontrado.";
                    return response;
                }

                if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    response.Success = false;
                    response.Message = "Senha atual incorreta.";
                    return response;
                }

                if (BCrypt.Net.BCrypt.Verify(request.NewPassword, user.PasswordHash))
                {
                    response.Success = false;
                    response.Message = "A nova senha deve ser diferente da senha atual.";
                    return response;
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                await _loginAccountRepository.Update(user);

                _attemptGuard.Reset(user.Email);

                response.Success = true;
                response.Message = "Senha alterada com sucesso.";
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ApiErrors.From(ex);
                return response;
            }
        }

        private static string GenerateResetCode()
        {
            return RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        }

        private static string HashCode(string code)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(code));
            return Convert.ToHexString(bytes);
        }

        private static string BuildResetEmailBody(string? name, string code)
        {
            var saudacao = string.IsNullOrWhiteSpace(name) ? "Olá" : $"Olá, {name}";
            return $@"
<div style=""font-family:Arial,Helvetica,sans-serif;color:#1f2933;line-height:1.5"">
  <p>{saudacao},</p>
  <p>Recebemos um pedido para redefinir a senha da sua conta no Sistema de Gestão Assistencial.</p>
  <p>Use o código abaixo para criar uma nova senha:</p>
  <p style=""font-size:28px;font-weight:bold;letter-spacing:4px;margin:16px 0"">{code}</p>
  <p>O código é válido por {ResetTokenLifetime.TotalMinutes:0} minutos. Se você não solicitou a redefinição, ignore este e-mail.</p>
</div>";
        }

        private string GenerateJwtToken(LoginAccount user)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var key = jwtSection["Key"];
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var expiresIn = int.Parse(jwtSection["ExpiresInMinutes"] ?? "60");

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var keyBytes = System.Text.Encoding.UTF8.GetBytes(key);
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim("UserId", user.UserId.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email ?? string.Empty),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.UserType ?? string.Empty),
                new System.Security.Claims.Claim("institutionId", user.InstitutionId.ToString()),
            };

            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(keyBytes);
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresIn),
                signingCredentials: creds
            );

            return tokenHandler.WriteToken(token);
        }
    }

}
