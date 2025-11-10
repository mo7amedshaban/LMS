using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using my_api.Data;
using my_api.Models;
using my_api.Services;

namespace my_api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentController(IDepartmentService service)
    {
        _service = service;
    }

    //[Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Add(Department department)
    {
        var created = await _service.CreateAsync(department);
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
    public async Task<IActionResult> Update(Department obj)
    {
        var updated = await _service.UpdateAsync(obj);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var department = await _service.GetByIdAsync(id);
        if (department == null) return NotFound();
        return Ok(department);
    }

    [HttpGet("search/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        // DepartmentService currently doesn't expose search; use GetAll and filter as lightweight default
        var all = await _service.GetAllAsync();
        var found = all.Where(d => d.Name.Contains(name));
        return Ok(found);
    }
}