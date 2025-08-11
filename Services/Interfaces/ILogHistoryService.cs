using ERP.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Interfaces
{
    public interface ILogHistoryService
    {
        Task<IEnumerable<LogHistoryDto>> GetAllAsync();

        Task<LogHistoryDto?> GetByIdAsync(int id);
    }
}
