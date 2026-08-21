using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class Department : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
