using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using my_api.Data;
using my_api.Models;
using my_api.Services;

namespace my_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student student)
    {
        var created = await _service.CreateAsync(student);
        return Ok(created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpPut]
    public async Task<IActionResult> Update(Student obj)
    {
        var updated = await _service.UpdateAsync(obj);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student == null) return NotFound();
        return Ok(student);
    }

    [HttpGet("search/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        var students = await _service.GetByNameAsync(name);
        return Ok(students);
    }
}