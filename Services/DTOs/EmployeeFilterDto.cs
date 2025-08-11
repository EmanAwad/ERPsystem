using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class EmployeeFilterDto
    {
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? SortBy { get; set; } // name or hireDate
        public bool SortDesc { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }
}
