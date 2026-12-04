using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop18_search_sort_pagination.Common;
using workshop18_search_sort_pagination.Dtos.Employee;
using workshop18_search_sort_pagination.Services;

namespace workshop18_search_sort_pagination.Controllers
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

        // AllEmployees GET api/employees
        [HttpGet]
        public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll([FromQuery] EmployeeQueryRequest request)
        {   
            PagedResult<EmployeeResponse> result = await _employeeService.GetPagedAsync(request);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> GetByID([FromRoute] int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee is null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> Post(
            [FromBody] CreateEmployeeRequest request
        )
        {
            var employee = await _employeeService.CreateAsync(request);

            if (employee is null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code Already exists"
                );
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(GetByID), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> Put([FromRoute] int id, [FromBody] UpdateEmployeeRequest request)
        {
            var response = await _employeeService.UpdateAsync(id, request);
            if(response.Status == Services.Results.UpdateEmployeeStatus.NotFound)
            {
                return NotFound();
            }

            if(response.Status == Services.Results.UpdateEmployeeStatus.DuplicateEmployeeCode)
            {
                ModelState.AddModelError(nameof(request.EmployeeCode), "Employee code already exists");
                return ValidationProblem(ModelState);
            }

            return Ok(response.Employee);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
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
