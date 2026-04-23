using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class SubscriptionDepartmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SubscriptionDepartmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var subscriptionDepartments = await _context.SubscriptionDepartments
            .Include(sd => sd.Subscription)
            .Include(sd => sd.Department)
            .Where(sd => !sd.IsDeleted)
            .ToListAsync();
        return View(subscriptionDepartments);
    }

    public IActionResult Create()
    {
        ViewData["SubscriptionId"] = _context.Subscriptions.Where(s => !s.IsDeleted).ToList();
        ViewData["DepartmentId"] = _context.Departments.Where(d => !d.IsDeleted).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubscriptionDepartment subscriptionDepartment)
    {
        if (ModelState.IsValid)
        {
            subscriptionDepartment.CreatedDate = DateTime.Now;
            subscriptionDepartment.CreatedBy = User.Identity?.Name;
            subscriptionDepartment.IsActive = true;
            subscriptionDepartment.IsDeleted = false;
            _context.SubscriptionDepartments.Add(subscriptionDepartment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["SubscriptionId"] = _context.Subscriptions.Where(s => !s.IsDeleted).ToList();
        ViewData["DepartmentId"] = _context.Departments.Where(d => !d.IsDeleted).ToList();
        return View(subscriptionDepartment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var subscriptionDepartment = await _context.SubscriptionDepartments.FindAsync(id);
        if (subscriptionDepartment == null || subscriptionDepartment.IsDeleted) return NotFound();
        subscriptionDepartment.IsDeleted = true;
        subscriptionDepartment.LastModifiedDate = DateTime.Now;
        subscriptionDepartment.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}