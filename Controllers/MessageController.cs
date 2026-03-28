using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UCMS.Data;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MessageController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            return View(messages);
        }

        public async Task<IActionResult> Sent()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var messages = await _context.Messages
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            return View(messages);
        }

        [HttpGet]
        public async Task<IActionResult> Send()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            ViewBag.Users = new SelectList(await _context.Users.Where(u => u.UserId != userId).ToListAsync(), "UserId", "Email");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Send(Message message)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            message.SenderId = userId.Value;
            message.SentAt = DateTime.Now;
            message.IsRead = false;

            if (ModelState.IsValid)
            {
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
                return RedirectToAction("Sent");
            }

            ViewBag.Users = new SelectList(await _context.Users.Where(u => u.UserId != userId).ToListAsync(), "UserId", "Email");
            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> Read(int id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message != null && message.ReceiverId == HttpContext.Session.GetInt32("UserId"))
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }
    }
}
