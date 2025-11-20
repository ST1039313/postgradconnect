using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace PostgradConnect.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ServiceRequestsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: ServiceRequests/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest model, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                if (file != null && file.Length > 0)
                {
                    // Save uploaded file
                    var uploads = Path.Combine(_environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);
                    var filePath = Path.Combine(uploads, file.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    model.FileName = file.FileName;
                }

                model.CreatedAt = DateTime.Now;
                model.Status = "Submitted";
                _context.ServiceRequests.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Confirmation));
            }

            return View(model);
        }

        // Confirmation Page
        public IActionResult Confirmation()
        {
            return View();
        }

        // ADMIN: View all requests
        public IActionResult AdminList()
        {
            var requests = _context.ServiceRequests.OrderByDescending(r => r.CreatedAt).ToList();
            return View(requests);
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            return View(request);
        }

        // ADMIN: Edit request status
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
                return RedirectToAction("AdminList");
            }
            return View(model);
        }

        // =============================
        // 2️⃣ DELETE
        // =============================

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var request = await _context.ServiceRequests
                .FirstOrDefaultAsync(m => m.Id == id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // POST: ServiceRequests/DeleteConfirmed/5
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
            return RedirectToAction(nameof(AdminList));
        }
    }
}