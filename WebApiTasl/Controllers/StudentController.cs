using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using WebApiTasl.Context;
using WebApiTasl.Models;
using WebApiTasl.Repository;



namespace WebApiTasl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        public IStudentRepo StudentRepo{ get; set; }
        public StudentController(IStudentRepo studentRepo)
        {
            StudentRepo = studentRepo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = StudentRepo.GetAll();
            if (students != null) return Ok(new { msg="Students", data=students});
            else return NotFound();
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var student = StudentRepo.GetDetails(id);
            if (student != null) return Ok(new { msg = "Students", data = student });
            else return NotFound();
        }
        [HttpGet("{name:alpha}")]
        public IActionResult Get(string name)
        {
            var students = StudentRepo.GetAll().Where(s=>s.Name.ToLower().Contains(name.ToLower()));
            if (students != null) return Ok(new { msg = "Students", data = students });
            else return NotFound();
        }

        [HttpPost]
        public IActionResult Post(Student student)
        {
            if (student == null) return BadRequest();
            StudentRepo.Insert(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, new { msg="Sucess" });
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Student student)
        {
            if(student == null || StudentRepo.GetDetails(id) == null) return BadRequest();
            StudentRepo.Update(student);
            return Ok("Update Sucessfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var std = StudentRepo.GetDetails(id);
            if (std != null)
            {
                StudentRepo.Delete(id);
                return Ok("Delete Success");
            }
            return BadRequest();
        }
    }
}
