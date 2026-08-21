using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class EmployeeTeam : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
