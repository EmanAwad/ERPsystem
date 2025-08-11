using AutoMapper;
using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Services
{
    public class LogHistoryService : ILogHistoryService
    {
        private readonly IRepository<LogHistory> _logRepository;
        private readonly IMapper _mapper;

        public LogHistoryService(IRepository<LogHistory> logRepository, IMapper mapper)
        {
            _logRepository = logRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LogHistoryDto>> GetAllAsync()
        {
            var logs = await _logRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LogHistoryDto>>(logs);
        }

        public async Task<LogHistoryDto?> GetByIdAsync(int id)
        {
            var log = await _logRepository.GetByIdAsync(id);
            return log == null ? null : _mapper.Map<LogHistoryDto>(log);
        }
    }
}
