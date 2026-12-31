using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
namespace StudentService.Controllers
{
 [Route("api/[controller]")]
  [ApiController]
 public class StudentsController : ControllerBase
 {
 // Static student data
private static List<Student> students =
new List<Student>()
{
    new Student
 {
                StudentId = 1,
                StudentName = "Amit Patel",
                Email = "amit@gmail.com",
                CourseId = 1
            },
            new Student
            {
                StudentId = 2,
                StudentName = "Neha Shah",
                Email = "neha@gmail.com",
                CourseId = 2
            },
            new Student
            {
                StudentId = 3,
                StudentName = "Rahul Desai",
                Email = "rahul@gmail.com",
                CourseId = 3
            }
        };
        private readonly IHttpClientFactory _httpClientFactory;
        public StudentsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        // GET: api/Students
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        // GET: api/Students/1
        [HttpGet("{id:int}")]
        public IActionResult GetStudent(int id)
        {
            var student = students.FirstOrDefault(
                s => s.StudentId == id
            );
            if (student == null)
                return NotFound("Student not found");
            return Ok(student);
        }
        // GET: api/Students/WithCourse/1
        [HttpGet("WithCourse/{id:int}")]
        public async Task<IActionResult> GetStudentWithCourse(int id)
        {
            var student = students.FirstOrDefault(
                s => s.StudentId == id
            );
            if (student == null)
                return NotFound("Student not found");
            try
            {   //Creates an HTTP client configured to communicate with CourseService.
                var client = _httpClientFactory
                    .CreateClient("CourseService");
               
                //Calling CourseService
                var response = await client.GetAsync(
                    $"api/Courses/{student.CourseId}"
                );
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(
                        502,
                        "CourseService could not provide course details"
                    );
                }
                //Receiving course information
                var course = await response.Content
                    .ReadFromJsonAsync<CourseDto>();
                if (course == null)
                    return StatusCode(502, "Invalid course response");
                //Combining student and course details

                return Ok(new
                {
                    student.StudentId,
                    student.StudentName,
                    student.Email,
                    Course = course
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(
                    502,
                    "CourseService is unavailable"
                );
            }
            catch (TaskCanceledException)
            {
                return StatusCode(
                    504,
                    "CourseService request timed out"
                );
            }
        }
        // POST: api/Students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (students.Any(s => s.StudentId == student.StudentId))
            {
                return Conflict("Student ID already exists");
            }
            students.Add(student);
            return Ok(student);
        }
    }
}