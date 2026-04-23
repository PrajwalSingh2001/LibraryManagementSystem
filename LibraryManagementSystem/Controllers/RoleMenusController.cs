using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class RoleMenusController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<ApplicationIdentityRole> _roleManager;

    public RoleMenusController(ApplicationDbContext context, RoleManager<ApplicationIdentityRole> roleManager)
    {
        _context = context;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index(int? roleId)
    {
        var viewModel = new RoleMenuViewModel();

        var roles = await _roleManager.Roles.ToListAsync();
        viewModel.Roles = roles;

        if (roleId.HasValue)
        {
            viewModel.SelectedRoleId = roleId.Value;
            var menus = await _context.Menus
                .Where(m => !m.IsDeleted)
                .OrderBy(m => m.ParentMenuId)
                .ThenBy(m => m.DisplayOrder)
                .ToListAsync();

            var roleMenus = await _context.RoleMenus
                .Where(rm => rm.RoleId == roleId.Value)
                .ToDictionaryAsync(rm => rm.MenuId, rm => rm);

            viewModel.MenuPermissions = menus.Select(m => new MenuPermissionViewModel
            {
                MenuId = m.Id,
                MenuName = m.Name,
                CanView = roleMenus.ContainsKey(m.Id) ? roleMenus[m.Id].CanView : false,
                CanAdd = roleMenus.ContainsKey(m.Id) ? roleMenus[m.Id].CanAdd : false,
                CanEdit = roleMenus.ContainsKey(m.Id) ? roleMenus[m.Id].CanEdit : false,
                CanDelete = roleMenus.ContainsKey(m.Id) ? roleMenus[m.Id].CanDelete : false
            }).ToList();
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(int roleId, List<MenuPermissionViewModel> permissions)
    {
        foreach (var permission in permissions)
        {
            var existing = await _context.RoleMenus
                .FirstOrDefaultAsync(rm => rm.RoleId == roleId && rm.MenuId == permission.MenuId);

            if (existing != null)
            {
                existing.CanView = permission.CanView;
                existing.CanAdd = permission.CanAdd;
                existing.CanEdit = permission.CanEdit;
                existing.CanDelete = permission.CanDelete;
                existing.LastModifiedDate = DateTime.Now;
                existing.LastModifiedBy = User.Identity?.Name;
            }
            else
            {
                var newRoleMenu = new RoleMenu
                {
                    RoleId = roleId,
                    MenuId = permission.MenuId,
                    CanView = permission.CanView,
                    CanAdd = permission.CanAdd,
                    CanEdit = permission.CanEdit,
                    CanDelete = permission.CanDelete,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.RoleMenus.Add(newRoleMenu);
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { roleId });
    }
}

public class RoleMenuViewModel
{
    public List<ApplicationIdentityRole> Roles { get; set; } = new();
    public int SelectedRoleId { get; set; }
    public List<MenuPermissionViewModel> MenuPermissions { get; set; } = new();
}

public class MenuPermissionViewModel
{
    public int MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public bool CanView { get; set; }
    public bool CanAdd { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}