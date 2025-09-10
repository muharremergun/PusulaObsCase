using PusulaOBS.API.Models;

namespace PusulaOBS.API.Services
{
    public interface IDataService
    {
        // User operations
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetAllUsersAsync();
        Task<User> CreateUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);

        // Student operations
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetStudentByUserIdAsync(int userId);
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student> CreateStudentAsync(Student student);
        Task<Student> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);

        // Teacher operations
        Task<Teacher?> GetTeacherByIdAsync(int id);
        Task<Teacher?> GetTeacherByUserIdAsync(int userId);
        Task<List<Teacher>> GetAllTeachersAsync();
        Task<Teacher> CreateTeacherAsync(Teacher teacher);
        Task<Teacher> UpdateTeacherAsync(Teacher teacher);
        Task<bool> DeleteTeacherAsync(int id);

        // Course operations
        Task<Course?> GetCourseByIdAsync(int id);
        Task<List<Course>> GetAllCoursesAsync();
        Task<List<Course>> GetCoursesByTeacherIdAsync(int teacherId);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int id);

        // Enrollment operations
        Task<Enrollment?> GetEnrollmentByIdAsync(int id);
        Task<List<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId);
        Task<List<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId);
        Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment);
        Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment);
        Task<bool> DeleteEnrollmentAsync(int id);

        // Attendance operations
        Task<Attendance?> GetAttendanceByIdAsync(int id);
        Task<List<Attendance>> GetAttendancesByStudentIdAsync(int studentId);
        Task<List<Attendance>> GetAttendancesByCourseIdAsync(int courseId);
        Task<Attendance> CreateAttendanceAsync(Attendance attendance);
        Task<Attendance> UpdateAttendanceAsync(Attendance attendance);
        Task<bool> DeleteAttendanceAsync(int id);

        // Additional methods for compatibility
        Task<Course?> GetCourseByCodeAsync(string courseCode);
        Task<Enrollment?> GetEnrollmentByStudentAndCourseAsync(int studentId, int courseId);
        Task<Attendance?> GetAttendanceByStudentCourseAndDateAsync(int studentId, int courseId, DateTime date);
        Task<List<Attendance>> GetAttendancesByStudentAndCourseAsync(int studentId, int courseId);
    }
}
