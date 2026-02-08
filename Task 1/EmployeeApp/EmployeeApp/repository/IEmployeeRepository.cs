using EmployeeApp.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.repository
{
    public interface IEmployeeRepository
    {
        public List<Employee> AllEmployee();
        public bool Add(Employee employee);
    }
}
