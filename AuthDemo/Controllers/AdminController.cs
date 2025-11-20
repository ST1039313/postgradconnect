using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;


namespace AuthDemo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View all requests
        public IActionResult Admin()
        {
            var requests = _context.ServiceRequests
                .Include(r => r.Consultant)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            return View(requests);
        }

        // Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var request = _context.ServiceRequests.Find(id);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ServiceRequest model)
        {
            if (ModelState.IsValid)
            {
                _context.ServiceRequests.Update(model);
                _context.SaveChanges();
                return RedirectToAction("Admin");
            }
            return View(model);
        }

        // Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.ServiceRequests
                .FirstOrDefaultAsync(m => m.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request != null)
            {
                _context.ServiceRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Admin));
        }

        // Assign consultant
        [HttpGet]
        public async Task<IActionResult> Assign(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.ServiceRequests
                .Include(r => r.Consultant)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null) return NotFound();

            ViewBag.Consultants = new SelectList(_context.Consultants.ToList(), "Id", "FullName");
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(int id, int consultantId)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.ConsultantId = consultantId;
            request.Status = "Assigned";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Admin));
        }

        // POST: Upload Resource (placeholder)
        [HttpPost]
        public IActionResult Resource()
        {
            // TODO: Implement resource upload functionality
            TempData["Message"] = "Resource uploaded successfully (placeholder).";
            return RedirectToAction("Index");
        }

        // POST: Send Announcement (placeholder)
        [HttpGet]
        public IActionResult SendAnnouncement()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendAnnouncement(string Title, string Message)
        {
            // Save or process announcement
            TempData["Message"] = $"Announcement '{Title}' sent successfully!";
            return RedirectToAction("SendAnnouncement");
        }

        public IActionResult Rating()
    {
        var ratings = _context.Rating.OrderByDescending(r => r.CreatedAt).ToList();
        return View(ratings);
    }
    }
}

