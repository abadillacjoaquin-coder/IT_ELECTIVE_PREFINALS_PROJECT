using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class Ticket : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
