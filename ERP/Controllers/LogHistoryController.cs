using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class LogHistoryController : ControllerBase
        {
            private readonly ILogHistoryService _logHistoryService;

            public LogHistoryController(ILogHistoryService logHistoryService)
            {
                _logHistoryService = logHistoryService;
            }

            // GET: api/loghistory
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var logs = await _logHistoryService.GetAllAsync();
                return Ok(logs);
            }

            // GET: api/loghistory/{id}
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var log = await _logHistoryService.GetByIdAsync(id);
                if (log == null)
                    return NotFound(new { message = $"Log entry with ID {id} not found" });

                return Ok(log);
            }

    }
}
