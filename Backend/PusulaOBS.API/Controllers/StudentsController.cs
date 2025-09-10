using Microsoft.AspNetCore.Mvc;
using PusulaOBS.API.Models;
using PusulaOBS.API.Models.DTOs;
using PusulaOBS.API.Services;
using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IDataService _dataService;
        private readonly IPasswordService _passwordService;

        public StudentsController(IDataService dataService, IPasswordService passwordService)
        {
            _dataService = dataService;
            _passwordService = passwordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _dataService.GetAllStudentsAsync();
            var result = students.Select(s => new
            {
                id = s.Id,
                studentNumber = s.StudentNumber,
                firstName = s.User?.FirstName ?? "Bilinmiyor",
                lastName = s.User?.LastName ?? "Bilinmiyor",
                email = s.User?.Email ?? "Bilinmiyor",
                phoneNumber = s.User?.PhoneNumber ?? "Bilinmiyor",
                department = s.Department,
                @class = s.Class,
                enrollmentDate = s.EnrollmentDate
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            var result = new
            {
                id = student.Id,
                studentNumber = student.StudentNumber,
                firstName = student.User.FirstName,
                lastName = student.User.LastName,
                email = student.User.Email,
                phoneNumber = student.User.PhoneNumber,
                identityNumber = student.User.IdentityNumber,
                birthDate = student.User.BirthDate,
                address = student.User.Address,
                department = student.Department,
                @class = student.Class,
                enrollmentDate = student.EnrollmentDate,
                enrollments = student.Enrollments.Select(e => new
                {
                    id = e.Id,
                    courseName = e.Course.CourseName,
                    courseCode = e.Course.CourseCode,
                    status = e.Status.ToString(),
                    comment = e.Comment,
                    grade = e.Grade
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] StudentCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Email kontrolü
            if (await _dataService.GetUserByEmailAsync(request.Email) != null)
                return BadRequest(new { message = "Bu email adresi zaten kullanılıyor" });

            // Otomatik bilgiler
            var uniqueId = DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 11);
            var studentNumber = $"STU{DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 6)}";

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = "05550000000",
                IdentityNumber = uniqueId,
                BirthDate = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Address = "Adres bilgisi",
                Password = _passwordService.HashPassword(request.Password),
                Role = UserRole.Student
            };

            var createdUser = await _dataService.CreateUserAsync(user);

            var student = new Student
            {
                UserId = createdUser.Id,
                StudentNumber = studentNumber,
                Department = "Bilgisayar Mühendisliği",
                Class = "1. Sınıf"
            };

            var createdStudent = await _dataService.CreateStudentAsync(student);

            return CreatedAtAction(nameof(GetStudent), new { id = createdStudent.Id }, new
            {
                message = "Öğrenci başarıyla oluşturuldu",
                student = new
                {
                    id = createdStudent.Id,
                    studentNumber = createdStudent.StudentNumber,
                    firstName = createdUser.FirstName,
                    lastName = createdUser.LastName,
                    email = createdUser.Email
                }
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            var user = student.User;

            // Email kontrolü (kendisi hariç)
            var existingUser = await _dataService.GetUserByEmailAsync(request.Email);
            if (existingUser != null && existingUser.Id != user.Id)
                return BadRequest(new { message = "Bu email adresi zaten kullanılıyor" });

            // Güncelle
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;

            student.Department = request.Department;
            student.Class = request.Class;

            await _dataService.UpdateUserAsync(user);
            await _dataService.UpdateStudentAsync(student);

            return Ok(new { message = "Öğrenci başarıyla güncellendi" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            bool deleted = await _dataService.DeleteStudentAsync(id);
            if (deleted)
            {
                return Ok(new { message = "Öğrenci başarıyla silindi" });
            }
            else
            {
                return BadRequest(new { message = "Öğrenci silinirken hata oluştu" });
            }
        }

        [HttpGet("{id}/enrollments")]
        public async Task<IActionResult> GetStudentEnrollments(int id)
        {
            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            var enrollments = await _dataService.GetEnrollmentsByStudentIdAsync(id);
            var result = enrollments.Select(e => new
            {
                id = e.Id,
                courseName = e.Course.CourseName,
                courseCode = e.Course.CourseCode,
                teacherName = $"{e.Course.Teacher.User.FirstName} {e.Course.Teacher.User.LastName}",
                status = e.Status.ToString(),
                enrollmentDate = e.EnrollmentDate,
                comment = e.Comment,
                grade = e.Grade
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetStudentProfile(int id)
        {
            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            var user = student.User;
            if (user == null)
                return NotFound(new { message = "Kullanıcı bilgileri bulunamadı" });

            var result = new
            {
                id = student.Id,
                studentNumber = student.StudentNumber,
                firstName = user.FirstName,
                lastName = user.LastName,
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                identityNumber = user.IdentityNumber,
                birthDate = user.BirthDate,
                address = user.Address,
                department = student.Department,
                @class = student.Class,
                enrollmentDate = student.EnrollmentDate
            };

            return Ok(result);
        }

        [HttpGet("{id}/grades")]
        public async Task<IActionResult> GetStudentGrades(int id)
        {
            var student = await _dataService.GetStudentByIdAsync(id);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            var enrollments = await _dataService.GetEnrollmentsByStudentIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();

            var result = activeEnrollments.Select(e => {
                var course = e.Course;
                var teacher = course?.Teacher;
                var teacherUser = teacher?.User;

                return new
                {
                    enrollmentId = e.Id,
                    courseId = e.CourseId,
                    courseCode = course?.CourseCode ?? "Bilinmiyor",
                    courseName = course?.CourseName ?? "Bilinmiyor",
                    teacherName = teacherUser != null ? $"{teacherUser.FirstName} {teacherUser.LastName}" : "Bilinmiyor",
                    credit = course?.Credits ?? 0,
                    department = course?.Department ?? "Bilinmiyor",
                    status = course != null ? (int)course.Status : 0,
                    enrollmentDate = e.EnrollmentDate,
                    grade = e.Grade,
                    comment = e.Comment,
                    hasGrade = e.Grade.HasValue
                };
            }).ToList();

            return Ok(result);
        }
    }

    public class StudentUpdateRequest
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Class { get; set; } = string.Empty;
    }
}
