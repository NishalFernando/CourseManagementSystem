using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class ReportingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reporting (Admin Dashboard)
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Account");

            // 1. Course Popularity (Enrollments vs Max Capacity)
            var coursePopularity = await _context.Courses
                .Include(c => c.Enrollments)
                .Select(c => new {
                    CourseName = c.CourseName,
                    EnrollmentCount = c.Enrollments.Count,
                    MaxCapacity = c.MaxStudents,
                    FillPercentage = c.MaxStudents > 0 ? (double)c.Enrollments.Count / c.MaxStudents * 100 : 0
                })
                .OrderByDescending(c => c.FillPercentage)
                .ToListAsync();

            // 2. Student Performance (Average GPA per course)
            var coursePerformance = await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Grade)
                .Select(a => new {
                    CourseName = a.Course.CourseName,
                    AverageMark = a.Submissions.Where(s => s.Grade != null).Average(s => (double?)s.Grade.Marks) ?? 0,
                    MaxPossible = a.MaxMarks
                })
                .GroupBy(a => a.CourseName)
                .Select(g => new {
                    CourseName = g.Key,
                    AveragePercentage = g.Average(a => a.MaxPossible > 0 ? a.AverageMark / a.MaxPossible * 100 : 0)
                })
                .OrderByDescending(g => g.AveragePercentage)
                .ToListAsync();

            // 3. Overall Statistics
            ViewBag.TotalStudents = await _context.Users.CountAsync(u => u.Role.RoleName == "Student");
            ViewBag.TotalLecturers = await _context.Users.CountAsync(u => u.Role.RoleName == "Lecturer");
            ViewBag.AvgEnrollmentRate = coursePopularity.Any() ? coursePopularity.Average(c => c.FillPercentage) : 0;
            ViewBag.SubmissionRate = await CalculateGlobalSubmissionRate();

            ViewBag.CoursePopularity = coursePopularity;
            ViewBag.CoursePerformance = coursePerformance;

            return View();
        }

        // GET: Reporting/LecturerReport
        public async Task<IActionResult> LecturerReport()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Lecturer" || userId == null)
                return RedirectToAction("Login", "Account");

            // Fetch assignment statistics directly from the database to avoid NullRef and improve performance
            var assignmentStats = await _context.Assignments
                .Where(a => a.Course.LecturerId == userId)
                .Select(a => new {
                    Title = a.Title,
                    Course = a.Course.CourseName,
                    TotalSubmissions = a.Submissions.Count,
                    TotalEnrollments = a.Course.Enrollments.Count,
                    GradedSubmissions = a.Submissions.Count(s => s.Grade != null),
                    AverageGrade = a.Submissions.Where(s => s.Grade != null).Average(s => (double?)s.Grade.Marks) ?? 0,
                    MaxMarks = a.MaxMarks
                })
                .ToListAsync();

            // 2. Summary stats for the lecturer
            ViewBag.TotalMyStudents = await _context.Enrollments.CountAsync(e => e.Course.LecturerId == userId);
            
            int totalSub = assignmentStats.Sum(s => s.TotalSubmissions);
            int gradedSub = assignmentStats.Sum(s => s.GradedSubmissions);
            
            ViewBag.PendingGrading = totalSub - gradedSub;
            ViewBag.GradingCompletion = totalSub > 0 ? (double)gradedSub / totalSub * 100 : 0;

            return View(assignmentStats);
        }

        private async Task<double> CalculateGlobalSubmissionRate()
        {
            var totalAssignments = await _context.Assignments.CountAsync();
            if (totalAssignments == 0) return 0;

            var totalEnrollments = await _context.Enrollments.CountAsync();
            var totalSubmissions = await _context.Submissions.CountAsync();

            // Expected submissions = sum of (students in course * assignments in course)
            // For simplicity, we'll use a rough ratio here
            return totalEnrollments > 0 ? (double)totalSubmissions / (totalEnrollments * totalAssignments) * 100 : 0;
        }
    }
}
