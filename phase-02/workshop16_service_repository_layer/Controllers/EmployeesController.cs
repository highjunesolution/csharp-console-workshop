using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workshop16_service_repository_layer.Dtos.Employee;
using workshop16_service_repository_layer.Services;

namespace workshop16_service_repository_layer.Controllers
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

        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> Create(
            [FromBody] CreateEmployeeRequest request
        )
        {
            EmployeeResponse? response = await _employeeService.CreateAsync(request);

            if (response is null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeCode),
                    "Employee code already exists"
                );

                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAll()
        {
            var response = await _employeeService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
        {
            var response = await _employeeService.GetByIdAsync(id);

            if (response is null)
            {
                return NotFound();
            }

            return Ok(response);
        }
    }
}
