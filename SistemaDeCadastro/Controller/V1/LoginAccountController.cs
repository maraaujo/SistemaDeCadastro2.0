using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SistemaDeCadastro.APP.APP;
using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;

namespace SistemaDeCadastro.Controller.V1
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoginAccountController : ControllerBase
    {
        private IConfiguration _configuration;
        private readonly ILoginAccountApp _app;
        private readonly IAuthApp _authApp;

        public LoginAccountController(IConfiguration configuration, ILoginAccountApp app, IAuthApp authApp)
        {
            this._configuration = configuration;
            this._app = app;
            this._authApp = authApp;
        }
        [HttpPost("Login")]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginRequestDTO login)
        {
            var ret = await _authApp.Login(login);
            
            return Ok(ret);
        }
        [HttpPost("ForgotPassword")]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDTO request)
        {
            var ret = await _authApp.RequestPasswordReset(request);
            return Ok(ret);
        }

        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDTO request)
        {
            var ret = await _authApp.ResetPassword(request);
            return Ok(ret);
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDTO request)
        {
            if (!long.TryParse(User.FindFirst("UserId")?.Value, out var userId))
                return Unauthorized();

            var ret = await _authApp.ChangePassword(userId, request);
            return Ok(ret);
        }

        [HttpGet("GetLoginAccountById/{id}")]
        public async Task<IActionResult> GetLoginAccountById(long id)
        {
            var item = await _app.GetById(id);
            return Ok(item);
        }

        [HttpGet("GetMyAccount")]
        public async Task<IActionResult> GetMyAccount()
        {
            if (!long.TryParse(User.FindFirst("UserId")?.Value, out var userId))
                return Unauthorized();

            var item = await _app.GetByUserId(userId);
            return Ok(item);
        }

        [HttpGet("GetAllLoginAccounts")]
        public async Task<IActionResult> GetAllLoginAccounts()
        {
            var items = await _app.GetAll();
            return Ok(items);
        }

        [HttpPost("CreateLoginAccount")]
        public async Task<IActionResult> CreateLoginAccount(CreateLoginAccountDTO entity)
        {
            var ret = await _app.Create(entity);
            return Ok(ret);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateLoginAccount(UpdateLoginAccountDTO entity)
        {
            var ret = await _app.Update(entity);
            return Ok(ret);
        }

        [HttpDelete("DeleteLoginAccount/{idLoginAccount}")]
        public async Task<IActionResult> DeleteLoginAccount(long idLoginAccount)
        {
            var ret = await _app.Delete(idLoginAccount);
            return Ok(ret);
        }
    }
}
