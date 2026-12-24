using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop21_authorization_role.Authorization;
using workshop21_authorization_role.Common;
using workshop21_authorization_role.Dtos.Employee;
using workshop21_authorization_role.Services;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [Authorize(Policy = AppPermission.EmployeesRead)]
        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAll()
        {
            List<EmployeeResponse> employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        [Authorize(Policy = AppPermission.EmployeesRead)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
        {
            EmployeeResponse? employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [Authorize(Policy = AppPermission.EmployeesRead)]
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetPage(
            [FromQuery] EmployeeQueryRequest request
        )
        {
            PagedResult<EmployeeResponse> result = await _employeeService.GetPageResultAsync(
                request
            );
            return Ok(result);
        }

        [Authorize(Policy = AppPermission.EmployeeCreate)]
        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> Create(
            [FromBody] CreateEmployeeRequest request
        )
        {
            EmployeeResponse? result = await _employeeService.CreateEmployeeAsync(request);

            if (result == null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code already exists"
                );
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize(Policy = AppPermission.EmployeesDelete)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            bool result = await _employeeService.DeleteByIdAsync(id);

            if(!result) return NotFound();

            return NoContent();
        }

        [Authorize(Policy = AppPermission.EmployeesUpdate)]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> Update([FromBody] UpdateEmployeeRequest request, [FromRoute] int id)
        {
            UpdateEmployeeResult result = await _employeeService.UpdateEmployeeAsync(request, id);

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
    }
}
