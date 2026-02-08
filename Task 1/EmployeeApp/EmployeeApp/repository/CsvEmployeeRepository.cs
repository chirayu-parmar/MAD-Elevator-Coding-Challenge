using EmployeeApp.model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeApp.repository
{
    public class CsvEmployeeRepository : IEmployeeRepository
    {
        private string csvPath;
        private static readonly string[] expectedHeaders = { "EmployeeId", "FirstName", "LastName", "Department", "Salary" };
        private List<Employee> employees;
        private HashSet<Employee> employeesSet;
        private HashSet<int> employeeIdSet;


        public CsvEmployeeRepository(string csvPath) { 
            this.csvPath = csvPath;
            this.employees = new List<Employee>();
            this.employeesSet = new HashSet<Employee>();
            this.employeeIdSet = new HashSet<int>();
            ValidateCsvData();
            
        }

        // Read all employee data and validate it before data processing
        public List<Employee> AllEmployee()
        {
            return this.employees;
        }

        // Add new Employee record to CSV
        public bool Add(Employee employee)
        {
            // Skip appending the same data
            if (this.employeesSet.Contains(employee))
            {
                return false;
            }

            if (this.employeeIdSet.Contains(employee.EmployeeId)) 
            {
                return false;
            }

            this.employees.Add(employee);
            this.employeesSet.Add(employee);
            this.employeeIdSet.Add(employee.EmployeeId);


            var newLine = string.Join(",",
               employee.EmployeeId,
               employee.FirstName,
               employee.LastName,
               employee.Department,
               employee.Salary
            );

            // add data to csv file.
            try
            {
                using var writer = new StreamWriter(csvPath, append: true);
                writer.WriteLine(newLine);
            }
            catch (Exception ex)
            {
                throw new IOException($"Unable to append employee to CSV. Details: {ex.Message}", ex);
            }
            return true;
        }

        // Validate CSV Data function to avoide errors in data.
        private void ValidateCsvData()
        {
            ValidateFileAccessible(this.csvPath);

            string[] lines;
            try
            {
                lines = File.ReadAllLines(this.csvPath);
            }
            catch (Exception ex)
            {
                throw new IOException($"Unable to read file. Details: {ex.Message}", ex);
            }

            // Check if file is not empty.
            if (lines == null || lines.Length == 0)
                throw new CsvDataValidationException("CSV file is empty.");

            // Assuming that header is on Line 0 and Validating header
            ValidateHeader(lines[0]);

            List<string> errors = new List<string>();

            // Assuming data starts from line and validating employee data.
            for (int i = 1; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] employeeInfo = line.Split(',').Select(d => d.Trim()).ToArray();
                if (employeeInfo.Length != expectedHeaders.Length)
                {
                    errors.Add(
                        $"Invalid data format at line {lineNumber}. " +
                        $"Expected data formate: {string.Join(", ", expectedHeaders)}. " +
                        $"Current data {string.Join(", ", employeeInfo)}. ");
                }
                else
                {
                    string employeeId = employeeInfo[0];
                    string firstName = employeeInfo[1];
                    string lastName = employeeInfo[2];
                    string department = employeeInfo[3];
                    string salary = employeeInfo[4];

                    // Validate employee data
                    string error = ValidateEmployeeData(employeeId, firstName, lastName, department, salary);
                    if (error.Length == 0)
                    {
                        int parsedEmployeeId = int.Parse(employeeId);
                        decimal parsedSalary = decimal.Parse(salary);
                        Employee e = new Employee(parsedEmployeeId, firstName, lastName, department, parsedSalary);
                        // if csv conatins duplicate then don't add the same object in the List.
                        if (!this.employeesSet.Contains(e))
                        {
                            if (!this.employeeIdSet.Contains(parsedEmployeeId))
                            {
                                this.employees.Add(e);
                                this.employeesSet.Add(e);
                                this.employeeIdSet.Add(int.Parse(employeeId));
                            }
                            else 
                            {
                                errors.Add($"Check emplyeeID of {e.FirstName} {e.LastName}, working at {e.Department}. " +
                                    $"Employee ID {e.EmployeeId} is already assigned to other employee.");
                            }
                        }
                        else
                        {
                            errors.Add($"Duplicate employee data record found at line: {lineNumber}. ");
                        }
                    }
                    else
                    {
                        errors.Add($"At line {lineNumber}: \n{error}");
                    }
                }
            }

            if (errors.Count > 0)
            {
                throw new CsvDataValidationException(
                    $"Total errors encountered during validation: {errors.Count}\n-" +
                    string.Join("\n-", errors)
                );
            }
        }

        //Validation and Error Handling Method.
        private void ValidateFileAccessible(string csvPath)
        {
            // Check if file Path is correct and exists.
            if (string.IsNullOrWhiteSpace(csvPath)) 
            {
                throw new ArgumentException("CSV file path is empty or missing.");
            }

            if (!File.Exists(csvPath))
            {
                throw new FileNotFoundException("ERROR: CSV file not found.", csvPath);
            }
        }

        // Header Validation method.
        private void ValidateHeader(string headerLine)
        {
            if (string.IsNullOrWhiteSpace(headerLine)) 
            {
                throw new CsvDataValidationException("CSV header is missing.");
            }

            string[] actualHeaders = headerLine.Split(',').Select(h => h.Trim()).ToArray();
            
            if (!actualHeaders.SequenceEqual(expectedHeaders, StringComparer.OrdinalIgnoreCase))
            {
                throw new CsvDataValidationException(
                    $"Error: Header order or names are incorrect.\n" +
                    $"Actual: {string.Join(", ", actualHeaders)}\n" +
                    $"Expected: {string.Join(", ", expectedHeaders)}");
            }
        }

        // Employee Validation Method
        private string ValidateEmployeeData(string employeeId, string firstName, string lastName, string department, string salary)
        {
            StringBuilder errors = new StringBuilder();
            // EmployeeId check
            if (!int.TryParse(employeeId, out int parsedEmployeeId))
            {
                errors.AppendLine($" > Invalid EmployeeId.");
            }

            if (parsedEmployeeId <= 100)
            {
                errors.AppendLine($" > EmployeeId cannot lower than 100.");
            }

            // First Name Check
            if (string.IsNullOrWhiteSpace(firstName))
            {
                errors.AppendLine($" > FirstName cannot be null or empty.");
            }

            // Last Name Check
            if (string.IsNullOrWhiteSpace(lastName))
            {
                errors.AppendLine($" > LastName cannot be null or empty.");
            }

            // Department check
            if (string.IsNullOrWhiteSpace(department))
            {
                errors.AppendLine($" > Department cannot be null or empty.");
            }

            // Salary check
            if (!decimal.TryParse(salary, out decimal parsedSalary))
            {
                errors.AppendLine($" > Invalid Salary.");
            }
            if (parsedSalary < 0)
            {
                errors.AppendLine($" > Salary cannot be negative.");
            }

            return errors.ToString();
        }
    }
}
