using Microsoft.AspNetCore.Mvc;
using AuthDemo.Data;
using PostgradConnect.Models;
using System.Linq;
using System.Threading.Tasks;

public class RatingController : Controller
{
    private readonly ApplicationDbContext _context;

    public RatingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Show all ratings
    public IActionResult Index()
    {
        var ratings = _context.Rating.OrderByDescending(r => r.CreatedAt).ToList();
        return View(ratings);
    }

    // Page for student to give rating
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Rating rating)
    {
        // defensive: if rating is null, return BadRequest
        if (rating == null)
        {
            ModelState.AddModelError("", "Invalid submission.");
            return View(rating);
        }

        // You can optionally trim strings or normalize here
        rating.StudentName = rating.StudentName?.Trim();
        rating.ConsultantName = rating.ConsultantName?.Trim();

        if (!ModelState.IsValid)
        {
            // Collect model errors to TempData for quick debugging (remove in production)
            var errors = ModelState.Where(kvp => kvp.Value.Errors.Count > 0)
                                   .Select(kvp => new {
                                       Key = kvp.Key,
                                       Errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                                   }).ToList();

            TempData["ModelErrors"] = System.Text.Json.JsonSerializer.Serialize(errors);
            // Return the view so the user sees validation messages
            return View(rating);
        }

        try
        {
            rating.CreatedAt = DateTime.Now;
            _context.Add(rating);
            await _context.SaveChangesAsync();

            // success — redirect to Index in the same controller
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            // log the exception (use your logger) — for now surface a friendly message
            ModelState.AddModelError("", "An error occurred while saving. " + ex.Message);
            TempData["SaveError"] = ex.Message; // helpful while debugging
            return View(rating);
        }
    }

}

