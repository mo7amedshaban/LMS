using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_api.Data;
using my_api.Models;

namespace my_api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
         private readonly AppDbContext db;
        public DepartmentController(AppDbContext _db)
        {
            db = _db;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await db.Departments.ToListAsync());
        }
        [HttpPost]

        public async Task<IActionResult> Add(Department department)
        {

            await db.Departments.AddAsync(department);
            await db.SaveChangesAsync();
            return Ok(department);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await db.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            db.Departments.Remove(department);
            await db.SaveChangesAsync();
            return NoContent();

        }
        [HttpPut]
        public async Task<IActionResult> Update(Department obj)
        {
            var department = await db.Departments.SingleOrDefaultAsync(s => s.DepartmentId == obj.DepartmentId);
            if (department == null)
            {
                return NotFound();
            }
            // student.StudentId = obj.StudentId;
            department.Name = obj.Name; //Departments
            department.Manager = obj.Manager;
            department.Location = obj.Location;
            await db.SaveChangesAsync();
            return Ok(department);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var department = await db.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }

        [HttpGet("search/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var department = await db.Departments
                .Where(s => s.Name.Contains(name))
                .ToListAsync();

            return Ok(department);
        }
    }
}