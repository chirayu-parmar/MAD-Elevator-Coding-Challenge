using EmployeeApp.model;
using EmployeeApp.repository;
using EmployeeApp.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

class Program
{
    static void Main()
    {   
        string filePath = "EmployeeData.csv";
        CsvEmployeeRepository csvEmployeeRepository;
        try
        {
            Console.WriteLine($"CSV File Path: {Path.GetFullPath(filePath)}");
            csvEmployeeRepository = new CsvEmployeeRepository(filePath);
           

        }
        catch(ArgumentException e)
        {
            Console.WriteLine($"Invalid File Path:\n{e.Message}");
            return;
        }
        catch(FileNotFoundException e)
        {
            Console.WriteLine($"File not found error:\n{e.Message}");
            return;
        }
        catch(CsvDataValidationException e)
        {
            Console.WriteLine($"CSV data validation error:\n{e.Message} \nFix the CSV data first...");
            return;
        }
        catch(Exception e)
        {
            Console.WriteLine($"Unexpected error:\n{e.Message}");
            return;
        }

        while(true)
        {
            Console.WriteLine("\nOptions:");
            Console.WriteLine("1) Run analysis");
            Console.WriteLine("2) Add a new employee");
            Console.WriteLine("3) Exit");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine()?.Trim();
            if(choice == "1")
            {
                List<Employee> employees = csvEmployeeRepository.AllEmployee();
                printAnalysis(employees);
            }
            else if(choice == "2")
            {
                while (true)
                {
                    int employeeId = ReadInteger("Employee Id");
                    string firstNane = ReadString("First Name");
                    string lastName = ReadString("Last Name");
                    string department = ReadString("Department");
                    decimal salary = ReadDecimal("Salary:");

                    Employee employee = new Employee(employeeId, firstNane, lastName, department, salary);
                    if (csvEmployeeRepository.Add(employee)) 
                    {
                        Console.WriteLine("\nEmployee Data is added!!");
                        break;
                    } else
                    {
                        Console.WriteLine("\nEntred Employee data already exists or EmployeeId is same as other emplyee. Please double check the data.\n");
                    }
                }
            }
            else if(choice == "3")
            {
                Console.WriteLine("\nBye!!!.");
                return;
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please enter 1, 2, or 3.");
            }
        }
       
    }

    private static void printAnalysis(List<Employee> employees)
    {
        // Department Salary Expenditur Info
        DepartmentService departmentService = new DepartmentService();
        Dictionary<string, decimal> departmentSalaryExpenditur = departmentService.GetDepartmentSalaryExpenditure(employees);
        Console.WriteLine("\nDepartment Salary Expenditur:");
        foreach (KeyValuePair<string, decimal> item in departmentSalaryExpenditur.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{item.Key}: {item.Value:C}");
        }

        // Highest Paid Employee Info
        EmployeeService employeeService = new EmployeeService();
        Employee highestPaidEmployee = employeeService.GetHighestPaidEmployee(employees);
        Console.WriteLine($"\nHighest Paid Employee is: {highestPaidEmployee.ToString()}");

        // Employee Average Salary Info
        decimal averageSalary = employeeService.GetEmployeeAverageSalary(employees);
        Console.WriteLine($"\nAverage Salary of All Employess: {averageSalary:C}");
    }

    static int ReadInteger(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Invalid number. Please enter a valid integer value.");
        }
    }
    static string ReadString(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine($"{label} cannot be empty. Please try again.");
        }
    }

    static decimal ReadDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var input = Console.ReadLine()?.Trim();

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Invalid number. Please enter a valid decimal value (example: 50000 or 50000.50).");
        }
    }
}
