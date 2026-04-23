using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class RolesController : Controller
{
    private readonly RoleManager<ApplicationIdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public RolesController(RoleManager<ApplicationIdentityRole> roleManager, ApplicationDbContext context)
    {
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        return View(roles);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _roleManager.CreateAsync(new ApplicationIdentityRole { Name = model.Name });
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return View();
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var role = await _roleManager.FindByIdAsync(id.ToString()!);
        if (role == null) return NotFound();
        var result = await _roleManager.DeleteAsync(role);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Index));
        }
        return NotFound();
    }
}

public class RoleViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}