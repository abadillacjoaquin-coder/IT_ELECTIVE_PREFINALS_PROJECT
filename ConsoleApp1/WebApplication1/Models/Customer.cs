using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class Customer : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
