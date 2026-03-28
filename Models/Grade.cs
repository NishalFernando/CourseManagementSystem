using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        [Required]
        public int SubmissionId { get; set; }

        [Required]
        public int Marks { get; set; }

        public string Feedback { get; set; }

        [Required]
        public int GradedBy { get; set; }

        // Navigation properties
        [ForeignKey("SubmissionId")]
        public Submission? Submission { get; set; }

        [ForeignKey("GradedBy")]
        public User? Lecturer { get; set; }
    }
}
