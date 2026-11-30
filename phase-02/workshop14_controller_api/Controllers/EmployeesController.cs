using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workshop14_controller_api.Data;
using workshop14_controller_api.Models;

namespace workshop14_controller_api.Controllers
{   
    // /api/employees
    
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<Employee>>> GetAll()
        {
            List<Employee> employees = await _db.Employees
                                                    .OrderBy(e=>e.Id)
                                                    .ToListAsync();
            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetById(int id)
        {
            Employee? employee = await _db.Employees.FindAsync(id);
            if(employee is null)
            {
                return NotFound();
            }

            return Ok(employee);
        }
    }
}
