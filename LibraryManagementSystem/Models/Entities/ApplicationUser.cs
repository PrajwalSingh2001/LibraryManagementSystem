using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models.Entities;

public class ApplicationUser : IdentityUser<int>
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public int? RoleId { get; set; }

    [ForeignKey("RoleId")]
    public virtual ApplicationIdentityRole? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime? LastModifiedDate { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [StringLength(100)]
    public string? LastModifiedBy { get; set; }

    public bool IsEmailVerified { get; set; } = false;

    [StringLength(100)]
    public string? ConfirmationToken { get; set; }

    public string? SecurityStampValue { get; set; } = Guid.NewGuid().ToString();
}