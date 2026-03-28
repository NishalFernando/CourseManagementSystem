using System.ComponentModel.DataAnnotations;

namespace UCMS.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } // Student, Lecturer, Admin

        // Navigation property
        public ICollection<User> Users { get; set; }
    }
}
