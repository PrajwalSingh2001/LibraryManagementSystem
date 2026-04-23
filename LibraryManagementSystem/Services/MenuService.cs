using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services;

public class MenuService
{
    private readonly ApplicationDbContext _context;

    public MenuService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Menu>> GetMenusByRoleIdAsync(int roleId)
    {
        var menuIds = await _context.RoleMenus
            .Where(rm => rm.RoleId == roleId && rm.CanView)
            .Select(rm => rm.MenuId)
            .ToListAsync();

        var menus = await _context.Menus
            .Where(m => menuIds.Contains(m.Id) && m.IsActive && !m.IsDeleted)
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync();

        return menus;
    }

    public async Task<List<Menu>> GetAllParentMenusAsync()
    {
        return await _context.Menus
            .Where(m => m.ParentMenuId == null && m.IsActive && !m.IsDeleted)
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync();
    }

    public async Task<List<Menu>> GetSubMenusAsync(int parentMenuId)
    {
        return await _context.Menus
            .Where(m => m.ParentMenuId == parentMenuId && m.IsActive && !m.IsDeleted)
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync();
    }

    public async Task<bool> HasAccessAsync(int roleId, string controllerName, string actionName)
    {
        var menu = await _context.Menus
            .FirstOrDefaultAsync(m => m.URL != null && m.URL.Contains(controllerName) && m.IsActive && !m.IsDeleted);

        if (menu == null) return false;

        var roleMenu = await _context.RoleMenus
            .FirstOrDefaultAsync(rm => rm.RoleId == roleId && rm.MenuId == menu.Id);

        return roleMenu != null;
    }

    public async Task<bool> HasPermissionAsync(int roleId, string controllerName, string permission)
    {
        var menu = await _context.Menus
            .FirstOrDefaultAsync(m => m.URL != null && m.URL.Contains(controllerName) && m.IsActive && !m.IsDeleted);

        if (menu == null) return false;

        var roleMenu = await _context.RoleMenus
            .FirstOrDefaultAsync(rm => rm.RoleId == roleId && rm.MenuId == menu.Id);

        if (roleMenu == null) return false;

        return permission.ToLower() switch
        {
            "view" => roleMenu.CanView,
            "add" => roleMenu.CanAdd,
            "edit" => roleMenu.CanEdit,
            "delete" => roleMenu.CanDelete,
            _ => false
        };
    }
}