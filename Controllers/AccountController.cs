using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;
using UCMS.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace UCMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor injection for Database Context
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Displays the Register page
        [HttpGet]
        public IActionResult Register()
        {
            // Populate Role dropdown from database, excluding restricted roles
            ViewBag.Roles = new SelectList(_context.Roles.Where(r => r.RoleName != "Admin" && r.RoleName != "Super Admin"), "RoleId", "RoleName");
            return View();
        }

        // POST: Processes the registration form
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Security Check: Prevent registering as Admin manually
                var restrictedRoles = await _context.Roles.Where(r => r.RoleName == "Admin" || r.RoleName == "Super Admin").Select(r => r.RoleId).ToListAsync();
                if (restrictedRoles.Contains(model.RoleId))
                {
                    ModelState.AddModelError("RoleId", "You cannot register as an Admin.");
                    ViewData["Roles"] = new SelectList(_context.Roles.Where(r => !restrictedRoles.Contains(r.RoleId)), "RoleId", "RoleName");
                    return View(model);
                }

                // Check if email already exists
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    ViewData["Roles"] = new SelectList(_context.Roles.Where(r => !restrictedRoles.Contains(r.RoleId)), "RoleId", "RoleName");
                    return View(model);
                }

                var user = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PasswordHash = HashPassword(model.Password),
                    RoleId = model.RoleId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }

            ViewBag.Roles = new SelectList(_context.Roles.Where(r => r.RoleName != "Admin" && r.RoleName != "Super Admin"), "RoleId", "RoleName");
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var hashedPassword = HashPassword(model.Password);
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == model.Email && u.PasswordHash == hashedPassword);

                if (user != null)
                {
                    if (!user.IsActive)
                    {
                        ModelState.AddModelError("", "Your account is inactive.");
                        return View(model);
                    }

                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("UserEmail", user.Email);
                    HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
                    HttpContext.Session.SetString("UserRole", user.Role.RoleName);

                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Invalid email or password");
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: Account/CreateUser (Admin and Super Admin)
        [HttpGet]
        public IActionResult CreateUser()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Super Admin")
                return RedirectToAction("Login");

            // Hierarchical Role Filtering: 
            // - Super Admin can create: Admin, Lecturer, Student
            // - Admin can create: Lecturer, Student
            var availableRoles = _context.Roles.Where(r => r.RoleName != "Super Admin");
            if (role == "Admin")
            {
                availableRoles = availableRoles.Where(r => r.RoleName != "Admin");
            }

            ViewBag.Roles = new SelectList(availableRoles, "RoleId", "RoleName");
            return View();
        }

        // POST: Account/CreateUser
        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterViewModel model)
        {
            var currentRole = HttpContext.Session.GetString("UserRole");
            if (currentRole != "Admin" && currentRole != "Super Admin")
                return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                // Hierarchical Validation
                var targetRole = await _context.Roles.FindAsync(model.RoleId);
                if (targetRole == null || targetRole.RoleName == "Super Admin" || (currentRole == "Admin" && targetRole.RoleName == "Admin"))
                {
                    ModelState.AddModelError("RoleId", "You do not have permission to create this type of account.");
                }
                else if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");
                }
                else
                {
                    var user = new User
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PasswordHash = HashPassword(model.Password),
                        RoleId = model.RoleId,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Users));
                }
            }

            var availableRoles = _context.Roles.Where(r => r.RoleName != "Super Admin");
            if (currentRole == "Admin") availableRoles = availableRoles.Where(r => r.RoleName != "Admin");
            ViewBag.Roles = new SelectList(availableRoles, "RoleId", "RoleName");
            return View(model);
        }

        // GET: Account/Users (Admin and Super Admin)
        public async Task<IActionResult> Users()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Super Admin")
                return RedirectToAction("Login");

            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            return View(users);
        }

        // POST: Account/ToggleStatus/5
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var currentRole = HttpContext.Session.GetString("UserRole");
            if (currentRole != "Admin" && currentRole != "Super Admin")
                return RedirectToAction("Login");

            var targetUser = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
            if (targetUser != null)
            {
                // Hierarchical Protection
                if (targetUser.Role.RoleName == "Super Admin")
                {
                    TempData["Error"] = "Super Admin accounts are system-protected.";
                }
                else if (currentRole == "Admin" && targetUser.Role.RoleName == "Admin")
                {
                    TempData["Error"] = "Admins cannot manage other Admin accounts.";
                }
                else
                {
                    targetUser.IsActive = !targetUser.IsActive;
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"User {(targetUser.IsActive ? "activated" : "deactivated")} successfully.";
                }
            }
            return RedirectToAction(nameof(Users));
        }

        // GET: Account/Settings
        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            return View(user);
        }

        // POST: Account/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "New passwords do not match.";
                return RedirectToAction(nameof(Settings));
            }

            var user = await _context.Users.FindAsync(userId);
            if (user != null && user.PasswordHash == HashPassword(currentPassword))
            {
                user.PasswordHash = HashPassword(newPassword);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Password updated successfully.";
            }
            else
            {
                TempData["Error"] = "Invalid current password.";
            }
            return RedirectToAction(nameof(Settings));
        }

        // POST: Account/DeleteSelf
        [HttpPost]
        public async Task<IActionResult> DeleteSelf()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null || user.Role.RoleName == "Super Admin")
            {
                TempData["Error"] = "This account cannot be deleted.";
                return RedirectToAction(nameof(Settings));
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}
