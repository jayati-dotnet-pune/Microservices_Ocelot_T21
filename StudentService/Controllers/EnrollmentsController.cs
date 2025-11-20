using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using System.Text.Json;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly List<Enrollment> enrollments = new();
        private static int nextId = 1;

        public EnrollmentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Enrollment>> GetAllEnrollments()
        {
            return Ok(enrollments);
        }

        // POST /api/enrollments?studentid=...&studentName=...&courseld=...
        [HttpPost]
        public async Task<ActionResult> EnrollStudent(
            [FromQuery] int studentid,
            [FromQuery] string studentName,
            [FromQuery] int courseld)
        {
            // Call CourseService for validation
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5156/api/courses/{courseld}");

            if (!response.IsSuccessStatusCode)
                return NotFound($"Course with ID {courseld} not found.");

            var courseJson = await response.Content.ReadAsStringAsync();
            string courseTitle = "Unknown";
            using (JsonDocument doc = JsonDocument.Parse(courseJson))
            {
                if (doc.RootElement.TryGetProperty("title", out JsonElement title))
                    courseTitle = title.GetString();
            }

            var enrollment = new Enrollment
            {
                Id = nextId++,
                StudentId = studentid,
                StudentName = studentName,
                CourseId = courseld,
                CourseTitle = courseTitle
            };

            enrollments.Add(enrollment);
            return Ok(enrollment);
        }
    }
}
