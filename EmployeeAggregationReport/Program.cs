using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAggregationReport
{
    class Program
    {
        // Employee class
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Department { get; set; }
            public decimal Salary { get; set; }
            public int Age { get; set; }
        }

        static void Main(string[] args)
        {
            // Sample Employee Collection
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Amit", Department = "HR", Salary = 35000, Age = 25 },
                new Employee { Id = 2, Name = "Neha", Department = "HR", Salary = 70000, Age = 45 },
                new Employee { Id = 3, Name = "Vikas", Department = "IT", Salary = 80000, Age = 28 },
                new Employee { Id = 4, Name = "Riya", Department = "Finance", Salary = 60000, Age = 32 },
                new Employee { Id = 5, Name = "Arjun", Department = "IT", Salary = 110000, Age = 38 },
                new Employee { Id = 6, Name = "Priya", Department = "Finance", Salary = 40000, Age = 22 },
                new Employee { Id = 7, Name = "Karan", Department = "IT", Salary = 55000, Age = 29 },
                new Employee { Id = 8, Name = "Sonia", Department = "HR", Salary = 50000, Age = 27 },
                new Employee { Id = 9, Name = "Deepak", Department = "Finance", Salary = 90000, Age = 41 },
                new Employee { Id = 10, Name = "Manish", Department = "IT", Salary = 65000, Age = 26 }
            };

            // Company-wide Stats
            int totalEmployees = employees.Count();
            decimal totalSalary = employees.Sum(e => e.Salary);
            decimal averageSalary = employees.Average(e => e.Salary);
            int youngestAge = employees.Min(e => e.Age);
            int oldestAge = employees.Max(e => e.Age);

            Console.WriteLine("Company Summary");
            Console.WriteLine($"Total Employees: {totalEmployees}");
            Console.WriteLine($"Total Salary Payout: Rs. {totalSalary:N0}");
            Console.WriteLine($"Average Salary: Rs. {averageSalary:N0}");
            Console.WriteLine($"Youngest Employee Age: {youngestAge}");
            Console.WriteLine($"Oldest Employee Age: {oldestAge}");
            Console.WriteLine();

            // Department-wise Summary
            var departmentStats = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary)
                });

            Console.WriteLine("Department-wise Summary");
            foreach (var dept in departmentStats)
            {
                Console.WriteLine($"{dept.Department}"+
                                  $"-> Count: {dept.Count}, " +
                                  $"Avg Salary: Rs. {dept.AvgSalary:N0}, " +
                                  $"Min: Rs. {dept.MinSalary:N0}, " +
                                  $"Max: Rs. {dept.MaxSalary:N0}");
                Console.WriteLine();
            }
        }
    }
}

