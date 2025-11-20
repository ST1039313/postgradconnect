using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace PostgradConnect.Controllers
{
    public class UploadResources : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        // Allowed file extensions (whitelist)
        private readonly string[] _permittedExtensions = { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx" };
        private const long _fileSizeLimit = 20 * 1024 * 1024; // 20 MB

        public UploadResources(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: /Resources
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var resources = await _db.Resources.OrderByDescending(r => r.Id).ToListAsync();
            return View(resources);
        }

        // GET: /Resources/Create
        // Only admin can access - adjust policy/role name as per your identity setup
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Resources/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ResourceViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (vm.File == null || vm.File.Length == 0)
            {
                ModelState.AddModelError("File", "Please upload a file.");
                return View(vm);
            }

            if (vm.File.Length > _fileSizeLimit)
            {
                ModelState.AddModelError("File", "File is too large (max 20 MB).");
                return View(vm);
            }

            var ext = Path.GetExtension(vm.File.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || Array.IndexOf(_permittedExtensions, ext) < 0)
            {
                ModelState.AddModelError("File", "File type is not permitted.");
                return View(vm);
            }

            // Save file to wwwroot/uploads/resources
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "resources");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await vm.File.CopyToAsync(stream);
            }

            // Build relative URL for download (so static files middleware can serve it)
            var relativeUrl = $"/uploads/resources/{uniqueFileName}";

            // Save resource record
            var resource = new Resource
            {
                Title = vm.Title!,
                Description = vm.Description!,
                FileUrl = relativeUrl,
                FullName = vm.FullName!,
                Role = vm.Role!
            };

            _db.Resources.Add(resource);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Resource uploaded successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Optional: endpoint to download (or direct link to FileUrl will work)
        [AllowAnonymous]
        public async Task<IActionResult> Download(int id)
        {
            var resource = await _db.Resources.FindAsync(id);
            if (resource == null) return NotFound();

            var fullPath = Path.Combine(_env.WebRootPath, resource.FileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var contentType = GetContentType(fullPath);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return File(fileBytes, contentType, Path.GetFileName(fullPath));
        }

        private static string GetContentType(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream",
            };
        }

        // GET: /UploadResources/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _db.Resources.FindAsync(id);
            if (resource == null) return NotFound();

            // Delete file from server
            var filePath = Path.Combine(_env.WebRootPath, resource.FileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);

            // Remove resource record from database
            _db.Resources.Remove(resource);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Resource deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}
