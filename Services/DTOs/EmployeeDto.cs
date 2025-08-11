using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string DepartmentName { get; set; } = default!;
        public DateTime HireDate { get; set; }
        public string Status { get; set; } = default!;
    }
}
