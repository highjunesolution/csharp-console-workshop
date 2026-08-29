
using workshop06_di_service_layer;
using workshop06_di_service_layer.Services;

class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    // EmployeeManager ประกาศเพียงว่า “ฉันต้องการสิ่งที่ทำตามสัญญา IEmployeeService” 
    // แต่ไม่ได้ตัดสินใจเองว่าจะใช้ implementation ตัวไหน ผู้สร้างจากภายนอกเป็นคนเลือกให้:
    // new EmployeeManager(new EmployeeService());

    // จึงสามารถเปลี่ยน implementation ได้ เช่น:
    // new EmployeeManager(new DatabaseEmployeeService());
    // new EmployeeManager(new ApiEmployeeService());
    // new EmployeeManager(new FakeEmployeeService());
    public EmployeeManager(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public void Register(Employee employee)
    {
        _employeeService.Add(employee);
    }

    public Employee? FindEmployee(string employeeCode)
    {
        return _employeeService.FindByCode(employeeCode);
    }

    public List<Employee> GetEmployees()
    {
        return _employeeService.GetAll();
    }
}