using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationIdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationIdentityRole> roleManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .Include(u => u.Role)
            .Where(u => !u.IsDeleted)
            .ToListAsync();
        return View(users);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegisterModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                EmailConfirmed = true,
                IsEmailVerified = true,
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var user = await _userManager.FindByIdAsync(id.ToString()!);
        if (user == null || user.IsDeleted) return NotFound();
        ViewData["RoleId"] = new SelectList(await _roleManager.Roles.ToListAsync(), "Id", "Name", user.RoleId);
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ApplicationUser model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id.ToString());
                if (user != null)
                {
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.RoleId = model.RoleId;
                    user.IsActive = model.IsActive;
                    user.LastModifiedDate = DateTime.Now;
                    user.LastModifiedBy = User.Identity?.Name;
                    await _userManager.UpdateAsync(user);
                }
            }
            catch (DbUpdateConcurrencyException) { }
            return RedirectToAction(nameof(Index));
        }
        ViewData["RoleId"] = new SelectList(await _roleManager.Roles.ToListAsync(), "Id", "Name", model.RoleId);
        return View(model);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var user = await _userManager.FindByIdAsync(id.ToString()!);
        if (user == null) return NotFound();
        user.IsDeleted = true;
        user.IsActive = false;
        user.LastModifiedDate = DateTime.Now;
        user.LastModifiedBy = User.Identity?.Name;
        await _userManager.UpdateAsync(user);
        return RedirectToAction(nameof(Index));
    }
}