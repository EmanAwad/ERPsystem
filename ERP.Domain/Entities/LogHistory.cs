using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class LogHistory
    {
        public int Id { get; set; }
        public string Action { get; set; } = default!;
        public string EntityName { get; set; } = default!;
        public int EntityId { get; set; } = default!;
        public DateTime Timestamp { get; set; }
    }
}

