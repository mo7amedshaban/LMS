using System.Collections.Generic;
using System.Threading.Tasks;
using my_api.Models;
using my_api.Repositories;
using my_api.Data;

namespace my_api.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly AppDbContext _db;

    public StudentService(IStudentRepository repo, AppDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Student>> GetByNameAsync(string name)
    {
        return await _repo.GetByNameAsync(name);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        await _repo.AddAsync(student);
        await _db.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateAsync(Student student)
    {
        var existing = await _repo.GetByIdAsync(student.StudentId);
        if (existing == null) return null;

        existing.Name = student.Name;
        existing.Age = student.Age;
        existing.Address = student.Address;
        existing.Image = student.Image;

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
