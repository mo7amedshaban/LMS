using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using my_api.Data;
using my_api.Models;

namespace my_api.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _db;

    public DepartmentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _db.Departments.ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _db.Departments.FindAsync(id);
    }

    public async Task AddAsync(Department department)
    {
        await _db.Departments.AddAsync(department);
    }

    public Task UpdateAsync(Department department)
    {
        _db.Departments.Update(department);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Department department)
    {
        _db.Departments.Remove(department);
        return Task.CompletedTask;
    }
}

