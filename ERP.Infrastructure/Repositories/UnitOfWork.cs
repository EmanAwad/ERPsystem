using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<Employee> Employees { get; }
        public IRepository<Department> Departments { get; }
        public IRepository<LogHistory> Logs { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Employees = new Repository<Employee>(_context);
            Departments = new Repository<Department>(_context);
            Logs = new Repository<LogHistory>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
