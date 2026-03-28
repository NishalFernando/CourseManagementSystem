using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class MaterialController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MaterialController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // List materials for a course
        public async Task<IActionResult> Course(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var course = await _context.Courses
                .Include(c => c.Materials)
                .ThenInclude(m => m.Uploader)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null) return NotFound();

            ViewBag.CourseName = course.CourseName;
            ViewBag.CourseId = id;
            return View(course.Materials);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(int courseId, string title, IFormFile file)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || HttpContext.Session.GetString("UserRole") != "Lecturer")
                return RedirectToAction("Login", "Account");

            if (file != null && file.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "materials");
                string filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var material = new CourseMaterial
                {
                    CourseId = courseId,
                    Title = title,
                    FilePath = "/uploads/materials/" + fileName,
                    UploadedBy = userId.Value,
                    UploadedDate = DateTime.Now
                };

                _context.CourseMaterials.Add(material);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Course", new { id = courseId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var material = await _context.CourseMaterials.FindAsync(id);
            if (material == null) return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId != material.UploadedBy) return Unauthorized();

            // Delete file
            string fullPath = Path.Combine(_environment.WebRootPath, material.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            _context.CourseMaterials.Remove(material);
            await _context.SaveChangesAsync();

            return RedirectToAction("Course", new { id = material.CourseId });
        }
    }
}
