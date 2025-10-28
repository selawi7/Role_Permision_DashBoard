using Dashboard.Data;
using Dashboard.Models;

namespace Dashboard.Services
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;

        public DataSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            // Seed Roles
            if (!_context.Roles.Any())
            {
                var roles = new List<Roles>
                {
                    new Roles { RoleName = "Admin" },
                    new Roles { RoleName = "Manager" },
                    new Roles { RoleName = "Receptionist" },
                    new Roles { RoleName = "Housekeeper" },
                    new Roles { RoleName = "Guest" }
                };

                _context.Roles.AddRange(roles);
                await _context.SaveChangesAsync();
            }

            // Seed Permissions
            if (!_context.Permissions.Any())
            {
                var permissions = new List<Permissions>
                {
                    // User Management
                    new Permissions { PermissionName = "View Users" },
                    new Permissions { PermissionName = "Create Users" },
                    new Permissions { PermissionName = "Edit Users" },
                    new Permissions { PermissionName = "Delete Users" },

                    // Role Management
                    new Permissions { PermissionName = "View Roles" },
                    new Permissions { PermissionName = "Create Roles" },
                    new Permissions { PermissionName = "Edit Roles" },
                    new Permissions { PermissionName = "Delete Roles" },



                    // System
                    new Permissions { PermissionName = "System Settings" },
                    new Permissions { PermissionName = "Manage Permissions" }
                };

                _context.Permissions.AddRange(permissions);
                await _context.SaveChangesAsync();
            }

            // Seed Role-Permission relationships
            if (!_context.Roles_Permissions.Any())
            {
                var adminRole = _context.Roles.First(r => r.RoleName == "Admin");
                var managerRole = _context.Roles.First(r => r.RoleName == "Manager");
                var receptionistRole = _context.Roles.First(r => r.RoleName == "Receptionist");
                var housekeeperRole = _context.Roles.First(r => r.RoleName == "Housekeeper");

                var allPermissions = _context.Permissions.ToList();

                // Admin gets all permissions
                var adminRolePermissions = allPermissions.Select(p => new Roles_Permissions
                {
                    RoleId = adminRole.RoleId,
                    PermissionID = p.PermissionID
                }).ToList();

                // Manager gets most permissions except user/role management
                var managerPermissions = allPermissions.Where(p => 
                    !p.PermissionName.Contains("Users") && 
                    !p.PermissionName.Contains("Roles") && 
                    !p.PermissionName.Contains("System") &&
                    !p.PermissionName.Contains("Manage Permissions")).ToList();

                var managerRolePermissions = managerPermissions.Select(p => new Roles_Permissions
                {
                    RoleId = managerRole.RoleId,
                    PermissionID = p.PermissionID
                }).ToList();

                // Receptionist gets basic permissions
                var receptionistPermissions = allPermissions.Where(p => 
                    p.PermissionName.Contains("View") && 
                    !p.PermissionName.Contains("Users") && 
                    !p.PermissionName.Contains("Roles")).ToList();

                var receptionistRolePermissions = receptionistPermissions.Select(p => new Roles_Permissions
                {
                    RoleId = receptionistRole.RoleId,
                    PermissionID = p.PermissionID
                }).ToList();

                // Housekeeper gets basic view permissions
                var housekeeperPermissions = allPermissions.Where(p => 
                    p.PermissionName.Contains("View") && 
                    !p.PermissionName.Contains("Users") && 
                    !p.PermissionName.Contains("Roles")).ToList();

                var housekeeperRolePermissions = housekeeperPermissions.Select(p => new Roles_Permissions
                {
                    RoleId = housekeeperRole.RoleId,
                    PermissionID = p.PermissionID
                }).ToList();

                _context.Roles_Permissions.AddRange(adminRolePermissions);
                _context.Roles_Permissions.AddRange(managerRolePermissions);
                _context.Roles_Permissions.AddRange(receptionistRolePermissions);
                _context.Roles_Permissions.AddRange(housekeeperRolePermissions);

                await _context.SaveChangesAsync();
            }

            // Create default admin user
            if (!_context.Users.Any())
            {
                var adminUser = new Users
                {
                    Name = "Admin User",
                    Email = "admin@motel.com",
                    Password = "admin123", // In production, hash this password
                    PhoneNumber = "123-456-7890"
                };

                _context.Users.Add(adminUser);
                await _context.SaveChangesAsync();

                // Assign admin role to admin user
                var adminRole = _context.Roles.First(r => r.RoleName == "Admin");
                var adminUserRole = new Users_Roles
                {
                    UserID = adminUser.UserID,
                    RoleId = adminRole.RoleId
                };

                _context.Users_Roles.Add(adminUserRole);
                await _context.SaveChangesAsync();
            }
        }
    }
}
