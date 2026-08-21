# Database Documentation & Query Specifications

This document details the database schema mappings, analytical LINQ queries, composite key configurations, and indexing decisions for the Help Desk System.

---

## 1. Entity Relationship (ER) Mappings & Composite Keys

* **TicketAssignments (Junction Table)**
  * **Composite Key / Primary Key:** `TicketId`, `EmployeeId`, `AssignedAt`
  * **Foreign Keys:**
    * `TicketId` -> `Tickets.Id`
    * `EmployeeId` -> `Employees.Id`
  * **Relationships:** Configured as a many-to-many junction entity linking `Tickets` and `Employees` with historical assignment tracking via `UnassignedAt`.

* **Categories (Self-Referencing Hierarchy)**
  * **Foreign Key:** `ParentCategoryId` -> `Categories.Id` (Nullable)
  * **Relationship:** Represents root categories when `ParentCategoryId == null` and subcategories when pointing to a parent `Id`.

---

## 2. Analytical Queries Implementation

### US 21: Unassigned Tickets Query
* **Purpose:** Retrieves tickets that currently have no active assignees.
* **Logic:** Filters tickets where `TicketAssignments` has no entries with `UnassignedAt == null`.
```csharp
var tickets = await _context.Tickets
    .AsNoTracking()
    .Where(t => !t.TicketAssignments.Any(ta => ta.UnassignedAt == null))
    .Select(t => new UnassignedTicketViewModel { ... })
    .ToListAsync();

    var tickets = await _context.Tickets
    .AsNoTracking()
    .Where(t => t.TicketAssignments.Count(ta => ta.UnassignedAt == null) > 1)
    .Select(t => new MultipleAssigneeViewModel { ... })
    .ToListAsync();
    
    var tickets = await _context.Tickets
    .AsNoTracking()
    .Select(t => new PrimaryAssigneeViewModel {
        PrimaryAssignee = t.TicketAssignments
            .Where(ta => ta.IsPrimary == 1 && ta.UnassignedAt == null)
            .Select(ta => ta.Employee.FirstName + " " + ta.Employee.LastName)
            .FirstOrDefault() ?? "Unassigned"
    })
    .ToListAsync();

    var categories = await _context.Categories
    .AsNoTracking()
    .Select(c => new CategoryHierarchyViewModel {
        ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.Name : "Root Category"
    })
    .ToListAsync();