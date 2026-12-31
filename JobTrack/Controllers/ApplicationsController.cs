using JobTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display the Add Application form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save the application
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JobApplication application)
        {
            if (ModelState.IsValid)
            {
                _context.JobApplications.Add(application);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");

            }

            return View(application);
        }
    }
}