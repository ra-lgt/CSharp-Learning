using Test.Models;
using Test.Repositories;

namespace Test.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Employee>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Employee> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task AddAsync(Employee employee) => _repo.AddAsync(employee);
}
