using AuthDemo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostgradConnect.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PostgradConnect.Controllers
{
   
    public class ConsultantlistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultantlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Consultantlist
        public async Task<IActionResult> Checklist()
        {
            // Get current consultant id from claims
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(claimId, out var consultantId))
            {
                return Forbid();
            }

            // Query assigned requests
            var assigned = await _context.ServiceRequests
                .AsNoTracking()
                .Where(r => r.ConsultantId == consultantId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var vm = new ConsultantChecklistViewModel
            {
                ConsultantId = consultantId,
                AssignedCount = assigned.Count,
                CompletedCount = assigned.Count(r => string.Equals(r.Status, "Completed", System.StringComparison.OrdinalIgnoreCase)),
                AssignedRequests = assigned
            };

            return View(vm);
        }
    }
}
