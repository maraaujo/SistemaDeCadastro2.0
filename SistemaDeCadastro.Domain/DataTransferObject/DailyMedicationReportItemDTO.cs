using System;

namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class DailyMedicationReportItemDTO
    {
        public long MedicinePatientClinicalConditionId { get; set; }
        public long PatientId { get; set; }
        public string PatientName { get; set; }
        public string MedicineName { get; set; }
        public string Dosage { get; set; }
        public string Frequency { get; set; }
        public string ResponsibleEmployeeName { get; set; }

        public TimeSpan? AdministrationTime { get; set; }
        public DateTimeOffset ScheduledDateTime { get; set; }

        public DateTimeOffset? AdministeredDateTime { get; set; }

        public string Status { get; set; }

        public string Observations { get; set; }
    }
}
