using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        // Navigation properties
        public virtual ICollection<Users_Roles> UserRoles { get; set; }

        public Users()
        {
            UserRoles = new HashSet<Users_Roles>();
        }
    }
}
