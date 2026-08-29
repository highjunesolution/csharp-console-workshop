namespace workshop06_di_service_layer.Services
{
    public interface IEmployeeService
    {
        void Add(Employee employee);
        Employee? FindByCode(string employeeCode);
        List<Employee> GetAll();
    }
}