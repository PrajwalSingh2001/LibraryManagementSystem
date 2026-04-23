using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models.Entities;

public class BaseEntity
{
    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Column(TypeName = "datetime")]
    public DateTime? LastModifiedDate { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [StringLength(100)]
    public string? LastModifiedBy { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;
}

public class Department : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    public virtual ICollection<SubscriptionDepartment> SubscriptionDepartments { get; set; } = new List<SubscriptionDepartment>();
}

public class Book : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Author { get; set; }

    [StringLength(100)]
    public string? ISBN { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public int? DepartmentId { get; set; }

    [ForeignKey("DepartmentId")]
    public virtual Department? Department { get; set; }

    public int Quantity { get; set; } = 1;

    public virtual ICollection<BookSubscription> BookSubscriptions { get; set; } = new List<BookSubscription>();
}

public class Subscription : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public decimal Amount { get; set; }

    public int DurationInDays { get; set; }

    public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();

    public virtual ICollection<SubscriptionDepartment> SubscriptionDepartments { get; set; } = new List<SubscriptionDepartment>();
}

public class Plan : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int DurationInDays { get; set; }

    public int SubscriptionId { get; set; }

    [ForeignKey("SubscriptionId")]
    public virtual Subscription? Subscription { get; set; }

    public virtual ICollection<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
}

public class PaymentMethod : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsDefault { get; set; } = false;

    public int PlanId { get; set; }

    [ForeignKey("PlanId")]
    public virtual Plan? Plan { get; set; }
}

public class Menu : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? URL { get; set; }

    [StringLength(100)]
    public string? Icon { get; set; }

    public int? ParentMenuId { get; set; }

    [ForeignKey("ParentMenuId")]
    public virtual Menu? ParentMenu { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ICollection<Menu> SubMenus { get; set; } = new List<Menu>();

    public virtual ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
}

public class RoleMenu : BaseEntity
{
    [Key]
    public int Id { get; set; }

    public int RoleId { get; set; }

    [ForeignKey("RoleId")]
    public virtual ApplicationIdentityRole? Role { get; set; }

    public int MenuId { get; set; }

    [ForeignKey("MenuId")]
    public virtual Menu? Menu { get; set; }

    public bool CanView { get; set; } = true;

    public bool CanAdd { get; set; } = false;

    public bool CanEdit { get; set; } = false;

    public bool CanDelete { get; set; } = false;
}

public class SubscriptionDepartment : BaseEntity
{
    [Key]
    public int Id { get; set; }

    public int SubscriptionId { get; set; }

    [ForeignKey("SubscriptionId")]
    public virtual Subscription? Subscription { get; set; }

    public int DepartmentId { get; set; }

    [ForeignKey("DepartmentId")]
    public virtual Department? Department { get; set; }
}

public class BookSubscription : BaseEntity
{
    [Key]
    public int Id { get; set; }

    public int BookId { get; set; }

    [ForeignKey("BookId")]
    public virtual Book? Book { get; set; }

    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    public DateTime SubscriptionStartDate { get; set; }

    public DateTime SubscriptionEndDate { get; set; }

    public bool IsActiveSubscription { get; set; } = true;
}