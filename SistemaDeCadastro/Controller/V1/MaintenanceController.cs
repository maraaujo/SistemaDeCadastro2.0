using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeCadastro.APP.Interface;

namespace SistemaDeCadastro.Controller.V1
{
    // Manutencao de dados do SaaS: limpezas globais (todas as instituicoes).
    // Acesso restrito ao administrador da plataforma pela policy "SaasAdmin"
    // (usuario autenticado, com papel administrativo e sem vinculo a uma instituicao).
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "SaasAdmin")]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceApp _app;

        public MaintenanceController(IMaintenanceApp app)
        {
            _app = app;
        }

        [HttpGet("Summary")]
        public async Task<IActionResult> GetSummary()
        {
            var ret = await _app.GetSummary();
            return Ok(ret);
        }

        [HttpDelete("DeleteAllPatients")]
        public async Task<IActionResult> DeleteAllPatients()
        {
            var ret = await _app.DeleteAllPatients();
            return Ok(ret);
        }

        [HttpDelete("ResetSystemData")]
        public async Task<IActionResult> ResetSystemData()
        {
            var ret = await _app.ResetSystemData();
            return Ok(ret);
        }
    }
}
