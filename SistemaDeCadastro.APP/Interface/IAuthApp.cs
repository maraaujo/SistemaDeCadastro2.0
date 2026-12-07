using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.Interface
{
    public interface IAuthApp
    {
        Task<ApiResponse> Login(LoginRequestDTO login);

        Task<ApiResponse> RequestPasswordReset(ForgotPasswordRequestDTO request);

        Task<ApiResponse> ResetPassword(ResetPasswordRequestDTO request);

        Task<ApiResponse> ChangePassword(long userId, ChangePasswordRequestDTO request);

        Task<bool> IsSessionValid(System.Security.Claims.ClaimsPrincipal principal);

    }
}
