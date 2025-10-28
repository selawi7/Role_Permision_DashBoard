using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Dashboard.Data;
using Dashboard.Models;
using Dashboard.Services;
using Dashboard.Attributes;

namespace Dashboard.Controllers
{
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPermissionService _permissionService;

        public UserManagementController(ApplicationDbContext context, IPermissionService permissionService)
        {
            _context = context;
            _permissionService = permissionService;
        }

        // GET: UserManagement
        [RequirePermission("View Users")]
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ToListAsync();

            return View(users);
        }

        // GET: UserManagement/AssignRoles/5
        [RequirePermission("Edit Users")]
        public async Task<IActionResult> AssignRoles(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)
            {
                return NotFound();
            }

            var allRoles = await _context.Roles.ToListAsync();
            var userRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();

            ViewBag.User = user;
            ViewBag.AllRoles = allRoles;
            ViewBag.UserRoleIds = userRoleIds;

            return View();
        }

        // POST: UserManagement/AssignRoles/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("Edit Users")]
        public async Task<IActionResult> AssignRoles(int id, List<int> selectedRoles)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)
            {
                return NotFound();
            }

            // Remove existing roles
            _context.Users_Roles.RemoveRange(user.UserRoles);

            // Add selected roles
            if (selectedRoles != null)
            {
                foreach (var roleId in selectedRoles)
                {
                    var userRole = new Users_Roles
                    {
                        UserID = id,
                        RoleId = roleId
                    };
                    _context.Users_Roles.Add(userRole);
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "User roles updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: UserManagement/UserPermissions/5
        [RequirePermission("View Users")]
        public async Task<IActionResult> UserPermissions(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)
            {
                return NotFound();
            }

            var userPermissions = await _permissionService.GetUserPermissionsAsync(id.Value);
            var userRoles = await _permissionService.GetUserRolesAsync(id.Value);

            ViewBag.User = user;
            ViewBag.UserPermissions = userPermissions;
            ViewBag.UserRoles = userRoles;

            return View();
        }

        // GET: UserManagement/ManageRoles
        [RequirePermission("Manage Permissions")]
        public async Task<IActionResult> ManageRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .ToListAsync();

            return View(roles);
        }

        // GET: UserManagement/AssignPermissions/5
        [RequirePermission("Manage Permissions")]
        public async Task<IActionResult> AssignPermissions(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var role = await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(r => r.RoleId == id);

            if (role == null)
            {
                return NotFound();
            }

            var allPermissions = await _context.Permissions.ToListAsync();
            var rolePermissionIds = role.RolePermissions.Select(rp => rp.PermissionID).ToList();

            ViewBag.Role = role;
            ViewBag.AllPermissions = allPermissions;
            ViewBag.RolePermissionIds = rolePermissionIds;

            return View();
        }

        // POST: UserManagement/AssignPermissions/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("Manage Permissions")]
        public async Task<IActionResult> AssignPermissions(int id, List<int> selectedPermissions)
        {
            var role = await _context.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.RoleId == id);

            if (role == null)
            {
                return NotFound();
            }

            // Remove existing permissions
            _context.Roles_Permissions.RemoveRange(role.RolePermissions);

            // Add selected permissions
            if (selectedPermissions != null)
            {
                foreach (var permissionId in selectedPermissions)
                {
                    var rolePermission = new Roles_Permissions
                    {
                        RoleId = id,
                        PermissionID = permissionId
                    };
                    _context.Roles_Permissions.Add(rolePermission);
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Role permissions updated successfully!";
            return RedirectToAction(nameof(ManageRoles));
        }
    }
}
