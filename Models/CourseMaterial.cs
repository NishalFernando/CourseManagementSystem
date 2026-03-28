using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UCMS.Models
{
    public class CourseMaterial
    {
        [Key]
        public int MaterialId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string FilePath { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.Now;

        [Required]
        public int UploadedBy { get; set; }

        // Navigation properties
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        [ForeignKey("UploadedBy")]
        public User? Uploader { get; set; }
    }
}
