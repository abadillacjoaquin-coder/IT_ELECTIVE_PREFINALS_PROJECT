using Microsoft.AspNetCore.Mvc;

public async Task<IActionResult> EmployeeWorkload()
{
    var workload = await _context.Employees
        .Where(e => e.IsActive == 1)
        .Select(e => new EmployeeWorkloadViewModel
        {
            EmployeeName = e.FirstName + " " + e.LastName,
            DepartmentName = e.Department.Name,
            UnresolvedTicketCount = _context.TicketAssignments
                .Where(ta => ta.EmployeeId == e.Id && ta.UnassignedAt == null)
                .Select(ta => ta.Ticket)
                .Count(t => t.Status.IsClosed == 0)
        })
        .AsNoTracking()
        .ToListAsync();

    return View(workload);
}