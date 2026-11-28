using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
namespace SistemaDeCadastro.Controller.V1
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MedicinePatientClinicalConditionController : ControllerBase
    {
        private IConfiguration _configuration;
        private readonly IMedicinePatientClinicalConditionApp _app;

        public MedicinePatientClinicalConditionController(IConfiguration configuration, IMedicinePatientClinicalConditionApp app)
        {
            this._configuration = configuration;
            this._app = app;
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            var item = await _app.GetById(id);
            return Ok(item);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _app.GetAll();
            return Ok(items);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateMedicinePatientClinicalConditionDTO entity)
        {
            var ret = await _app.Create(entity);
            return Ok(ret);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(long id, UpdateMedicinePatientClinicalConditionDTO entity)
        {
            entity.Id = id;

            var ret = await _app.Update(entity);
            return Ok(ret);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var ret = await _app.Delete(id);
            return Ok(ret);
        }

        // Limpeza global: apaga TODOS os medicamentos programados e as administracoes
        // vinculadas, de TODAS as instituicoes. Restrito ao administrador da plataforma
        // (policy SaasAdmin); o App reforca a mesma checagem.
        [Authorize(Policy = "SaasAdmin")]
        [HttpDelete("DeleteAll")]
        public async Task<IActionResult> DeleteAll()
        {
            var ret = await _app.DeleteAllScheduledMedicinesGlobal();
            return Ok(ret);
        }

        [HttpGet("GetByPatientClinicalConditionId")]
        public async Task<IActionResult> GetByPatientClinicalConditionId(long patientClinicalConditionId)
        {
            var ret = await _app.GetByPatientClinicalConditionId(patientClinicalConditionId);
            return Ok(ret);
        }

        
        [HttpPost("GetMedicinePatientClinicalConditionByFilter")]
        public async Task<IActionResult> GetMedicinePatientClinicalConditionByFilter(MedicinePatientClinicalConditionFilterDTO filter)
        {
            var ret = await _app.GetMedicinePatientClinicalConditionByFilter(filter);
            return Ok(ret);
        }
    }
}
