using Microsoft.Identity.Client;
using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Infra.Interface;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Pageds;

namespace SistemaDeCadastro.APP.APP
{
    public class MedicineApp : IMedicineApp
    {
        private readonly IMedicineRepository _medicineRepository;
        private readonly ICurrentUserServiceContext _currentUserService;
        public MedicineApp(IMedicineRepository medicineRepository, ICurrentUserServiceContext currentUserService)
        {
            this._medicineRepository = medicineRepository;  
            this._currentUserService = currentUserService;
        }

        public async Task<List<Medicine>> GetAll() =>
            await this._medicineRepository.GetAllReadOnly();
        public async Task<List<Medicine>> GetMedicineId(long id) =>
            await this._medicineRepository.GetMedicineById(id);
        public async Task GetMedicineByAnyValorString(string medicine) =>
            await this._medicineRepository.GetMedicineByAnyValorString(medicine);

        public async Task<ApiResponse> CreateMedicine(CreateMedicineDTO medicine)
        {
            ApiResponse ret = new();
            try
            {
                Medicine newMedicine = new();
              
                newMedicine.Description = medicine.Description ?? string.Empty;
                newMedicine.Dosage = medicine.Dosage;
                newMedicine.Name = medicine.Name;
                newMedicine.AdministrationRoute = medicine.AdministrationRoute;
                var institutionId = _currentUserService.InstitutionId;

                if (!institutionId.HasValue)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
                    return ret;
                }

                newMedicine.InstitutionId = institutionId.Value;
                await this._medicineRepository.CreateMedicine(newMedicine);
                ret.Success = true;
            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }
            return ret;
        }

        public async Task<ApiResponse> UpdateMedicine(UpdateMedicineDTO medicine)
        {
            ApiResponse ret = new();

            try
            {
                Medicine updateMedicine = (await this._medicineRepository.GetMedicineById(medicine.Id)).FirstOrDefault();

                if (updateMedicine == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Medicamento não encontrado.";
                    return ret;
                }

                updateMedicine.Name = medicine.Name;
                updateMedicine.Description = medicine.Description ?? string.Empty;
                updateMedicine.Dosage = medicine.Dosage;
               
                updateMedicine.AdministrationRoute = medicine.AdministrationRoute;
                await this._medicineRepository.UpdateMedicine(updateMedicine);
                ret.Success = true;
            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }
            return ret;
        }

        public async Task<ApiResponse> DeleteMedicine(MedicineDTO medicine)
        {
            ApiResponse ret = new();
            try
            {
                Medicine idToDelete = (await this._medicineRepository.GetMedicineById(medicine.Id)).FirstOrDefault();

                if (idToDelete == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Medicamento não encontrado.";
                    return ret;
                }

                // Medicamento usado em prescricao de acolhido (FK Restrict): o MySQL bloquearia a
                // exclusao com um erro generico, entao avisa com uma mensagem clara.
                if (await this._medicineRepository.IsInUse(idToDelete.Id))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.";
                    return ret;
                }

                await this._medicineRepository.DeleteMedicine(idToDelete);
                ret.Success = true;
            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }
            return ret;

        }
        public async Task<PagedMedicineDTO> GetMedicineByFilter(MedicineFilterDTO filter)
        { return await this._medicineRepository.GetMedicineByFilter(filter); }
        
    }
}
