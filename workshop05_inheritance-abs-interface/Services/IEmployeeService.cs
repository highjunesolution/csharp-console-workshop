namespace workshop05_inheritance_abs_interface.Services
{
    public interface IEmployeeService
    {
        void Add(Employee employee);
        Employee? FindByCode(string employeeCode);
        List<Employee> GetAll();
    }
}