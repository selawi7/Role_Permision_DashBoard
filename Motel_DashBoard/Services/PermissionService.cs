using Dashboard.Data;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Services
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(int userId, string permissionName);
        Task<List<string>> GetUserPermissionsAsync(int userId);
        Task<List<string>> GetUserRolesAsync(int userId);
        Task<bool> IsInRoleAsync(int userId, string roleName);
    }

    public class PermissionService : IPermissionService
    {
        private readonly ApplicationDbContext _context;

        public PermissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasPermissionAsync(int userId, string permissionName)
        {
            var userPermissions = await _context.Users
                .Where(u => u.UserID == userId)
                .SelectMany(u => u.UserRoles)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.PermissionName)
                .ToListAsync();

            return userPermissions.Contains(permissionName);
        }

        public async Task<List<string>> GetUserPermissionsAsync(int userId)
        {
            return await _context.Users
                .Where(u => u.UserID == userId)
                .SelectMany(u => u.UserRoles)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.PermissionName)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<string>> GetUserRolesAsync(int userId)
        {
            return await _context.Users
                .Where(u => u.UserID == userId)
                .SelectMany(u => u.UserRoles)
                .Select(ur => ur.Role.RoleName)
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> IsInRoleAsync(int userId, string roleName)
        {
            return await _context.Users
                .Where(u => u.UserID == userId)
                .SelectMany(u => u.UserRoles)
                .AnyAsync(ur => ur.Role.RoleName == roleName);
        }
    }
}
