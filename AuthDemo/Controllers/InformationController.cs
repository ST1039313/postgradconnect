using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Controllers
{
    public class InformationController : Controller
    {
        // GET: /Information/Index
        public IActionResult Information()
        {
            return View();
        }
    }
}
