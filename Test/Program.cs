using Test.Models;
using Test.Data;
using Test.Repositories;
using Test.Services;

var dbContext = new AppDbContext();
var repo = new EmployeeRepository(dbContext);
var service = new EmployeeService(repo);

// Add a new employee
await service.AddAsync(new Employee { Name = "Ajay", Department = "IT" });

// Get all employees
var employees = await service.GetAllAsync();

foreach (var emp in employees)
{
    Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Dept: {emp.Department}");
}
