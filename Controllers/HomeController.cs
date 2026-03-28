using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            if (userId != null)
            {
                if (role == "Admin")
                {
                    ViewBag.UserCount = await _context.Users.CountAsync();
                    ViewBag.CourseCount = await _context.Courses.CountAsync();
                    ViewBag.EnrollmentCount = await _context.Enrollments.CountAsync();
                }
                else if (role == "Lecturer")
                {
                    var courses = await _context.Courses.Where(c => c.LecturerId == userId).ToListAsync();
                    return View("LecturerDashboard", courses);
                }
                else if (role == "Student")
                {
                    var enrolledCourseIds = await _context.Enrollments
                        .Where(e => e.StudentId == userId)
                        .Select(e => e.CourseId)
                        .ToListAsync();
                    
                    var availableCourses = await _context.Courses
                        .Include(c => c.Lecturer)
                        .Include(c => c.Enrollments) // Added this
                        .Where(c => !enrolledCourseIds.Contains(c.CourseId) && c.IsActive)
                        .ToListAsync();
                    
                    ViewBag.EnrolledCourses = await _context.Enrollments
                        .Include(e => e.Course)
                        .ThenInclude(c => c.Lecturer)
                        .Include(e => e.Course)
                        .ThenInclude(c => c.Enrollments) // Added this
                        .Where(e => e.StudentId == userId)
                        .ToListAsync();

                    return View("StudentDashboard", availableCourses);
                }
            }

            return View();
        }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
