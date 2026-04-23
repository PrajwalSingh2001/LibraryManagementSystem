using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class PlansController : Controller
{
    private readonly ApplicationDbContext _context;

    public PlansController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _context.Plans
            .Include(p => p.Subscription)
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(plans);
    }

    public IActionResult Create()
    {
        ViewData["SubscriptionId"] = new SelectList(_context.Subscriptions.Where(s => !s.IsDeleted).ToList(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Plan plan)
    {
        if (ModelState.IsValid)
        {
            plan.CreatedDate = DateTime.Now;
            plan.CreatedBy = User.Identity?.Name;
            plan.IsActive = true;
            plan.IsDeleted = false;
            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["SubscriptionId"] = new SelectList(_context.Subscriptions.Where(s => !s.IsDeleted).ToList(), "Id", "Name");
        return View(plan);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null || plan.IsDeleted) return NotFound();
        ViewData["SubscriptionId"] = new SelectList(_context.Subscriptions.Where(s => !s.IsDeleted).ToList(), "Id", "Name", plan.SubscriptionId);
        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Plan plan)
    {
        if (id != plan.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                plan.LastModifiedDate = DateTime.Now;
                plan.LastModifiedBy = User.Identity?.Name;
                _context.Plans.Update(plan);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlanExists(plan.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["SubscriptionId"] = new SelectList(_context.Subscriptions.Where(s => !s.IsDeleted).ToList(), "Id", "Name", plan.SubscriptionId);
        return View(plan);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null || plan.IsDeleted) return NotFound();
        plan.IsDeleted = true;
        plan.LastModifiedDate = DateTime.Now;
        plan.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PlanExists(int id)
    {
        return _context.Plans.Any(p => p.Id == id && !p.IsDeleted);
    }
}