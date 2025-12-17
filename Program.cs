using EF_Core_intro.Context;
using EF_Core_intro.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using AppDbContext context = new AppDbContext();

        while (true)
        {

            Console.WriteLine("1. Department yarat");
            Console.WriteLine("2. Department sil");
            Console.WriteLine("3. Departmentleri goster");
            Console.WriteLine("4. Employee yarat");
            Console.WriteLine("5. Employee sil");
            Console.WriteLine("6. Employeeleri goster");

            Console.Write("Secim edin: ");
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                DepartmentCreate:
                    Console.Write("Department adini daxil edin: ");
                    string? deptName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(deptName))
                    {
                        Console.WriteLine("Duzgun deyer daxil edin!");
                        goto DepartmentCreate;
                    }

                    int capacity;
                CapacityInput:
                    Console.Write("Capacity daxil edin: ");
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out capacity) || capacity <= 0)
                    {
                        Console.WriteLine("Duzgun deyer daxil edin!");
                        goto CapacityInput;
                    }

                    var dept = new Department { Name = deptName, Capacity = capacity };
                    context.Department.Add(dept);
                    context.SaveChanges();
                    Console.WriteLine("Department ugurla yaradildi.");
                    break;

                case "2": 
                    var depts = context.Department.ToList();
                    if (!depts.Any())
                    {
                        Console.WriteLine("Department yoxdur.");
                        break;
                    }
                    Console.WriteLine("Silmek istediyiniz department ID daxil edin:");
                    depts.ForEach(d => Console.WriteLine($"{d.Id}. {d.Name}"));

                    input = Console.ReadLine();
                    if (!int.TryParse(input, out int delDeptId))
                    {
                        Console.WriteLine("Duzgun ID daxil edin!");
                        break;
                    }
                    var deptToDelete = context.Department.FirstOrDefault(d => d.Id == delDeptId);
                    if (deptToDelete == null)
                    {
                        Console.WriteLine("Bele department tapilmadi.");
                        break;
                    }
                    context.Department.Remove(deptToDelete);
                    context.SaveChanges();
                    Console.WriteLine("Department ugurla silindi.");
                    break;

                case "3": 
                    var allDepts = context.Department.ToList();
                    if (!allDepts.Any())
                        Console.WriteLine("Department yoxdur.");
                    else
                        allDepts.ForEach(d => Console.WriteLine(d));
                    break;

                case "4":
                EmployeeCreate:
                    Console.Write("Employee name daxil edin (min 5 simvol): ");
                    string? empName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(empName) || empName.Length < 5)
                    {
                        Console.WriteLine("Duzgun deyer daxil edin!");
                        goto EmployeeCreate;
                    }

                SalaryInput:
                    Console.Write("Salary daxil edin: ");
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out int salary) || salary <= 0)
                    {
                        Console.WriteLine("Duzgun deyer daxil edin!");
                        goto SalaryInput;
                    }

                    var departments = context.Department.ToList();
                    if (!departments.Any())
                    {
                        Console.WriteLine("Department tapilmadi.");
                        break;
                    }

                    Console.WriteLine("Secmek istediyiniz Department ID daxil edin:");
                    departments.ForEach(d => Console.WriteLine($"{d.Id}. {d.Name}"));

                DepartmentInput:
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out int deptId) || context.Department.FirstOrDefault(d => d.Id == deptId) == null)
                    {
                        Console.WriteLine("Duzgun department ID daxil edin!");
                        goto DepartmentInput;
                    }

                    var selectedDept = context.Department.First(d => d.Id == deptId);

                    var employee = new Employee
                    {
                        Name = empName,
                        Salary = salary,
                        DepartmentId = selectedDept.Id,
                        Department = selectedDept
                    };

                    context.Employees.Add(employee);
                    context.SaveChanges();
                    Console.WriteLine("Employee ugurla yaradildi:");
                    Console.WriteLine(employee);
                    break;

                case "5":
                    var employees = context.Employees.Include(e => e.Department).ToList();
                    if (!employees.Any())
                    {
                        Console.WriteLine("Employee yoxdur.");
                        break;
                    }

                    Console.WriteLine("Silmek istediyiniz Employee ID daxil edin:");
                    employees.ForEach(e => Console.WriteLine($"{e.Id}. {e.Name} ({e.Department.Name})"));

                    input = Console.ReadLine();
                    if (!int.TryParse(input, out int empId) || context.Employees.FirstOrDefault(e => e.Id == empId) == null)
                    {
                        Console.WriteLine("Duzgun ID daxil edin!");
                        break;
                    }

                    var empToDelete = context.Employees.First(e => e.Id == empId);
                    context.Employees.Remove(empToDelete);
                    context.SaveChanges();
                    Console.WriteLine("Employee ugurla silindi.");
                    break;

                case "6":
                    var allEmployees = context.Employees.Include(e => e.Department).ToList();
                    if (!allEmployees.Any())
                        Console.WriteLine("Employee yoxdur.");
                    else
                        allEmployees.ForEach(e => Console.WriteLine(e));
                    break;

                default:
                    Console.WriteLine("Duzgun secim edin!");
                    break;
            }

            Console.WriteLine(); 
        }
    }
}
