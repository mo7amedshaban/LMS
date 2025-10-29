using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_api.Data;
using my_api.Models;

namespace my_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext db;
        public StudentController(AppDbContext _db)
        {
            db = _db;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await db.Students.ToListAsync());
        }
        [HttpPost]

        public async Task<IActionResult> Add(Student student)
        {

            await db.Students.AddAsync(student);
            await db.SaveChangesAsync();
            return Ok(student);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await db.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            db.Students.Remove(student);
            await db.SaveChangesAsync();
            return NoContent();

        }
        [HttpPut]
        public async Task<IActionResult> Update(Student obj)
        {
            var student = await db.Students.SingleOrDefaultAsync(s => s.StudentId == obj.StudentId);
            if (student == null)
            {
                return NotFound();
            }
            // student.StudentId = obj.StudentId;
            student.Name = obj.Name;
            student.Age = obj.Age;
            student.Address = obj.Address;
            student.Image = obj.Image;
            await db.SaveChangesAsync();
            return Ok(student);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await db.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpGet("search/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var students = await db.Students
                .Where(s => s.Name.Contains(name))
                .ToListAsync();

            return Ok(students);
        }
        // [HttpPatch("{id}")]

        // public async Task<IActionResult> Patch([FromRoute]int id, [FromBody] JsonPatchDocument<Student> patchDoc)
        // {
        //     if (patchDoc == null)
        //     {
        //         return BadRequest();
        //     }

        //     var student = await db.Students.FindAsync(id);
        //     if (student == null)
        //     {
        //         return NotFound();
        //     }

        //     patchDoc.ApplyTo(student, ModelState);

        //     if (!ModelState.IsValid)
        //     {
        //         return BadRequest(ModelState);
        //     }

        //     await db.SaveChangesAsync();

        //     return Ok(student);
        // }


    }
}