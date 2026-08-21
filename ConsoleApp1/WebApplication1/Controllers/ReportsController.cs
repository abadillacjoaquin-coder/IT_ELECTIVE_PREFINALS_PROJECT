
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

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