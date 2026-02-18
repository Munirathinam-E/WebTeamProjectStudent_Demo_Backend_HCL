using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTeamProjectStudent.Data;
using WebTeamProjectStudent.Models;
namespace WebTeamProjectStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        StudentDBContext context;
        public StudentsController(StudentDBContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var students = context.Students.ToList();
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public IActionResult Post(Student student)
        {
            context.Students.Add(student);
            context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }
            context.Students.Update(student);
            context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            context.Students.Remove(student);
            context.SaveChanges();
            return NoContent();
        }
        
    }
}
