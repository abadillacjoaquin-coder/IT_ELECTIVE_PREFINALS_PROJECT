# Database Structure - lycevm.db

## Tables
* Departments - Stores company departments.
* Employees - Stores staff details linked to departments.
* Teams - Groups within departments.
* TeamMembers - Join table for teams and employees.
* Customers - Client information.
* TicketCategories - Category lookup table (has sub-categories).
* TicketPriorities - Priority levels and response times.
* TicketStatuses - Open/Closed status tracking.
* Tickets - Main support ticket records.
* TicketAssignments - Assigns employees to tickets.
* TicketComments - Comments added to tickets.
* Tags - Labels for tickets.
* TicketTags - Join table for tickets and tags.
* TicketAttachments - Files attached to tickets.

## Primary Keys
* Single Primary Keys:
  - Id column on Departments, Employees, Teams, Customers, TicketCategories, TicketPriorities, TicketStatuses, Tickets, TicketComments, Tags, and TicketAttachments.
* Composite Primary Keys:
  - TeamMembers: (TeamId, EmployeeId)
  - TicketAssignments: (TicketId, EmployeeId)
  - TicketTags: (TicketId, TagId)

## Foreign Keys
* Employees.DepartmentId -> Departments.Id
* Teams.DepartmentId -> Departments.Id
* TeamMembers.TeamId -> Teams.Id
* TeamMembers.EmployeeId -> Employees.Id
* TicketCategories.ParentCategoryId -> TicketCategories.Id
* Tickets.CustomerId -> Customers.Id
* Tickets.CategoryId -> TicketCategories.Id
* Tickets.PriorityId -> TicketPriorities.Id
* Tickets.StatusId -> TicketStatuses.Id
* TicketAssignments.TicketId -> Tickets.Id
* TicketAssignments.EmployeeId -> Employees.Id
* TicketComments.TicketId -> Tickets.Id
* TicketComments.EmployeeId -> Employees.Id
* TicketTags.TicketId -> Tickets.Id
* TicketTags.TagId -> Tags.Id
* TicketAttachments.TicketId -> Tickets.Id

## Nullable Fields
* TicketCategories: ParentCategoryId (root categories don't have a parent)
* Tickets: UpdatedAt, DueAt, ResolvedAt, ClosedAt
* TicketAssignments: UnassignedAt
* TicketComments: EmployeeId (can be null for customer/system messages)

## Relationships
* 1-to-Many: Departments to Employees, Customers to Tickets, Ticket Categories/Priorities/Statuses to Tickets, Tickets to Comments/Attachments.
* Many-to-Many: Teams and Employees (via TeamMembers), Tickets and Employees (via TicketAssignments), Tickets and Tags (via TicketTags).
* Self-Referencing: TicketCategories (ParentCategoryId links to another Category Id).
