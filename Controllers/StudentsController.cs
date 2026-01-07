using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{

    // https://localhost:portnumber/api/
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
		//GET: https://localhost:portnumber/api/students
		[HttpGet]
        public IActionResult GetAllStudents()
        {
            string[] studentName = new string[] { "John", "Jane", "Mark", "Empty", "David" };
            return Ok(studentName);
        }
    }
}
