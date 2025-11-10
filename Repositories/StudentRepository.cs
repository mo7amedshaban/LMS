using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using my_api.Data;
using my_api.Models;

namespace my_api.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public StudentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _db.Students.ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _db.Students.FindAsync(id);
    }

    public async Task<IEnumerable<Student>> GetByNameAsync(string name)
    {
        return await _db.Students
            .Where(s => s.Name.Contains(name))
            .ToListAsync();
    }

    public async Task AddAsync(Student student)
    {
        await _db.Students.AddAsync(student);
    }

    public Task UpdateAsync(Student student)
    {
        _db.Students.Update(student);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Student student)
    {
        _db.Students.Remove(student);
        return Task.CompletedTask;
    }
}

