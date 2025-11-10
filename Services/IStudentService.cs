using System.Collections.Generic;
using System.Threading.Tasks;
using my_api.Models;

namespace my_api.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<IEnumerable<Student>> GetByNameAsync(string name);
    Task<Student> CreateAsync(Student student);
    Task<Student?> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int id);
}

