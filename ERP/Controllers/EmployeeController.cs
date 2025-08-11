using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class EmployeeController : ControllerBase
        {
            private readonly IEmployeeService _employeeService;

            public EmployeeController(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }

            // GET: api/employee
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var employees = await _employeeService.GetAllAsync();
                return Ok(employees);
            }

            // GET: api/employee/{id}
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var employee = await _employeeService.GetByIdAsync(id);
                if (employee == null)
                    return NotFound(new { message = $"Employee with ID {id} not found" });

                return Ok(employee);
            }

            // POST: api/employee
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var created = await _employeeService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }

            // PUT: api/employee/{id}
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (id != dto.Id)
                    return BadRequest(new { message = "ID in URL and body do not match" });

                var updated = await _employeeService.UpdateAsync(id,dto);
                if (updated == null)
                    return NotFound(new { message = $"Employee with ID {id} not found" });

                return NoContent();
            }

            // DELETE: api/employee/{id}
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var deleted = await _employeeService.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = $"Employee with ID {id} not found" });

                return NoContent();
            }
        }
}
