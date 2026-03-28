using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public int RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("RoleId")]
        public Role? Role { get; set; }

        public ICollection<Course>? LecturedCourses { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<Submission>? Submissions { get; set; }
        public ICollection<CourseMaterial>? UploadedMaterials { get; set; }
        public ICollection<Grade>? GradedSubmissions { get; set; }
        
        [InverseProperty("Sender")]
        public ICollection<Message>? SentMessages { get; set; }
        
        [InverseProperty("Receiver")]
        public ICollection<Message>? ReceivedMessages { get; set; }
    }
}
