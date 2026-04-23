using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class SubscriptionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SubscriptionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var subscriptions = await _context.Subscriptions
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.Name)
            .ToListAsync();
        return View(subscriptions);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Subscription subscription)
    {
        if (ModelState.IsValid)
        {
            subscription.CreatedDate = DateTime.Now;
            subscription.CreatedBy = User.Identity?.Name;
            subscription.IsActive = true;
            subscription.IsDeleted = false;
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(subscription);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var subscription = await _context.Subscriptions.FindAsync(id);
        if (subscription == null || subscription.IsDeleted) return NotFound();
        return View(subscription);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Subscription subscription)
    {
        if (id != subscription.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                subscription.LastModifiedDate = DateTime.Now;
                subscription.LastModifiedBy = User.Identity?.Name;
                _context.Subscriptions.Update(subscription);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubscriptionExists(subscription.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(subscription);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var subscription = await _context.Subscriptions.FindAsync(id);
        if (subscription == null || subscription.IsDeleted) return NotFound();
        subscription.IsDeleted = true;
        subscription.LastModifiedDate = DateTime.Now;
        subscription.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SubscriptionExists(int id)
    {
        return _context.Subscriptions.Any(s => s.Id == id && !s.IsDeleted);
    }
}