using Microsoft.AspNetCore.Mvc;
using PusulaOBS.API.Models;
using PusulaOBS.API.Models.DTOs;
using PusulaOBS.API.Services;
using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly IDataService _dataService;
        private readonly IPasswordService _passwordService;

        public TeachersController(IDataService dataService, IPasswordService passwordService)
        {
            _dataService = dataService;
            _passwordService = passwordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _dataService.GetAllTeachersAsync();
            var result = teachers.Select(t => new
            {
                id = t.Id,
                employeeNumber = t.EmployeeNumber,
                firstName = t.User?.FirstName ?? "Bilinmiyor",
                lastName = t.User?.LastName ?? "Bilinmiyor",
                email = t.User?.Email ?? "Bilinmiyor",
                phoneNumber = t.User?.PhoneNumber ?? "Bilinmiyor",
                department = t.Department,
                title = t.Title,
                hireDate = t.HireDate
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacher(int id)
        {
            var teacher = await _dataService.GetTeacherByIdAsync(id);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            var result = new
            {
                id = teacher.Id,
                employeeNumber = teacher.EmployeeNumber,
                firstName = teacher.User.FirstName,
                lastName = teacher.User.LastName,
                email = teacher.User.Email,
                phoneNumber = teacher.User.PhoneNumber,
                identityNumber = teacher.User.IdentityNumber,
                birthDate = teacher.User.BirthDate,
                address = teacher.User.Address,
                department = teacher.Department,
                title = teacher.Title,
                hireDate = teacher.HireDate,
                courses = teacher.Courses.Select(c => new
                {
                    id = c.Id,
                    courseName = c.CourseName,
                    courseCode = c.CourseCode,
                    status = c.Status.ToString(),
                    credit = c.Credits
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeacher([FromBody] TeacherCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Email kontrolü
            if (await _dataService.GetUserByEmailAsync(request.Email) != null)
                return BadRequest(new { message = "Bu email adresi zaten kullanılıyor" });

            // Otomatik bilgiler
            var uniqueId = DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 11);
            var employeeNumber = $"EMP{DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 6)}";

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = "05550000000",
                IdentityNumber = uniqueId,
                BirthDate = new DateTime(1980, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Address = "Adres bilgisi",
                Password = _passwordService.HashPassword(request.Password),
                Role = UserRole.Teacher
            };

            var createdUser = await _dataService.CreateUserAsync(user);

            var teacher = new Teacher
            {
                UserId = createdUser.Id,
                EmployeeNumber = employeeNumber,
                Department = "Bilgisayar Mühendisliği",
                Title = "Öğretim Görevlisi"
            };

            var createdTeacher = await _dataService.CreateTeacherAsync(teacher);

            return CreatedAtAction(nameof(GetTeacher), new { id = createdTeacher.Id }, new
            {
                message = "Öğretmen başarıyla oluşturuldu",
                teacher = new
                {
                    id = createdTeacher.Id,
                    employeeNumber = createdTeacher.EmployeeNumber,
                    firstName = createdUser.FirstName,
                    lastName = createdUser.LastName,
                    email = createdUser.Email
                }
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeacher(int id, [FromBody] TeacherUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var teacher = await _dataService.GetTeacherByIdAsync(id);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            var user = teacher.User;

            // Email kontrolü (kendisi hariç)
            var existingUser = await _dataService.GetUserByEmailAsync(request.Email);
            if (existingUser != null && existingUser.Id != user.Id)
                return BadRequest(new { message = "Bu email adresi zaten kullanılıyor" });

            // Güncelle
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;

            teacher.Department = request.Department;
            teacher.Title = request.Title;

            await _dataService.UpdateUserAsync(user);
            await _dataService.UpdateTeacherAsync(teacher);

            return Ok(new { message = "Öğretmen başarıyla güncellendi" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _dataService.GetTeacherByIdAsync(id);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            bool deleted = await _dataService.DeleteTeacherAsync(id);
            if (deleted)
            {
                return Ok(new { message = "Öğretmen başarıyla silindi" });
            }
            else
            {
                return BadRequest(new { message = "Öğretmen silinirken hata oluştu" });
            }
        }

        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetTeacherCourses(int id)
        {
            var teacher = await _dataService.GetTeacherByIdAsync(id);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            var courses = await _dataService.GetCoursesByTeacherIdAsync(id);
            var result = courses.Select(c => new
            {
                id = c.Id,
                courseName = c.CourseName,
                courseCode = c.CourseCode,
                description = c.Description,
                credit = c.Credits,
                department = c.Department,
                status = (int)c.Status,
                startDate = c.StartDate,
                endDate = c.EndDate,
                teacherName = $"{c.Teacher?.User?.FirstName} {c.Teacher?.User?.LastName}",
                enrollmentCount = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Active)
            }).ToList();

            return Ok(result);
        }
    }

    public class TeacherUpdateRequest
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
        public string Title { get; set; } = string.Empty;
    }
}
