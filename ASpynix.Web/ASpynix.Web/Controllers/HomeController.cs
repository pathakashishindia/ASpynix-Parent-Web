using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASpynix.Web.Data;
using ASpynix.Web.Models.Entities;
using System.Diagnostics;

namespace ASpynix.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // List of Ventures (Existing Logic)
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitFeedback(string fullName, string message)
        {
            if (!string.IsNullOrEmpty(fullName) && !string.IsNullOrEmpty(message))
            {
                var feedback = new Feedback
                {
                    FullName = fullName,
                    Message = message,
                    CreatedAt = DateTime.Now
                };

                _context.Feedbacks.Add(feedback);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Bhai, feedback save ho gaya!" });
            }
            return Json(new { success = false, message = "Data missing hai." });
        }

        public IActionResult WorkInProgress()
        {
            return View();
        }
    }
}