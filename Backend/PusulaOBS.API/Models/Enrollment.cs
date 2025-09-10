namespace PusulaOBS.API.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
        public string? Comment { get; set; } // Öğretmen yorumu
        public decimal? Grade { get; set; } // Not (0-100)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

    public enum EnrollmentStatus
    {
        Active = 0,
        Completed = 1,
        Dropped = 2,
        Failed = 3
    }
}
