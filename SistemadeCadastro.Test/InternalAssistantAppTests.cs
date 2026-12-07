using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using SistemaDeCadastro.APP.APP;
using SistemaDeCadastro.Domain.SistemaCadastroContext;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.DataTransferObject;

namespace SistemadeCadastro.Test
{
    public class InternalAssistantAppTests
    {
        private SistemaDeCadastroContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<SistemaDeCadastroContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new SistemaDeCadastroContext(options, new TestCurrentUserService());
        }

        /// <summary>
        /// Monta um acolhido com um medicamento vinculado (sem nenhuma administracao
        /// registrada) e devolve o Id do acolhido.
        /// </summary>
        private async Task<long> SeedPatientWithLinkedMedicine(SistemaDeCadastroContext context)
        {
            var patient = new Patient
            {
                Name = "Joana Teste",
                Gender = "F",
                Cpf = "00000000000",
                Observations = "o",
                BirthDate = DateTime.Today,
                CreatedAt = DateTime.Now,
                InstitutionId = 1
            };
            context.Patients.Add(patient);

            var condition = new ClinicalCondition { Name = "Pressao alta", Description = "d", Type = "t" };
            context.ClinicalConditions.Add(condition);

            var medicine = new Medicine
            {
                Name = "Losartana",
                Dosage = "50 mg",
                Description = "d",
                AdministrationRoute = "oral",
                InstitutionId = 1
            };
            context.Medicines.Add(medicine);
            await context.SaveChangesAsync();

            var pcc = new PatientClinicalCondition
            {
                PatientId = patient.Id,
                ClinicalConditionId = condition.Id,
                DiagnosisDate = DateTime.Today,
                Observations = "o"
            };
            context.PatientClinicalConditions.Add(pcc);
            await context.SaveChangesAsync();

            var mpcc = new MedicinePatientClinicalCondition
            {
                PatientClinicalConditionId = pcc.Id,
                MedicineId = medicine.Id,
                PrescribedDosage = "50 mg",
                Frequency = "1 vez ao dia",
                AdministrationTime = new TimeSpan(20, 30, 0),
                Observations = ""
            };
            context.MedicinePatientClinicalConditions.Add(mpcc);
            await context.SaveChangesAsync();

            return patient.Id;
        }

        // Regressao: com um acolhido selecionado (PatientId != 0), a pergunta sobre
        // administracoes de hoje era desviada para a lista de medicamentos vinculados.
        [Fact]
        public async Task TodayAdministrations_WithPatientSelected_RoutesToAdministrations_NotLinkedMedicines()
        {
            using var context = CreateContext(nameof(TodayAdministrations_WithPatientSelected_RoutesToAdministrations_NotLinkedMedicines));
            var patientId = await SeedPatientWithLinkedMedicine(context);
            var app = new InternalAssistantApp(context);

            var result = await app.Ask(new AskInternalAssistantDTO
            {
                PatientId = patientId,
                Question = "Quais administrações foram feitas hoje?",
                ReferenceDate = DateTime.Today
            });

            Assert.True(result.Success);
            var answer = Assert.IsType<string>(result.Data);
            Assert.Contains("Nenhuma administração", answer);
            Assert.DoesNotContain("Medicamentos vinculados", answer);
        }

        // Garante que o ramo de medicamentos do acolhido continua funcionando.
        [Fact]
        public async Task PatientMedicine_WithPatientSelected_ListsLinkedMedicines()
        {
            using var context = CreateContext(nameof(PatientMedicine_WithPatientSelected_ListsLinkedMedicines));
            var patientId = await SeedPatientWithLinkedMedicine(context);
            var app = new InternalAssistantApp(context);

            var result = await app.Ask(new AskInternalAssistantDTO
            {
                PatientId = patientId,
                Question = "Quais medicamentos estão vinculados a este paciente?"
            });

            Assert.True(result.Success);
            var answer = Assert.IsType<string>(result.Data);
            Assert.Contains("Medicamentos vinculados", answer);
            Assert.Contains("Losartana", answer);
        }

        // Com um acolhido selecionado, a pergunta de resumo deve cair no resumo do dia.
        [Fact]
        public async Task DailySummary_WithPatientSelected_RoutesToSummary()
        {
            using var context = CreateContext(nameof(DailySummary_WithPatientSelected_RoutesToSummary));
            var patientId = await SeedPatientWithLinkedMedicine(context);
            var app = new InternalAssistantApp(context);

            var result = await app.Ask(new AskInternalAssistantDTO
            {
                PatientId = patientId,
                Question = "Resumo do dia.",
                ReferenceDate = DateTime.Today
            });

            Assert.True(result.Success);
            var answer = Assert.IsType<string>(result.Data);
            Assert.Contains("Resumo de hoje:", answer);
            Assert.DoesNotContain("Medicamentos vinculados", answer);
        }

        // Pergunta vazia deve ser rejeitada.
        [Fact]
        public async Task EmptyQuestion_ReturnsError()
        {
            using var context = CreateContext(nameof(EmptyQuestion_ReturnsError));
            var app = new InternalAssistantApp(context);

            var result = await app.Ask(new AskInternalAssistantDTO { Question = "   " });

            Assert.False(result.Success);
        }
    }
}
