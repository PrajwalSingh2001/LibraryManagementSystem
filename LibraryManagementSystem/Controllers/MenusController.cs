using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class MenusController : Controller
{
    private readonly ApplicationDbContext _context;

    public MenusController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var menus = await _context.Menus
            .Include(m => m.ParentMenu)
            .Where(m => !m.IsDeleted)
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync();
        return View(menus);
    }

    public IActionResult Create()
    {
        ViewData["ParentMenuId"] = new SelectList(_context.Menus.Where(m => m.ParentMenuId == null && !m.IsDeleted).ToList(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Menu menu)
    {
        if (ModelState.IsValid)
        {
            menu.CreatedDate = DateTime.Now;
            menu.CreatedBy = User.Identity?.Name;
            menu.IsActive = true;
            menu.IsDeleted = false;
            _context.Menus.Add(menu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ParentMenuId"] = new SelectList(_context.Menus.Where(m => m.ParentMenuId == null && !m.IsDeleted).ToList(), "Id", "Name");
        return View(menu);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null || menu.IsDeleted) return NotFound();
        ViewData["ParentMenuId"] = new SelectList(_context.Menus.Where(m => m.ParentMenuId == null && !m.IsDeleted).ToList(), "Id", "Name", menu.ParentMenuId);
        return View(menu);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Menu menu)
    {
        if (id != menu.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                menu.LastModifiedDate = DateTime.Now;
                menu.LastModifiedBy = User.Identity?.Name;
                _context.Menus.Update(menu);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MenuExists(menu.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["ParentMenuId"] = new SelectList(_context.Menus.Where(m => m.ParentMenuId == null && !m.IsDeleted).ToList(), "Id", "Name", menu.ParentMenuId);
        return View(menu);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null || menu.IsDeleted) return NotFound();
        menu.IsDeleted = true;
        menu.LastModifiedDate = DateTime.Now;
        menu.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MenuExists(int id)
    {
        return _context.Menus.Any(m => m.Id == id && !m.IsDeleted);
    }
}