using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Models.DTOs
{
    public class AttendanceCreateRequest
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int CourseId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public int Status { get; set; } // AttendanceStatus enum değeri
        
        public string? Note { get; set; }
    }

    public class AttendanceUpdateRequest
    {
        [Required]
        public int Status { get; set; } // AttendanceStatus enum değeri
        
        public string? Note { get; set; }
    }

    public class AttendanceResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public int Status { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
    }
}
