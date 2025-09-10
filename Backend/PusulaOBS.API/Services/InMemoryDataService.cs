/*
using PusulaOBS.API.Models;

namespace PusulaOBS.API.Services
{
    public class InMemoryDataService
    {
        private static readonly List<User> _users = new();
        private static readonly List<Student> _students = new();
        private static readonly List<Teacher> _teachers = new();
        private static readonly List<Course> _courses = new();
        private static readonly List<Enrollment> _enrollments = new();
        private static readonly List<Attendance> _attendances = new();
        
        private static int _nextUserId = 1;
        private static int _nextStudentId = 1;
        private static int _nextTeacherId = 1;
        private static int _nextCourseId = 1;
        private static int _nextEnrollmentId = 1;
        private static int _nextAttendanceId = 1;

        static InMemoryDataService()
        {
            SeedData();
        }

        // Users
        public List<User> Users => _users;
        public User? GetUserById(int id) => _users.FirstOrDefault(u => u.Id == id);
        public User? GetUserByEmail(string email) => _users.FirstOrDefault(u => u.Email == email);
        public User AddUser(User user)
        {
            user.Id = _nextUserId++;
            _users.Add(user);
            return user;
        }

        // Students
        public List<Student> Students => _students;
        public Student? GetStudentById(int id) => _students.FirstOrDefault(s => s.Id == id);
        public Student? GetStudentByUserId(int userId) => _students.FirstOrDefault(s => s.UserId == userId);
        public Student? GetStudentByStudentNumber(string studentNumber) => _students.FirstOrDefault(s => s.StudentNumber == studentNumber);
        public Student AddStudent(Student student)
        {
            student.Id = _nextStudentId++;
            // Set navigation property
            student.User = _users.FirstOrDefault(u => u.Id == student.UserId);
            _students.Add(student);
            return student;
        }

        // Teachers
        public List<Teacher> Teachers => _teachers;
        public Teacher? GetTeacherById(int id) => _teachers.FirstOrDefault(t => t.Id == id);
        public Teacher? GetTeacherByUserId(int userId) => _teachers.FirstOrDefault(t => t.UserId == userId);
        public Teacher? GetTeacherByEmployeeNumber(string employeeNumber) => _teachers.FirstOrDefault(t => t.EmployeeNumber == employeeNumber);
        public Teacher AddTeacher(Teacher teacher)
        {
            teacher.Id = _nextTeacherId++;
            // Set navigation property
            teacher.User = _users.FirstOrDefault(u => u.Id == teacher.UserId);
            _teachers.Add(teacher);
            return teacher;
        }

        // Courses
        public List<Course> Courses => _courses;
        public Course? GetCourseById(int id) => _courses.FirstOrDefault(c => c.Id == id);
        public Course? GetCourseByCode(string courseCode) => _courses.FirstOrDefault(c => c.CourseCode == courseCode);
        public List<Course> GetCoursesByTeacherId(int teacherId)
        {
            var courses = _courses.Where(c => c.TeacherId == teacherId).ToList();
            // Set navigation properties
            foreach (var course in courses)
            {
                course.Teacher = _teachers.FirstOrDefault(t => t.Id == course.TeacherId);
                if (course.Teacher != null)
                {
                    course.Teacher.User = _users.FirstOrDefault(u => u.Id == course.Teacher.UserId);
                }
                course.Enrollments = _enrollments.Where(e => e.CourseId == course.Id).ToList();
            }
            return courses;
        }
        public Course AddCourse(Course course)
        {
            course.Id = _nextCourseId++;
            // Set navigation property
            course.Teacher = _teachers.FirstOrDefault(t => t.Id == course.TeacherId);
            _courses.Add(course);
            return course;
        }

        // Enrollments
        public List<Enrollment> Enrollments => _enrollments;
        public Enrollment? GetEnrollmentById(int id) => _enrollments.FirstOrDefault(e => e.Id == id);
        public List<Enrollment> GetEnrollmentsByStudentId(int studentId) => _enrollments.Where(e => e.StudentId == studentId).ToList();
        public List<Enrollment> GetEnrollmentsByCourseId(int courseId) => _enrollments.Where(e => e.CourseId == courseId).ToList();
        public Enrollment? GetEnrollmentByStudentAndCourse(int studentId, int courseId) => 
            _enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);
        public Enrollment AddEnrollment(Enrollment enrollment)
        {
            enrollment.Id = _nextEnrollmentId++;
            // Set navigation properties
            enrollment.Student = _students.FirstOrDefault(s => s.Id == enrollment.StudentId);
            enrollment.Course = _courses.FirstOrDefault(c => c.Id == enrollment.CourseId);
            _enrollments.Add(enrollment);
            return enrollment;
        }

        // Attendance
        public List<Attendance> Attendances => _attendances;
        public Attendance? GetAttendanceById(int id) => _attendances.FirstOrDefault(a => a.Id == id);
        public List<Attendance> GetAttendancesByStudentId(int studentId)
        {
            var attendances = _attendances.Where(a => a.StudentId == studentId).ToList();
            // Set navigation properties
            foreach (var attendance in attendances)
            {
                attendance.Student = _students.FirstOrDefault(s => s.Id == attendance.StudentId);
                attendance.Course = _courses.FirstOrDefault(c => c.Id == attendance.CourseId);
            }
            return attendances;
        }
        public List<Attendance> GetAttendancesByCourseId(int courseId)
        {
            var attendances = _attendances.Where(a => a.CourseId == courseId).ToList();
            // Set navigation properties
            foreach (var attendance in attendances)
            {
                attendance.Student = _students.FirstOrDefault(s => s.Id == attendance.StudentId);
                attendance.Course = _courses.FirstOrDefault(c => c.Id == attendance.CourseId);
            }
            return attendances;
        }
        public List<Attendance> GetAttendancesByStudentAndCourse(int studentId, int courseId) => 
            _attendances.Where(a => a.StudentId == studentId && a.CourseId == courseId).ToList();
        public Attendance? GetAttendanceByStudentCourseAndDate(int studentId, int courseId, DateTime date) => 
            _attendances.FirstOrDefault(a => a.StudentId == studentId && a.CourseId == courseId && a.Date.Date == date.Date);
        public Attendance AddAttendance(Attendance attendance)
        {
            attendance.Id = _nextAttendanceId++;
            // Set navigation properties
            attendance.Student = _students.FirstOrDefault(s => s.Id == attendance.StudentId);
            attendance.Course = _courses.FirstOrDefault(c => c.Id == attendance.CourseId);
            _attendances.Add(attendance);
            return attendance;
        }
        public bool UpdateAttendance(int id, AttendanceStatus status, string? note = null)
        {
            var attendance = _attendances.FirstOrDefault(a => a.Id == id);
            if (attendance == null) return false;
            
            attendance.Status = status;
            attendance.Note = note;
            return true;
        }
        public bool DeleteAttendance(int id)
        {
            var attendance = _attendances.FirstOrDefault(a => a.Id == id);
            if (attendance == null) return false;
            
            _attendances.Remove(attendance);
            return true;
        }

        private static void SeedData()
        {
            // Admin User
            var adminUser = new User
            {
                Id = _nextUserId++,
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@test.com",
                PhoneNumber = "05550000001",
                IdentityNumber = "11111111111",
                BirthDate = new DateTime(1980, 1, 1),
                Address = "Admin Adresi",
                Password = "123456",
                Role = UserRole.Admin
            };
            _users.Add(adminUser);

            // Teacher Users (3 adet)
            var teacher1User = new User
            {
                Id = _nextUserId++,
                FirstName = "Ahmet",
                LastName = "Öğretmen",
                Email = "ahmet@test.com",
                PhoneNumber = "05550000002",
                IdentityNumber = "22222222222",
                BirthDate = new DateTime(1975, 5, 15),
                Address = "Öğretmen Adresi",
                Password = "123456",
                Role = UserRole.Teacher
            };
            _users.Add(teacher1User);

            var teacher1 = new Teacher
            {
                Id = _nextTeacherId++,
                UserId = teacher1User.Id,
                EmployeeNumber = "EMP001",
                Department = "Bilgisayar Mühendisliği",
                Title = "Prof. Dr.",
                User = teacher1User
            };
            _teachers.Add(teacher1);

            var teacher2User = new User
            {
                Id = _nextUserId++,
                FirstName = "Mehmet",
                LastName = "Yılmaz",
                Email = "mehmet@test.com",
                PhoneNumber = "05550000004",
                IdentityNumber = "44444444444",
                BirthDate = new DateTime(1980, 3, 10),
                Address = "Öğretmen Adresi 2",
                Password = "123456",
                Role = UserRole.Teacher
            };
            _users.Add(teacher2User);

            var teacher2 = new Teacher
            {
                Id = _nextTeacherId++,
                UserId = teacher2User.Id,
                EmployeeNumber = "EMP002",
                Department = "Bilgisayar Mühendisliği",
                Title = "Doç. Dr.",
                User = teacher2User
            };
            _teachers.Add(teacher2);

            var teacher3User = new User
            {
                Id = _nextUserId++,
                FirstName = "Fatma",
                LastName = "Demir",
                Email = "fatma@test.com",
                PhoneNumber = "05550000005",
                IdentityNumber = "55555555555",
                BirthDate = new DateTime(1985, 7, 20),
                Address = "Öğretmen Adresi 3",
                Password = "123456",
                Role = UserRole.Teacher
            };
            _users.Add(teacher3User);

            var teacher3 = new Teacher
            {
                Id = _nextTeacherId++,
                UserId = teacher3User.Id,
                EmployeeNumber = "EMP003",
                Department = "Bilgisayar Mühendisliği",
                Title = "Dr. Öğr. Üyesi",
                User = teacher3User
            };
            _teachers.Add(teacher3);

            // Student Users (3 adet)
            var student1User = new User
            {
                Id = _nextUserId++,
                FirstName = "Ayşe",
                LastName = "Öğrenci",
                Email = "ayse@test.com",
                PhoneNumber = "05550000003",
                IdentityNumber = "33333333333",
                BirthDate = new DateTime(2000, 8, 22),
                Address = "Öğrenci Adresi",
                Password = "123456",
                Role = UserRole.Student
            };
            _users.Add(student1User);

            var student1 = new Student
            {
                Id = _nextStudentId++,
                UserId = student1User.Id,
                StudentNumber = "STU001",
                Department = "Bilgisayar Mühendisliği",
                Class = "4. Sınıf",
                User = student1User
            };
            _students.Add(student1);

            var student2User = new User
            {
                Id = _nextUserId++,
                FirstName = "Emre",
                LastName = "Çelik",
                Email = "emre@test.com",
                PhoneNumber = "05550000006",
                IdentityNumber = "66666666666",
                BirthDate = new DateTime(2001, 2, 14),
                Address = "Öğrenci Adresi 2",
                Password = "123456",
                Role = UserRole.Student
            };
            _users.Add(student2User);

            var student2 = new Student
            {
                Id = _nextStudentId++,
                UserId = student2User.Id,
                StudentNumber = "STU002",
                Department = "Bilgisayar Mühendisliği",
                Class = "3. Sınıf",
                User = student2User
            };
            _students.Add(student2);

            var student3User = new User
            {
                Id = _nextUserId++,
                FirstName = "Selin",
                LastName = "Arslan",
                Email = "selin@test.com",
                PhoneNumber = "05550000007",
                IdentityNumber = "77777777777",
                BirthDate = new DateTime(2002, 11, 8),
                Address = "Öğrenci Adresi 3",
                Password = "123456",
                Role = UserRole.Student
            };
            _users.Add(student3User);

            var student3 = new Student
            {
                Id = _nextStudentId++,
                UserId = student3User.Id,
                StudentNumber = "STU003",
                Department = "Bilgisayar Mühendisliği",
                Class = "2. Sınıf",
                User = student3User
            };
            _students.Add(student3);

            // Sample Courses (2 adet)
            var course1 = new Course
            {
                Id = _nextCourseId++,
                CourseCode = "BM101",
                CourseName = "Programlama Temelleri",
                Description = "C# programlama dili ile temel programlama kavramları",
                TeacherId = teacher1.Id,
                Credits = 4,
                Department = "Bilgisayar Mühendisliği",
                Status = CourseStatus.InProgress,
                StartDate = DateTime.Now.AddDays(-30),
                EndDate = DateTime.Now.AddDays(60),
                Teacher = teacher1
            };
            _courses.Add(course1);

            var course2 = new Course
            {
                Id = _nextCourseId++,
                CourseCode = "BM102",
                CourseName = "Veri Yapıları",
                Description = "Temel veri yapıları ve algoritmalar",
                TeacherId = teacher2.Id,
                Credits = 3,
                Department = "Bilgisayar Mühendisliği",
                Status = CourseStatus.NotStarted,
                StartDate = DateTime.Now.AddDays(30),
                EndDate = DateTime.Now.AddDays(120),
                Teacher = teacher2
            };
            _courses.Add(course2);

            // Sample Enrollments
            var enrollment1 = new Enrollment
            {
                Id = _nextEnrollmentId++,
                StudentId = student1.Id,
                CourseId = course1.Id,
                Status = EnrollmentStatus.Active,
                Student = student1,
                Course = course1
            };
            _enrollments.Add(enrollment1);

            var enrollment2 = new Enrollment
            {
                Id = _nextEnrollmentId++,
                StudentId = student2.Id,
                CourseId = course1.Id,
                Status = EnrollmentStatus.Active,
                Student = student2,
                Course = course1
            };
            _enrollments.Add(enrollment2);
        }

        // Real Delete Methods
        public bool DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return false;

            // Delete related enrollments
            var enrollments = _enrollments.Where(e => e.StudentId == id).ToList();
            foreach (var enrollment in enrollments)
            {
                _enrollments.Remove(enrollment);
            }

            // Delete user
            var user = _users.FirstOrDefault(u => u.Id == student.UserId);
            if (user != null)
            {
                _users.Remove(user);
            }

            // Delete student
            _students.Remove(student);
            return true;
        }

        public bool DeleteTeacher(int id)
        {
            var teacher = _teachers.FirstOrDefault(t => t.Id == id);
            if (teacher == null) return false;

            // Delete related courses
            var courses = _courses.Where(c => c.TeacherId == id).ToList();
            foreach (var course in courses)
            {
                // Delete enrollments for this course
                var enrollments = _enrollments.Where(e => e.CourseId == course.Id).ToList();
                foreach (var enrollment in enrollments)
                {
                    _enrollments.Remove(enrollment);
                }
                _courses.Remove(course);
            }

            // Delete user
            var user = _users.FirstOrDefault(u => u.Id == teacher.UserId);
            if (user != null)
            {
                _users.Remove(user);
            }

            // Delete teacher
            _teachers.Remove(teacher);
            return true;
        }
    }
}
*/