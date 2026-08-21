using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class TicketComment : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
