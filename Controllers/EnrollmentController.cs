using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Student Enrolls in Course
        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Student")
                return RedirectToAction("Login", "Account");

            var course = await _context.Courses.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.CourseId == courseId);
            if (course == null) return NotFound();

            if (course.Enrollments.Count >= course.MaxStudents)
            {
                TempData["Error"] = "Course is already full!";
                return RedirectToAction("Index", "Home");
            }

            if (await _context.Enrollments.AnyAsync(e => e.CourseId == courseId && e.StudentId == userId))
            {
                TempData["Error"] = "You are already enrolled in this course!";
                return RedirectToAction("Index", "Home");
            }

            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = userId.Value,
                EnrollmentDate = DateTime.Now,
                Status = "Enrolled"
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Successfully enrolled in the course!";
            return RedirectToAction("Index", "Home");
        }

        // GET: Admin/EnrollmentStats
        public async Task<IActionResult> Stats()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Account");

            var stats = await _context.Courses
                .Select(c => new {
                    c.CourseName,
                    c.CourseCode,
                    EnrollmentCount = c.Enrollments.Count,
                    c.MaxStudents
                }).ToListAsync();

            return View(stats);
        }
    }
}
