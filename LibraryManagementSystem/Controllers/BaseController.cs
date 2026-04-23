using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagementSystem.Controllers;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
    }

    protected int GetCurrentUserRoleId()
    {
        var roleIdClaim = User.FindFirst("RoleId")?.Value;
        if (int.TryParse(roleIdClaim, out int roleId))
        {
            return roleId;
        }
        return 0;
    }

    protected string GetCurrentUserId()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
    }
}