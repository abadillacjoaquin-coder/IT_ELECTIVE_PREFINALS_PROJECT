using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class TicketController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
