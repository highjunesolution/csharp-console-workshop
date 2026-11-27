using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workshop15_dto_validation.Data;
using Dtos.Employee;
using workshop15_dto_validation.Models;

namespace workshop15_dto_validation.Controllers
{
    // [Route("api/[controller]/[action]")]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> Create(
            [FromBody] CreateEmployeeRequest request
        )
        {
            // 1. เช็ก EmployeeCode ซ้ำ
            bool exists = await _db.Employees.AnyAsync(e => e.EmployeeCode == request.EmployeeCode);

            // 2. ถ้าซ้ำ
            // ModelState.AddModelError(...)
            // return ValidationProblem(...)
            if (exists)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code already exists"
                );
                return ValidationProblem(ModelState);
            }

            // 3. Mapping request → Employee
            Employee employee = new()
            {
                EmployeeCode = request.EmployeeCode,
                FullName = request.FullName,
                Department = request.Department,
            };

            // 4. Add
            _db.Employees.Add(employee);

            // 5. SaveChangesAsync
            await _db.SaveChangesAsync();

            // 6. Mapping Employee → EmployeeResponse
            EmployeeResponse response = new()
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Department = employee.Department,
                IsActive = employee.IsActive,
            };

            // 7. CreatedAtAction(...)
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
        {
            EmployeeResponse? response = await _db
                .Employees.Where(e => e.Id == id)
                .Select(e => new EmployeeResponse
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    Department = e.Department,
                    IsActive = e.IsActive,
                })
                .FirstOrDefaultAsync();

            if (response is null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAll()
        {
            List<EmployeeResponse> employees = await _db
                .Employees.OrderBy(e => e.Id)
                .Select(e => new EmployeeResponse
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    Department = e.Department,
                    IsActive = e.IsActive,
                })
                .ToListAsync();

            return Ok(employees);
        }
    }
}
