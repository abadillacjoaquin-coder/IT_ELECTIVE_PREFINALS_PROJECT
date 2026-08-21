// US 21: Unassigned Tickets Query
[HttpGet]
public async Task<IActionResult> UnassignedTickets()
{
    var tickets = await _context.Tickets
        .AsNoTracking()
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
        .ToListAsync();

    return View(tickets);
}