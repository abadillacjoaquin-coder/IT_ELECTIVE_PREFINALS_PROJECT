using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class DashboardViewModel : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
