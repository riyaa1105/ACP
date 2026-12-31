using Microsoft.AspNetCore.Mvc;
using CourseService.Models;
namespace CourseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        // Static course data
        private static List<Course> courses = new List<Course>()
 {
 new Course
 {
 CourseId = 1,
 CourseName = "BSc Computer Science",
 Duration = "4 Years",
 Fees = 45000
 },
 new Course
 {
 CourseId = 2,
 CourseName = "BSc Information Technology",
 Duration = "4 Years",
 Fees = 42000
 },
 new Course
 {
 CourseId = 3,
 CourseName = "MSc Artificial Intelligence",
 Duration = "2 Years",
 Fees = 60000
 }
 };
        // GET: api/Courses
        [HttpGet]
        public IActionResult GetCourses()
        {
            return Ok(courses);
        }
        // GET: api/Courses/1
        [HttpGet("{id}")]
        public IActionResult GetCourse(int id)
        {
            var course = courses.FirstOrDefault(
            c => c.CourseId == id
            );
            if (course == null)
                return NotFound("Course not found");
            return Ok(course);
        }
        // POST: api/Courses
        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            if (courses.Any(c => c.CourseId == course.CourseId))
                return Conflict("Course ID already exists");
            courses.Add(course);
            return Ok(course);
        }
    }
}
