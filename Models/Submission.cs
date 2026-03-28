using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionId { get; set; }

        [Required]
        public int AssignmentId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [Required]
        public string FilePath { get; set; }

        // Navigation properties
        [ForeignKey("AssignmentId")]
        public Assignment? Assignment { get; set; }

        [ForeignKey("StudentId")]
        public User? Student { get; set; }

        public Grade? Grade { get; set; }
    }
}
