using CourseService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private static readonly List<Course> courses = new()
        {
            new Course { Id = 1, Title = "Microservices Architecture", Instructor = "Dr. Allen", Credits = 4 },
            new Course { Id = 2, Title = "Cloud Computing", Instructor = "Prof. Smith", Credits = 3 },
            new Course { Id = 3, Title = "Data Structures", Instructor = "Dr. Lee", Credits = 4 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Course>> GetAllCourses()
        {
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public ActionResult<Course> GetCourseById(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();
            return Ok(course);
        }
    }
}
