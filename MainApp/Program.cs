using Domain.Models;
using Infrastructure.Services;

var employeServices = new EmployeeService();
var employee1 = new Employee()
{
    Firstname = "Abdumubin",
    Lastname = "Amakov",
    BirthDate = "20",
    Salary = 1000,
    Department = "Famely"
};

var departmentServices = new DepartamentService();
var deparment1 = new Department()
{
    Name = "Abdumubin",
    Description = "...",
    Manager = "Abdu",
};

employeServices.AddEmployee(employee1);
departmentServices.AddDepartment(deparment1);

List<Employee> employees = employeServices.GetEmployees();
foreach(var employ in employees)
{
    System.Console.WriteLine($"{employ.Firstname} {employ.BirthDate} {employ.Lastname} {employ.Department} {employ.Salary}");
}
List<Department> departments = departmentServices.GetDepartments();
foreach(var departmen in departments)
{
    System.Console.WriteLine($"{departmen.Name} {departmen.Description}  {departmen.Manager}");
}