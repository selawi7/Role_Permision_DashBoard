using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Roles_Permissions
    {
        [Key]
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int PermissionID { get; set; }

        // Navigation properties
        public virtual Roles Role { get; set; }
        public virtual Permissions Permission { get; set; }
    }
}
