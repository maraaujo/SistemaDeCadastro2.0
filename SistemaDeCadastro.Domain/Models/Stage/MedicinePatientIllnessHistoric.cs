using System;

namespace SistemaDeCadastro.Domain.Models.Stage;

public class MedicinePatientIllnessHistoric
{
    public long Id { get; set; }

    public long IdMedicinePatientIllness { get; set; }
    public DateTime? LastTime { get; set; }

    public MedicinePatientIllness? MedicinePatientIllness { get; set; }
}
