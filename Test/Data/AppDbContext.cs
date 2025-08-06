using Microsoft.EntityFrameworkCore;
using Test.Models;

namespace Test.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=EmployeeDb;Trusted_Connection=True;");
    }
}
