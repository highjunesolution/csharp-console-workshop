using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop19_authentication_fundamentals.Common;
using workshop19_authentication_fundamentals.Dtos;
using workshop19_authentication_fundamentals.Services;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Controllers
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
        public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll([FromQuery] EmployeeQueryRequest query)
        {
            var result = await _employeeService.GetPagedAsync(query);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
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
            var employee = await _employeeService.CreateAsync(request);

            if (employee is null)
            {
                ModelState.AddModelError(nameof(request.EmployeeCode), "Employee already exists");
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(GetByID), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UpdateEmployeeResult>> Update([FromRoute] int id,[FromBody] UpdateEmployeeRequest request)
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

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await _employeeService.DeleteByIdAsync(id);

            if(result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
