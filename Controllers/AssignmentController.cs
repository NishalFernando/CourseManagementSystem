using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AssignmentController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // List assignments for a course
        public async Task<IActionResult> Course(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var assignments = await _context.Assignments
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Grade) // Added this
                .Where(a => a.CourseId == id)
                .ToListAsync();

            var course = await _context.Courses.FindAsync(id);
            ViewBag.CourseName = course?.CourseName;
            ViewBag.CourseId = id;

            return View(assignments);
        }

        // Lecturer creates assignment
        [HttpPost]
        public async Task<IActionResult> Create(Assignment assignment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            assignment.CreatedBy = userId.Value;
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Course", new { id = assignment.CourseId });
        }

        // Student submits assignment
        [HttpPost]
        public async Task<IActionResult> Submit(int assignmentId, IFormFile file)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Student")
                return RedirectToAction("Login", "Account");

            if (file != null && file.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "submissions");
                string filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var submission = new Submission
                {
                    AssignmentId = assignmentId,
                    StudentId = userId.Value,
                    SubmissionDate = DateTime.Now,
                    FilePath = "/uploads/submissions/" + fileName
                };

                _context.Submissions.Add(submission);
                await _context.SaveChangesAsync();
            }

            var assignment = await _context.Assignments.FindAsync(assignmentId);
            return RedirectToAction("Course", new { id = assignment.CourseId });
        }

        // Lecturer views submissions
        public async Task<IActionResult> Submissions(int id)
        {
            var assignment = await _context.Assignments
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Student)
                .Include(a => a.Submissions)
                .ThenInclude(s => s.Grade)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            return View(assignment);
        }

        // Lecturer grades submission
        [HttpPost]
        public async Task<IActionResult> Grade(Grade grade)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            grade.GradedBy = userId.Value;
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            var submission = await _context.Submissions.FindAsync(grade.SubmissionId);
            return RedirectToAction("Submissions", new { id = submission.AssignmentId });
        }

        // Lecturer edits assignment (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            var assignment = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == id && a.CreatedBy == userId);

            if (assignment == null) return NotFound();

            return View(assignment);
        }

        // Lecturer edits assignment (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(Assignment assignment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            var existing = await _context.Assignments.FindAsync(assignment.AssignmentId);
            if (existing == null || existing.CreatedBy != userId) return NotFound();

            existing.Title = assignment.Title;
            existing.Description = assignment.Description;
            existing.Deadline = assignment.Deadline;
            existing.MaxMarks = assignment.MaxMarks;

            await _context.SaveChangesAsync();
            return RedirectToAction("Course", new { id = existing.CourseId });
        }

        // Lecturer deletes assignment (POST)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null || assignment.CreatedBy != userId) return NotFound();

            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Course", new { id = assignment.CourseId });
        }
    }
}
