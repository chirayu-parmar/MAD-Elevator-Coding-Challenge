using EmployeeApp.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Service
{
    public class EmployeeService
    {
        public Employee GetHighestPaidEmployee(List<Employee> employees) 
        {
            if (employees == null || employees.Count == 0)
                throw new Exception("Employee list is null or empty.");

            return employees.OrderByDescending(e => e.Salary).First();
        }

        public decimal GetEmployeeAverageSalary(List<Employee> employees) 
        {
            if (employees == null || employees.Count == 0)
                throw new Exception("Employee list is null or empty.");
            return employees.Average(e => e.Salary);
        }
    }
}
