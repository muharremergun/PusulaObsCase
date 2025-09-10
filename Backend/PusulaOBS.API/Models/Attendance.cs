namespace PusulaOBS.API.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public string? Note { get; set; } // Öğretmen notu (devamsızlık sebebi vb.)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

    public enum AttendanceStatus
    {
        Present = 0,    // Mevcut
        Absent = 1,     // Devamsız
        Excused = 2,    // Mazeretli
        Late = 3        // Geç geldi
    }
}
