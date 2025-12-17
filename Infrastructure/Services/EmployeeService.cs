using Domain.Models;

namespace Infrastructure.Services;

public class EmployeeService
{
    private List<Employee> employees = new List<Employee>();
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }
    public List<Employee> GetEmployees()
    {
        return employees;
    }
    public int CountEmployees()
    {
        return employees.Count();
    }
}
