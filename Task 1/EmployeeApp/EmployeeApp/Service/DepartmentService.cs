using EmployeeApp.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Service
{
    public class DepartmentService
    {
        public Dictionary<string, decimal> GetDepartmentSalaryExpenditure(List<Employee> employees) 
        {
            return employees
                .GroupBy(e => e.Department, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Salary));
        }
    }
}
