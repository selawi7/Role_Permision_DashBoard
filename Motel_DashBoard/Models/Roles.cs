using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Roles
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        // Navigation properties
        public virtual ICollection<Users_Roles> UserRoles { get; set; }
        public virtual ICollection<Roles_Permissions> RolePermissions { get; set; }

        public Roles()
        {
            UserRoles = new HashSet<Users_Roles>();
            RolePermissions = new HashSet<Roles_Permissions>();
        }
    }
}
