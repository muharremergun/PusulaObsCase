using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Models.DTOs
{
    public class EnrollmentRequest
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int CourseId { get; set; }
    }

    public class StudentCommentRequest
    {
        [Required]
        public int EnrollmentId { get; set; }
        
        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;
        
        [Range(0, 100)]
        public decimal? Grade { get; set; }
    }
}
