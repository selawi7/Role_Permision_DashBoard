using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Users_Roles
    {
        [Key]
        public int Id { get; set; }
        public int UserID { get; set; }
        public int RoleId { get; set; }

        // Navigation properties
        public virtual Users User { get; set; }
        public virtual Roles Role { get; set; }
    }
}
