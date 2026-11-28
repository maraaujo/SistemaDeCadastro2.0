namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class MaintenanceCountsDTO
    {
        public int Patients { get; set; }

        public int Responsibles { get; set; }

        public int PatientClinicalConditions { get; set; }

        public int ScheduledMedicines { get; set; }

        public int MedicationAdministrations { get; set; }

        public int Appointments { get; set; }

        public int Payments { get; set; }

        public int PatientEmployees { get; set; }

        public int Employees { get; set; }

        public int Departments { get; set; }

        public int Medicines { get; set; }

        public int Total =>
            Patients + Responsibles + PatientClinicalConditions + ScheduledMedicines +
            MedicationAdministrations + Appointments + Payments + PatientEmployees +
            Employees + Departments + Medicines;
    }
}
