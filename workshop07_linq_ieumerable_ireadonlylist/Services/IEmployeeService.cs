using workshop07_linq_ieumerable_ireadonlylist.Models;

namespace workshop07_linq_ieumerable_ireadonlylist.Services
{
    public interface IEmployeeService
    {
        void Add(Employee employee);
        Employee? FindByCode(string employeeCode);
        IReadOnlyList<Employee> GetAll();
    }
}
