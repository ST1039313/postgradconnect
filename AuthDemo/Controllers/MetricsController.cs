using AuthDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostgradConnect.Models;    // MetricsViewModel, MetricDetail
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PostgradConnect.Controllers
{
    public class MetricsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MetricsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Metrics
        public async Task<IActionResult> Index()
        {
            var vm = new MetricsViewModel();

            // Get all requests
            // NOTE: adjust 'ServiceRequests' to your actual DbSet name if different
            var requests = await _context.Set<AuthDemo.Models.ServiceRequest>()
                                         .AsNoTracking()
                                         .Include(r => EF.Property<object>(r, "Consultant")) // keep safe if Consultant exists
                                         .ToListAsync();

            // Defensive: if your ServiceRequest type is in a different namespace, change above.
            // If your actual DbSet property is ApplicationDbContext.ServiceRequests, you can instead:
            // var requests = await _context.ServiceRequests.Include(r => r.Consultant).ToListAsync();

            vm.TotalRequests = requests.Count;
            vm.Pending = requests.Count(r => string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase));
            vm.InProgress = requests.Count(r => string.Equals(r.Status, "In Progress", StringComparison.OrdinalIgnoreCase)
                                                || string.Equals(r.Status, "Assigned", StringComparison.OrdinalIgnoreCase));
            vm.Completed = requests.Count(r => string.Equals(r.Status, "Completed", StringComparison.OrdinalIgnoreCase));

            // Average turnaround: completed requests only (CompletedAt - CreatedAt)
            var turnaroundDurations = requests
                .Where(r => r.GetType().GetProperty("CompletedAt") != null &&
                            r.GetType().GetProperty("CompletedAt").GetValue(r) is DateTime completed)
                .Select(r =>
                {
                    var created = (DateTime)r.GetType().GetProperty("CreatedAt").GetValue(r);
                    var completedAt = (DateTime)r.GetType().GetProperty("CompletedAt").GetValue(r);
                    return (completedAt - created).TotalDays;
                })
                .ToList();

            vm.AvgTurnaroundDays = turnaroundDurations.Any() ? Math.Round(turnaroundDurations.Average(), 1) : 0.0;

            // Average satisfaction: try to read SatisfactionRating or Rating property
            var satisfactionValues = requests
                .Where(r => r.GetType().GetProperty("SatisfactionRating") != null &&
                            r.GetType().GetProperty("SatisfactionRating").GetValue(r) is double d && d > 0)
                .Select(r => (double)r.GetType().GetProperty("SatisfactionRating").GetValue(r))
                .ToList();

            if (!satisfactionValues.Any())
            {
                // try "Rating" as integer
                satisfactionValues = requests
                    .Where(r => r.GetType().GetProperty("Rating") != null &&
                                r.GetType().GetProperty("Rating").GetValue(r) is int i && i > 0)
                    .Select(r => Convert.ToDouble((int)r.GetType().GetProperty("Rating").GetValue(r)))
                    .ToList();
            }

            vm.AvgSatisfaction = satisfactionValues.Any() ? Math.Round(satisfactionValues.Average(), 1) : 0.0;

            // Populate Details (simple top rows)
            var topDetails = requests
                .OrderByDescending(r => (DateTime)r.GetType().GetProperty("CreatedAt").GetValue(r))
                .Take(20)
                .Select(r => {
                    var student = r.GetType().GetProperty("StudentName")?.GetValue(r)?.ToString() ?? "-";
                    var serviceType = r.GetType().GetProperty("ServiceType")?.GetValue(r)?.ToString() ?? "-";
                    var urgency = r.GetType().GetProperty("Urgency")?.GetValue(r)?.ToString() ?? "-";
                    var status = r.GetType().GetProperty("Status")?.GetValue(r)?.ToString() ?? "-";
                    var created = r.GetType().GetProperty("CreatedAt")?.GetValue(r) is DateTime c ? c.ToString("yyyy-MM-dd HH:mm") : "-";
                    var consultantName = "-";
                    var consultantProp = r.GetType().GetProperty("Consultant");
                    if (consultantProp != null)
                    {
                        var consultantObj = consultantProp.GetValue(r);
                        if (consultantObj != null)
                        {
                            var fullNameProp = consultantObj.GetType().GetProperty("FullName");
                            if (fullNameProp != null)
                                consultantName = fullNameProp.GetValue(consultantObj)?.ToString() ?? "-";
                        }
                    }

                    return new MetricDetail
                    {
                        Title = student,
                        Subtitle = $"{serviceType} • {urgency}",
                        RightText = $"{status}\n{created}\n{consultantName}"
                    };
                })
                .ToList();

            vm.Details = topDetails;

            // Also populate RawDetails with lightweight anonymous objects (view can use them)
            vm.RawDetails = requests.Select(r => new {
                Id = r.GetType().GetProperty("Id")?.GetValue(r),
                StudentName = r.GetType().GetProperty("StudentName")?.GetValue(r),
                ServiceType = r.GetType().GetProperty("ServiceType")?.GetValue(r),
                Urgency = r.GetType().GetProperty("Urgency")?.GetValue(r),
                Status = r.GetType().GetProperty("Status")?.GetValue(r),
                CreatedAt = r.GetType().GetProperty("CreatedAt")?.GetValue(r),
                ConsultantFullName = r.GetType().GetProperty("Consultant") != null ?
                    (r.GetType().GetProperty("Consultant").GetValue(r) is object cons && cons.GetType().GetProperty("FullName") != null ? cons.GetType().GetProperty("FullName").GetValue(cons) : null)
                    : null
            }).Cast<object>().ToList();

            return View(vm);
        }
    }
}

