namespace PusulaOBS.API.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TeacherId { get; set; }
        public int Credits { get; set; }
        public string Department { get; set; } = string.Empty;
        public CourseStatus Status { get; set; } = CourseStatus.NotStarted;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public Teacher Teacher { get; set; } = null!;
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }

    public enum CourseStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3
    }
}
