namespace PusulaOBS.API.Models
{
    public class Student
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public User User { get; set; } = null!;
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
