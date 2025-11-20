using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace AuthDemo.Controllers
{
    // By default only authenticated users in Admin/Consultant/Student roles can access,
    // but Index is explicitly AllowAnonymous below.
    [Authorize(Roles = "Admin,Consultant,Student")]
    public class ResourcesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ResourcesController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _env = env ?? throw new ArgumentNullException(nameof(env));
        }

        // GET: /Resources
        // Public listing/search page
        [AllowAnonymous]
        public async Task<IActionResult> Resources(string? search)
        {
            // Start as IQueryable so EF Core can translate to SQL
            IQueryable<Resource> query = _db.Resources.OrderByDescending(r => r.Id);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(r =>
                    EF.Functions.Like(r.Title, pattern) ||
                    EF.Functions.Like(r.Description, pattern) ||
                    EF.Functions.Like(r.FullName, pattern) ||
                    EF.Functions.Like(r.Role, pattern)
                );
            }

            var resources = await query.ToListAsync();
            ViewData["CurrentSearch"] = search; // preserve in view
            return View(resources);
        }
    }
}

        // Optional: download route that serves files

