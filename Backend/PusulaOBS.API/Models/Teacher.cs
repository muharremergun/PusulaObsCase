namespace PusulaOBS.API.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EmployeeNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty; // Prof. Dr., Doç. Dr., Dr., Öğr. Gör. vb.
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public User User { get; set; } = null!;
        public List<Course> Courses { get; set; } = new List<Course>();
    }
}
