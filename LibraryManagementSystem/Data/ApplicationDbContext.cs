using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationIdentityRole, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<RoleMenu> RoleMenus { get; set; }
    public DbSet<SubscriptionDepartment> SubscriptionDepartments { get; set; }
    public DbSet<BookSubscription> BookSubscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.UserName).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.SecurityStamp).HasColumnName("SecurityStamp").HasMaxLength(256);
            entity.Ignore(e => e.ConcurrencyStamp);
            entity.Ignore(e => e.NormalizedEmail);
            entity.Ignore(e => e.NormalizedUserName);
            entity.Ignore(e => e.LockoutEnd);
            entity.Ignore(e => e.PhoneNumber);
        });

        builder.Entity<ApplicationIdentityRole>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Ignore(e => e.ConcurrencyStamp);
            entity.Ignore(e => e.NormalizedName);
        });

        builder.Entity<IdentityRoleClaim<int>>(entity =>
        {
            entity.ToTable("RoleClaims");
            entity.HasKey(e => e.Id);
        });

        builder.Entity<IdentityUserClaim<int>>(entity =>
        {
            entity.ToTable("UserClaims");
            entity.HasKey(e => e.Id);
        });

        builder.Entity<IdentityUserLogin<int>>(entity =>
        {
            entity.ToTable("UserLogins");
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });
        });

        builder.Entity<IdentityUserRole<int>>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(e => new { e.UserId, e.RoleId });
        });

        builder.Entity<IdentityUserToken<int>>(entity =>
        {
            entity.ToTable("UserTokens");
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });
        });

        builder.Entity<RoleMenu>()
            .HasOne(rm => rm.Role)
            .WithMany(r => r.RoleMenus)
            .HasForeignKey(rm => rm.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RoleMenu>()
            .HasOne(rm => rm.Menu)
            .WithMany(m => m.RoleMenus)
            .HasForeignKey(rm => rm.MenuId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Menu>()
            .HasOne(m => m.ParentMenu)
            .WithMany(m => m.SubMenus)
            .HasForeignKey(m => m.ParentMenuId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Book>()
            .HasOne(b => b.Department)
            .WithMany(d => d.Books)
            .HasForeignKey(b => b.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<SubscriptionDepartment>()
            .HasOne(sd => sd.Subscription)
            .WithMany(s => s.SubscriptionDepartments)
            .HasForeignKey(sd => sd.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SubscriptionDepartment>()
            .HasOne(sd => sd.Department)
            .WithMany(d => d.SubscriptionDepartments)
            .HasForeignKey(sd => sd.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BookSubscription>()
            .HasOne(bs => bs.Book)
            .WithMany(b => b.BookSubscriptions)
            .HasForeignKey(bs => bs.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BookSubscription>()
            .HasOne(bs => bs.User)
            .WithMany()
            .HasForeignKey(bs => bs.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}