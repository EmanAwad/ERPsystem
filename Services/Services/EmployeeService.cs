using AutoMapper;
using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _unitOfWork.Employees
                .FindAsync(e => e.Id == id);

            var entity = employee.FirstOrDefault();
            return entity == null ? null : _mapper.Map<EmployeeDto>(entity);
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees = await _unitOfWork.Employees
                .FindAsync(_ => true);

            return _mapper.Map<List<EmployeeDto>>(employees);
        }

        public async Task<List<EmployeeDto>> GetFilteredAsync(EmployeeFilterDto filter)
        {
            var query = _unitOfWork.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(e => e.Name.Contains(filter.Name));

            if (filter.DepartmentId.HasValue)
                query = query.Where(e => e.DepartmentId == filter.DepartmentId);

            if (!string.IsNullOrWhiteSpace(filter.Status))
                query = query.Where(e => e.Status.ToString() == filter.Status);

            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
                query = query.Where(e => e.HireDate >= filter.StartDate && e.HireDate <= filter.EndDate);

            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                if (filter.SortBy.ToLower() == "name")
                    query = filter.SortDesc ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name);
                else if (filter.SortBy.ToLower() == "hiredate")
                    query = filter.SortDesc ? query.OrderByDescending(e => e.HireDate) : query.OrderBy(e => e.HireDate);
            }

            // Pagination
            if (filter.PageNumber.HasValue && filter.PageSize.HasValue)
            {
                int skip = (filter.PageNumber.Value - 1) * filter.PageSize.Value;
                query = query.Skip(skip).Take(filter.PageSize.Value);
            }

            var employees = await query.ToListAsync();
            return _mapper.Map<List<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto> AddAsync(CreateEmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            await _unitOfWork.Employees.AddAsync(employee);

            await _unitOfWork.Logs.AddAsync(new LogHistory
            {
                Action = ActionType.Create.ToString(),
                EntityName = nameof(Employee),
                EntityId = employee.Id,
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var existing = await _unitOfWork.Employees.GetByIdAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            await _unitOfWork.Employees.UpdateAsync(existing);

            await _unitOfWork.Logs.AddAsync(new LogHistory
            {
                Action = ActionType.Update.ToString(),
                EntityName = nameof(Employee),
                EntityId = existing.Id,
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<EmployeeDto>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _unitOfWork.Employees.GetByIdAsync(id);
            if (existing == null) return false;

            _unitOfWork.Employees.Remove(existing);

            await _unitOfWork.Logs.AddAsync(new LogHistory
            {
                Action = ActionType.Delete.ToString(),
                EntityName = nameof(Employee),
                EntityId = existing.Id,
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
