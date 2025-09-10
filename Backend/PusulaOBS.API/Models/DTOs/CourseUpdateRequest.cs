using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Models.DTOs
{
    public class CourseUpdateRequest
    {
        [Required]
        [StringLength(20)]
        public string CourseCode { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string CourseName { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        [Range(1, 10)]
        public int Credits { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
    }
}
