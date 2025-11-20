using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace AuthDemo.Controllers
{
    [Authorize(Roles = "Consultant")]
    public class ConsultantDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultantDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ConsultantDashboard/Index/1
        // consultantId can come from login in real scenario
        public async Task<IActionResult> ConsultantDashboard(int consultantId)
        {
            // Only show requests assigned to this consultant

            var requests = _context.ServiceRequests
                .Include(r => r.Consultant)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            return View(requests);
        }

        public IActionResult Consultantlist()
        {
            var requests = _context.ServiceRequests.OrderByDescending(r => r.CreatedAt).ToList();
            return View(requests);
        }

        public IActionResult Rating()
        {
            var ratings = _context.Rating.OrderByDescending(r => r.CreatedAt).ToList();
            return View(ratings);
        }
    }

}
