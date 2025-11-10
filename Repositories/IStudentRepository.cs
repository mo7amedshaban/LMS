using System.Collections.Generic;
using System.Threading.Tasks;
using my_api.Models;

namespace my_api.Repositories;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<IEnumerable<Student>> GetByNameAsync(string name);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(Student student);
}

