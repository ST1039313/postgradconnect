using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthDemo.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentDashboardController : Controller
    {
        // Simulated database/session storage for demo purposes
        private static int currentStepIndex = 0;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public StudentDashboardController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        // GET: /StudentDashboard/Dashboard
        public IActionResult Student()
        {
            var model = GetDashboardViewModel();
            return View(model);
        }

        // POST: /StudentDashboard/NextStep
        [HttpPost]
        public IActionResult NextStep()
        {
            if (currentStepIndex < 3) // max 4 steps (0-based index)
            {
                currentStepIndex++;
            }
            var model = GetDashboardViewModel();
            return View("Dashboard", model);
        }

        // POST: /StudentDashboard/PreviousStep
        [HttpPost]
        public IActionResult PreviousStep()
        {
            if (currentStepIndex > 0)
            {
                currentStepIndex--;
            }
            var model = GetDashboardViewModel();
            return View("Dashboard", model);
        }

        // Helper method to build the ViewModel
        private StudentDashboardViewModel GetDashboardViewModel()
        {
            var steps = new List<Step>
            {
                new Step { Name = "Submitted", IsCurrent = currentStepIndex == 0 },
                new Step { Name = "In Progress", IsCurrent = currentStepIndex == 1 },
                new Step { Name = "Awaiting Feedback", IsCurrent = currentStepIndex == 2 },
                new Step { Name = "Complete", IsCurrent = currentStepIndex == 3 }
            };

            return new StudentDashboardViewModel
            {
                Steps = steps,
                CurrentStatus = steps[currentStepIndex].Name,
                ProgressPercentage = (currentStepIndex + 1) * 25 // 25% per step
            };
        }

        // GET: Feedback
        public async Task<IActionResult> Feedback()
        {
            var feedbackList = await _context.Feedbacks.ToListAsync();
            return View(feedbackList);
        }

    }
}
