using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Permissions
    {
        [Key]
        public int PermissionID { get; set; }
        public string PermissionName { get; set; }

        // Navigation properties
        public virtual ICollection<Roles_Permissions> RolePermissions { get; set; }

        public Permissions()
        {
            RolePermissions = new HashSet<Roles_Permissions>();
        }
    }
}
