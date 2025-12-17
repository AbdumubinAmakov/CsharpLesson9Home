using System;
using Domain;
using Domain.Models;
namespace Infrastructure.Services;

public class DepartamentService
{
    
    private List<Department> departments = new List<Department>();
    public void AddDepartment(Department department)
    {
        departments.Add(department);
    }
    public List<Department> GetDepartments()
    {
        return departments;
    }
    public int CountDepartaments()
    {
        return departments.Count();
    }

}
