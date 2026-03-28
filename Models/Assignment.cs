using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public int MaxMarks { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        // Navigation properties
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public ICollection<Submission>? Submissions { get; set; }
    }
}
