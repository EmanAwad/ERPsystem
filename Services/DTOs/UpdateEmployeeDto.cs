using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class UpdateEmployeeDto
    {
        public int Id { get; set; } = default;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int DepartmentId { get; set; }
        public DateTime HireDate { get; set; }
        public string Status { get; set; } = ERP.Domain.Enums.Status.Active.ToString();
    }
}
