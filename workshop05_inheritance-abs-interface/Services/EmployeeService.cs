namespace workshop05_inheritance_abs_interface.Services
{
    public class EmployeeService : IEmployeeService // EmployeeService implements IEmployeeService
    {
        private readonly List<Employee> _employees = new();
        // private List<Employee> _employees = new List<Employee>(); เหมือนกัน

        public void Add(Employee employee)
        {
            if (FindByCode(employee.EmployeeCode) is not null)
            {
                throw new ArgumentException("Employee code already exists");
            }

            _employees.Add(employee);
        }


        public Employee? FindByCode(string employeeCode)
        {
            foreach (Employee employee in _employees)
            {
                if (string.Equals(employee.EmployeeCode, employeeCode, StringComparison.OrdinalIgnoreCase))
                {
                    return employee;
                }
            }

            return null;
        }

        public List<Employee> GetAll()
        {
            return _employees;
        }
    }
}