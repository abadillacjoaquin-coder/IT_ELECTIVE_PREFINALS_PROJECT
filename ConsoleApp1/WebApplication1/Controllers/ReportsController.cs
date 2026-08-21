using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ReportsController : Controller
    {
        private readonly HelpDeskContext _context;

        public ReportsController(HelpDeskContext context)
        {
            _context = context;
        }

        // US 25: Reports Dashboard View
        public IActionResult Index()
        {
            return View();
        }

        // US 21: Unassigned Tickets
        public async Task<IActionResult> UnassignedTickets()
        {
            var tickets = await _context.Tickets
                .Where(t => !t.TicketAssignments.Any(ta => ta.UnassignedAt == null))
                .Select(t => new UnassignedTicketViewModel
                {
                    TicketId = t.Id,
                    Subject = t.Subject,
                    CustomerName = t.Customer.CompanyName,
                    Priority = t.Priority.Name,
                    Status = t.Status.Name,
                    CreatedAt = t.CreatedAt
                })
                .AsNoTracking()
                .ToListAsync();

            return View(tickets);
        }

        // US 22: Multiple Assignees
        public async Task<IActionResult> MultipleAssignees()
        {
            var tickets = await _context.Tickets
                .Where(t => t.TicketAssignments.Count(ta => ta.UnassignedAt == null) > 1)
                .Select(t => new MultipleAssigneeViewModel
                {
                    TicketId = t.Id,
                    Subject = t.Subject,
                    ActiveAssigneeCount = t.TicketAssignments.Count(ta => ta.UnassignedAt == null),
                    Assignees = t.TicketAssignments
                        .Where(ta => ta.UnassignedAt == null)
                        .Select(ta => ta.Employee.FirstName + " " + ta.Employee.LastName)
                        .ToList()
                })
                .AsNoTracking()
                .ToListAsync();

            return View(tickets);
        }

        // US 23: Primary Assignee Query & View
        public async Task<IActionResult> PrimaryAssignees()
        {
            var tickets = await _context.Tickets
                .Select(t => new PrimaryAssigneeViewModel
                {
                    TicketId = t.Id,
                    Subject = t.Subject,
                    PrimaryAssignee = t.TicketAssignments
                        .Where(ta => ta.IsPrimary == 1 && ta.UnassignedAt == null)
                        .Select(ta => ta.Employee.FirstName + " " + ta.Employee.LastName)
                        .FirstOrDefault() ?? "Unassigned"
                })
                .AsNoTracking()
                .ToListAsync();

            return View(tickets);
        }

        // US 24: Category Hierarchy Query & View
        public async Task<IActionResult> CategoryHierarchy()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryHierarchyViewModel
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.Name : "Root Category"
                })
                .AsNoTracking()
                .ToListAsync();

            return View(categories);
        }
    }
}