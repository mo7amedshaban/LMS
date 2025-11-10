using System.Collections.Generic;
using System.Threading.Tasks;
using my_api.Models;
using my_api.Repositories;
using my_api.Data;

namespace my_api.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;
    private readonly AppDbContext _db;

    public DepartmentService(IDepartmentRepository repo, AppDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task<Department> CreateAsync(Department department)
    {
        await _repo.AddAsync(department);
        await _db.SaveChangesAsync();
        return department;
    }

    public async Task<Department?> UpdateAsync(Department department)
    {
        var existing = await _repo.GetByIdAsync(department.DepartmentId);
        if (existing == null) return null;

        existing.Name = department.Name;
        existing.Manager = department.Manager;
        existing.Location = department.Location;

        await _repo.UpdateAsync(existing);
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return false;
        await _repo.DeleteAsync(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
