using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.model
{
    public class Employee
    {
        private int employeeId;
        private string firstName;
        private string lastName;
        private string department;
        private decimal salary;

        public Employee(int employeeId,
            string firstName,
            string lastName,
            string department,
            decimal salary) {

            this.employeeId = employeeId;
            this.firstName = firstName.Trim();
            this.lastName = lastName.Trim();
            this.department = department.Trim();
            this.salary = salary;
        }

        public int EmployeeId
        {
            get => employeeId;
        }
        public string FirstName
        {
            get => firstName;
        }

        public string LastName
        {
            get => lastName;
        }

        public string Department
        {
            get => department;
        }

        public decimal Salary
        {
            get => salary;
        }

        public override bool Equals(object? obj)
        {
            return obj is Employee employee &&
                   employeeId == employee.employeeId &&
                   string.Equals(firstName, employee.firstName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(lastName, employee.lastName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(department, employee.department, StringComparison.OrdinalIgnoreCase) &&
                   salary == employee.salary;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                employeeId,
                firstName?.Trim().ToUpperInvariant(),
                lastName?.Trim().ToUpperInvariant(), 
                department?.Trim().ToUpperInvariant(),
                salary);

        }

        // ToString Method
        public override string ToString()
        {
            return $"EmployeeId:{employeeId}, First Name:{firstName}, Last Name:{lastName}, Department:{department}, Salary:{salary:C}";
        }
    }
}
