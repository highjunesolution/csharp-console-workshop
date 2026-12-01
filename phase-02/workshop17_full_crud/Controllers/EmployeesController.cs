using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop17_full_crud.Dtos.Employee;
using workshop17_full_crud.Services;
using workshop17_full_crud.Services.Results;

namespace workshop17_full_crud.Controllers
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
            List<EmployeeResponse> employees = await _employeeService.GetAllAsync();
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
        public async Task<ActionResult<EmployeeResponse>> Create([FromBody] CreateEmployeeRequest request)
        {
            var response = await _employeeService.CreateAsync(request);
            if (response is null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code already exists!"
                );
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(
                nameof(GetById), 
                new { id = response.Id }, 
                response
            );
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> Update([FromRoute] int id, [FromBody] UpdateEmployeeRequest request)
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
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            bool deleted = await _employeeService.DeleteAsync(id);

            if(!deleted)
            {
                return NotFound();
            }

            return NoContent();
            
        }
    }
}
