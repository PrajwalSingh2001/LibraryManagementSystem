using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class PaymentMethodsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PaymentMethodsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var paymentMethods = await _context.PaymentMethods
            .Include(p => p.Plan)
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(paymentMethods);
    }

    public IActionResult Create()
    {
        ViewData["PlanId"] = new SelectList(_context.Plans.Where(p => !p.IsDeleted).ToList(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentMethod paymentMethod)
    {
        if (ModelState.IsValid)
        {
            paymentMethod.CreatedDate = DateTime.Now;
            paymentMethod.CreatedBy = User.Identity?.Name;
            paymentMethod.IsActive = true;
            paymentMethod.IsDeleted = false;
            _context.PaymentMethods.Add(paymentMethod);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PlanId"] = new SelectList(_context.Plans.Where(p => !p.IsDeleted).ToList(), "Id", "Name");
        return View(paymentMethod);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var paymentMethod = await _context.PaymentMethods.FindAsync(id);
        if (paymentMethod == null || paymentMethod.IsDeleted) return NotFound();
        ViewData["PlanId"] = new SelectList(_context.Plans.Where(p => !p.IsDeleted).ToList(), "Id", "Name", paymentMethod.PlanId);
        return View(paymentMethod);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PaymentMethod paymentMethod)
    {
        if (id != paymentMethod.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                paymentMethod.LastModifiedDate = DateTime.Now;
                paymentMethod.LastModifiedBy = User.Identity?.Name;
                _context.PaymentMethods.Update(paymentMethod);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PaymentMethodExists(paymentMethod.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PlanId"] = new SelectList(_context.Plans.Where(p => !p.IsDeleted).ToList(), "Id", "Name", paymentMethod.PlanId);
        return View(paymentMethod);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var paymentMethod = await _context.PaymentMethods.FindAsync(id);
        if (paymentMethod == null || paymentMethod.IsDeleted) return NotFound();
        paymentMethod.IsDeleted = true;
        paymentMethod.LastModifiedDate = DateTime.Now;
        paymentMethod.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PaymentMethodExists(int id)
    {
        return _context.PaymentMethods.Any(p => p.Id == id && !p.IsDeleted);
    }
}