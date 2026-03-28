using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string CourseName { get; set; }

        [Required]
        [StringLength(20)]
        public string CourseCode { get; set; }

        public string Description { get; set; }

        [Required]
        public int Credits { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Required]
        public int MaxStudents { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("LecturerId")]
        public User? Lecturer { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<CourseMaterial>? Materials { get; set; }
        public ICollection<Assignment>? Assignments { get; set; }
    }
}
