using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastro.Domain.Models.Stage
{
    public class Employee
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string Cpf { get; set; }

        public string Position { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
        public long? InstitutionId { get; set; }
        public virtual Institution Institution { get; set; }
        public DateTime AdmissionDate { get; set; }

        // Funcionario que saiu da instituicao fica inativo em vez de ser apagado: o historico continua apontando para ele.
        public bool Active { get; set; } = true;

        public long? DepartmentId { get; set; }

        public virtual Department Department { get; set; }

        public virtual ICollection<PatientEmployee> PatientEmployees { get; set; }
    }
}
