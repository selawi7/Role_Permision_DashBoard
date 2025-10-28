using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Dashboard.Services;

namespace Dashboard.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string _permission;

        public RequirePermissionAttribute(string permission)
        {
            _permission = permission;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var permissionService = context.HttpContext.RequestServices.GetService<IPermissionService>();
            
            if (permissionService == null)
            {
                context.Result = new StatusCodeResult(500);
                return;
            }

            // Get user ID from session
            var userIdString = context.HttpContext.Session.GetString("UserId");
            
            if (string.IsNullOrEmpty(userIdString))
            {
                // User not logged in, redirect to login
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            if (!int.TryParse(userIdString, out int userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var hasPermission = await permissionService.HasPermissionAsync(userId, _permission);
            
            if (!hasPermission)
            {
                // Redirect to access denied page
                context.Result = new RedirectToActionResult("AccessDenied", "Home", new { message = $"Required permission: {_permission}" });
            }
        }
    }
}
