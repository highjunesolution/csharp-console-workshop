using workshop07_linq_ieumerable_ireadonlylist.Models;

namespace workshop07_linq_ieumerable_ireadonlylist.Services
{
    public class EmployeeManager
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeManager(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public void Register(Employee emlpoyee)
        {
            _employeeService.Add(emlpoyee);
        }

        public Employee? FindEmployee(string employeeCode)
        {
            return _employeeService.FindByCode(employeeCode);
        }

        public IReadOnlyList<Employee> GetEmployees()
        {
            return _employeeService.GetAll();
        }

        public IEnumerable<Employee> SearchByDepartment(string department)
        {
            return _employeeService
                .GetAll()
                .Where(e =>
                    string.Equals(department, e.Department, StringComparison.OrdinalIgnoreCase)
                );
        }

        public IEnumerable<Employee> SearchByName(string search)
        {
            return _employeeService
                .GetAll()
                .Where(e => e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Employee> GetEmployeesByPay()
        {
            return _employeeService.GetAll().OrderByDescending(e=>e.CalculatePay());
        }

        public decimal GetGrandTotalPay()
        {
            return _employeeService.GetAll().Sum(e=>e.CalculatePay());
        }

        public IEnumerable<string> GetEmployeeNames()
        {
            return _employeeService.GetAll().Select(e=>e.FullName);
        }
    }
}
