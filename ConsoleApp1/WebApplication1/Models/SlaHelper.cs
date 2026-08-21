using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class SlaHelper : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
