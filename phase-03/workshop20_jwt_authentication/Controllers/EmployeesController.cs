using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop20_jwt_authentication.Dtos.Employee;
using workshop20_jwt_authentication.Services;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAll()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee is null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> Create(
            [FromBody] CreateEmployeeRequest request
        )
        {
            var result = await _employeeService.CreateAsync(request);
            if (result is null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code already exists"
                );
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(GetById), new { Id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> Update([FromRoute] int id,[FromBody] UpdateEmployeeRequest request)
        {
            var result = await _employeeService.UpdateAsync(id, request);
            if(result.Status == UpdateEmployeeStatus.NotFound)
            {
                return NotFound();
            }

            if(result.Status == UpdateEmployeeStatus.DuplicateEmployeeCode)
            {
                ModelState.AddModelError(nameof(request.EmployeeCode), "Employee code already exists");
                return ValidationProblem(ModelState);
            }

            return Ok(result.Employee);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id )
        {
            var result = await _employeeService.DeleteByIdAsync(id);
            if(!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
