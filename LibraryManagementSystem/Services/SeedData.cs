using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Services;

public class SeedData
{
    public static async Task Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        await SeedRoles(context);
        await SeedMenus(context);
        await SeedDefaultUsers(services);
    }

    private static async Task SeedRoles(ApplicationDbContext context)
    {
        var roles = new[] { "Admin", "SuperAdmin", "User" };
        foreach (var roleName in roles)
        {
            var exists = await context.Set<ApplicationIdentityRole>().AnyAsync(r => r.Name == roleName);
            if (!exists)
            {
                var role = new ApplicationIdentityRole
                {
                    Name = roleName,
                    Description = $"{roleName} role",
                    CreatedDate = DateTime.Now,
                    CreatedBy = "System",
                    IsActive = true,
                    IsDeleted = false
                };
                context.Set<ApplicationIdentityRole>().Add(role);
            }
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedMenus(ApplicationDbContext context)
    {
        var menuData = new[]
        {
            new { Name = "Dashboard", URL = "/Home", Icon = "bi-house", DisplayOrder = 1 },
            new { Name = "User Management", URL = "#", Icon = "bi-people", DisplayOrder = 2 },
            new { Name = "Books", URL = "/Books", Icon = "bi-book", DisplayOrder = 3 },
            new { Name = "Departments", URL = "/Departments", Icon = "bi-folder", DisplayOrder = 4 },
            new { Name = "Subscriptions", URL = "/Subscriptions", Icon = "bi-credit-card", DisplayOrder = 5 },
            new { Name = "Plans", URL = "/Plans", Icon = "bi-list-check", DisplayOrder = 6 },
            new { Name = "Payment Methods", URL = "/PaymentMethods", Icon = "bi-cash", DisplayOrder = 7 },
            new { Name = "Roles", URL = "/Roles", Icon = "bi-shield", DisplayOrder = 8 },
            new { Name = "Menus", URL = "/Menus", Icon = "bi-menu-button", DisplayOrder = 9 },
        };

        foreach (var m in menuData)
        {
            var exists = await context.Menus.AnyAsync(x => x.Name == m.Name);
            if (!exists)
            {
                context.Menus.Add(new Menu
                {
                    Name = m.Name,
                    URL = m.URL,
                    Icon = m.Icon,
                    DisplayOrder = m.DisplayOrder,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                });
            }
        }
        await context.SaveChangesAsync();

        var adminRole = await context.Set<ApplicationIdentityRole>().FirstOrDefaultAsync(r => r.Name == "Admin");
        var superAdminRole = await context.Set<ApplicationIdentityRole>().FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
        var userRole = await context.Set<ApplicationIdentityRole>().FirstOrDefaultAsync(r => r.Name == "User");

        if (adminRole == null || superAdminRole == null || userRole == null) return;

        var menus = await context.Menus.ToListAsync();
        foreach (var menu in menus)
        {
            var hasPermissions = await context.RoleMenus.AnyAsync(rm => rm.RoleId == adminRole.Id && rm.MenuId == menu.Id);
            if (hasPermissions) continue;

            context.RoleMenus.Add(new RoleMenu
            {
                RoleId = adminRole.Id,
                MenuId = menu.Id,
                CanView = true,
                CanAdd = true,
                CanEdit = true,
                CanDelete = true,
                CreatedDate = DateTime.Now,
                CreatedBy = "System",
                IsActive = true,
                IsDeleted = false
            });
            context.RoleMenus.Add(new RoleMenu
            {
                RoleId = superAdminRole.Id,
                MenuId = menu.Id,
                CanView = true,
                CanAdd = true,
                CanEdit = true,
                CanDelete = true,
                CreatedDate = DateTime.Now,
                CreatedBy = "System",
                IsActive = true,
                IsDeleted = false
            });
            var isUserMenu = menu.Name == "Dashboard" || menu.Name == "Books";
            context.RoleMenus.Add(new RoleMenu
            {
                RoleId = userRole.Id,
                MenuId = menu.Id,
                CanView = isUserMenu,
                CanAdd = false,
                CanEdit = false,
                CanDelete = false,
                CreatedDate = DateTime.Now,
                CreatedBy = "System",
                IsActive = true,
                IsDeleted = false
            });
        }
        await context.SaveChangesAsync();

        var departments = new[]
        {
            new { Name = "Computer Science", Description = "Books related to Computer Science" },
            new { Name = "Mathematics", Description = "Books related to Mathematics" },
            new { Name = "Physics", Description = "Books related to Physics" },
        };
        foreach (var d in departments)
        {
            var exists = await context.Departments.AnyAsync(x => x.Name == d.Name);
            if (!exists)
            {
                context.Departments.Add(new Department
                {
                    Name = d.Name,
                    Description = d.Description,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "System",
                    IsActive = true,
                    IsDeleted = false
                });
            }
        }
        await context.SaveChangesAsync();

        var subscriptions = new[]
        {
            new { Name = "Basic", Description = "Basic subscription", Amount = 100m, DurationInDays = 30 },
            new { Name = "Premium", Description = "Premium subscription", Amount = 500m, DurationInDays = 30 },
        };
        foreach (var s in subscriptions)
        {
            var exists = await context.Subscriptions.AnyAsync(x => x.Name == s.Name);
            if (!exists)
            {
                context.Subscriptions.Add(new Subscription
                {
                    Name = s.Name,
                    Description = s.Description,
                    Amount = s.Amount,
                    DurationInDays = s.DurationInDays,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "System",
                    IsActive = true,
                    IsDeleted = false
                });
            }
        }
        await context.SaveChangesAsync();

        var basicSub = await context.Subscriptions.FirstOrDefaultAsync(s => s.Name == "Basic");
        if (basicSub != null)
        {
            var plans = new[]
            {
                new { Name = "Monthly", Description = "Monthly plan", Price = 100m, DurationInDays = 30 },
                new { Name = "Yearly", Description = "Yearly plan", Price = 1000m, DurationInDays = 365 },
            };
            foreach (var p in plans)
            {
                var exists = await context.Plans.AnyAsync(x => x.Name == p.Name);
                if (!exists)
                {
                    context.Plans.Add(new Plan
                    {
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        DurationInDays = p.DurationInDays,
                        SubscriptionId = basicSub.Id,
                        CreatedDate = DateTime.Now,
                        CreatedBy = "System",
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
            await context.SaveChangesAsync();

            var monthlyPlan = await context.Plans.FirstOrDefaultAsync(p => p.Name == "Monthly");
            if (monthlyPlan != null)
            {
                var exists = await context.PaymentMethods.AnyAsync(pm => pm.Name == "Credit Card");
                if (!exists)
                {
                    context.PaymentMethods.Add(new PaymentMethod
                    {
                        Name = "Credit Card",
                        Description = "Pay via Credit Card",
                        IsDefault = true,
                        PlanId = monthlyPlan.Id,
                        CreatedDate = DateTime.Now,
                        CreatedBy = "System",
                        IsActive = true,
                        IsDeleted = false
                    });
                }
            }
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedDefaultUsers(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var existingAdmin = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@123");
        if (existingAdmin == null)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var securityStamp = Guid.NewGuid().ToString();
            var adminUser = new ApplicationUser
            {
                UserName = "admin@123",
                Email = "admin@123",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                IsEmailVerified = true,
                CreatedDate = DateTime.Now,
                CreatedBy = "System",
                PasswordHash = hasher.HashPassword(null!, "admin@123"),
                SecurityStamp = securityStamp
            };
            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            var adminRole = await context.Set<ApplicationIdentityRole>().FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole != null)
            {
                context.UserRoles.Add(new IdentityUserRole<int>
                {
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id
                });
                await context.SaveChangesAsync();
            }
        }

        var existingSuperAdmin = await context.Users.FirstOrDefaultAsync(u => u.Email == "superadmin@123");
        if (existingSuperAdmin == null)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var securityStamp = Guid.NewGuid().ToString();
            var superAdminUser = new ApplicationUser
            {
                UserName = "superadmin@123",
                Email = "superadmin@123",
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true,
                IsEmailVerified = true,
                CreatedDate = DateTime.Now,
                CreatedBy = "System",
                PasswordHash = hasher.HashPassword(null!, "admin@123"),
                SecurityStamp = securityStamp
            };
            context.Users.Add(superAdminUser);
            await context.SaveChangesAsync();

            var superAdminRole = await context.Set<ApplicationIdentityRole>().FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
            if (superAdminRole != null)
            {
                context.UserRoles.Add(new IdentityUserRole<int>
                {
                    UserId = superAdminUser.Id,
                    RoleId = superAdminRole.Id
                });
                await context.SaveChangesAsync();
            }
        }
    }
}