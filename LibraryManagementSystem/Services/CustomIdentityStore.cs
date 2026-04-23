using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Services;

public class CustomUserStore : UserStore<ApplicationUser, ApplicationIdentityRole, ApplicationDbContext, int>
{
    public CustomUserStore(ApplicationDbContext context) : base(context)
    {
    }

    public override Task<ApplicationUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email!.ToUpper() == normalizedEmail.ToUpper(), cancellationToken);
    }

    public override Task<ApplicationUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken = default)
    {
        return Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserName!.ToUpper() == normalizedUserName.ToUpper(), cancellationToken);
    }
}

public class CustomRoleStore : RoleStore<ApplicationIdentityRole, ApplicationDbContext, int>
{
    public CustomRoleStore(ApplicationDbContext context) : base(context)
    {
    }

    public override Task<ApplicationIdentityRole?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken = default)
    {
        return Context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name!.ToUpper() == normalizedRoleName.ToUpper(), cancellationToken);
    }
}