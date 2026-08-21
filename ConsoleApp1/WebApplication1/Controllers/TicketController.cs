using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class TicketController : Controller
    {
        private static readonly List<Ticket> SampleTickets = new List<Ticket>
        {
            new Ticket
            {
                TicketId = 101,
                Title = "VPN Access Issue",
                Description = "User cannot connect to the internal network remotely.",
                Status = "In Progress",
                Priority = "High",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Customer = new Customer { Name = "Alice Johnson", Email = "alice@clientcorp.com" },
                AssignedEmployee = new Employee { FullName = "John Doe" }
            }
        };

        public IActionResult Index()
        {
            return View(SampleTickets);
        }

        public IActionResult Details(int id)
        {
            var ticket = SampleTickets.FirstOrDefault(t => t.TicketId == id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        public IActionResult Create()
        {
            ViewBag.Customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Acme Corp" },
                new Customer { CustomerId = 2, Name = "Stark Industries" }
            };
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                ticket.TicketId = SampleTickets.Count > 0 ? SampleTickets.Max(t => t.TicketId) + 1 : 101;
                ticket.CreatedAt = DateTime.UtcNow;
                ticket.Status = "Open";
                SampleTickets.Add(ticket);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Acme Corp" },
                new Customer { CustomerId = 2, Name = "Stark Industries" }
            };
            return View(ticket);
        }

        // ==========================================
        // ADDED FOR USER STORY 13: TICKET ASSIGNMENT
        // ==========================================

        public IActionResult Assign(int id)
        {
            var ticket = SampleTickets.FirstOrDefault(t => t.TicketId == id);
            if (ticket == null) return NotFound();

            ViewBag.Employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, FullName = "John Doe" },
                new Employee { EmployeeId = 2, FullName = "Jane Smith" },
                new Employee { EmployeeId = 3, FullName = "Robert Taylor" }
            };

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assign(int ticketId, int assignedEmployeeId)
        {
            var ticket = SampleTickets.FirstOrDefault(t => t.TicketId == ticketId);
            if (ticket != null)
            {
                ticket.AssignedEmployeeId = assignedEmployeeId;
                ticket.Status = "In Progress";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddComment(int ticketId, string commentText)
        {
            var ticket = SampleTickets.FirstOrDefault(t => t.TicketId == ticketId);
            if (ticket != null && !string.IsNullOrWhiteSpace(commentText))
            {
                ticket.Comments.Add(new TicketComment
                {
                    CommentId = ticket.Comments.Count + 1,
                    TicketId = ticketId,
                    CommentText = commentText,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }
        public IActionResult UploadAttachment(int ticketId)
        {
            var ticket = SampleTickets.FirstOrDefault(t => t.TicketId == ticketId);
            if (ticket == null) return NotFound();

            ViewBag.TicketId = ticketId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadAttachment(int ticketId, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                // Mock upload logic for UI prototype
                TempData["SuccessMessage"] = $"File '{file.FileName}' attached successfully.";
                return RedirectToAction(nameof(Details), new { id = ticketId });
            }

            ModelState.AddModelError("", "Please select a valid file to upload.");
            ViewBag.TicketId = ticketId;
            return View();
        }

        public IActionResult Index(string searchString, string statusFilter)
        {

            IQueryable<Ticket> query = SampleTickets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(t => t.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                                         t.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                query = query.Where(t => t.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            var model = query.ToList();

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter;

            return View(model);
        }
    }
}