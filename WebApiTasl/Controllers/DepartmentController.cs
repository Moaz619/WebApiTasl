using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiTasl.Models;
using WebApiTasl.Repository;

namespace WebApiTasl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        public IDepartmentRepo DepartmentRepo { get; set; }
        public DepartmentController(IDepartmentRepo departmentRepo)
        {
            DepartmentRepo = departmentRepo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var Departments = DepartmentRepo.GetAll();
            if (Departments != null) return Ok(new { msg = "Departments", data = Departments });
            else return NotFound();
        }

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var Department = DepartmentRepo.GetDetails(id);
            if (Department != null) return Ok(new { msg = "Departments", data = Department });
            else return NotFound();
        }
        [HttpGet("{name:alpha}")]
        public IActionResult Get(string name)
        {
            var departments = DepartmentRepo.GetAll().Where(s => s.Name.ToLower().Contains(name.ToLower()));
            if (departments != null) return Ok(new { msg = "Departments", data = departments });
            else return NotFound();
        }


        [HttpPost]
        public IActionResult Post(Department Department)
        {
            if (ModelState.IsValid)
            {
                if (Department == null) return BadRequest();
                DepartmentRepo.Insert(Department);
                return CreatedAtAction(nameof(Get), new { id = Department.Id }, new { msg = "Sucess" });
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Department Department)
        {
            if (Department == null || DepartmentRepo.GetDetails(id) == null) return BadRequest();
            DepartmentRepo.Update(Department);
            return Ok("Update Sucessfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var std = DepartmentRepo.GetDetails(id);
            if (std != null)
            {
                DepartmentRepo.Delete(id);
                return Ok("Delete Success");
            }
            return BadRequest();
        }
    }
}
