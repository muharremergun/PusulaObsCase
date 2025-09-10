using Microsoft.AspNetCore.Mvc;
using PusulaOBS.API.Models;
using PusulaOBS.API.Models.DTOs;
using PusulaOBS.API.Services;

namespace PusulaOBS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IDataService _dataService;
        private readonly IPasswordService _passwordService;

        public AuthController(IDataService dataService, IPasswordService passwordService)
        {
            _dataService = dataService;
            _passwordService = passwordService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _dataService.GetUserByEmailAsync(request.Email);
            if (user == null || !_passwordService.VerifyPassword(request.Password, user.Password))
                return Unauthorized(new { message = "Geçersiz email veya şifre" });

            if (!user.IsActive)
                return Unauthorized(new { message = "Hesap aktif değil" });

            // Get the actual entity ID based on role
            int entityId = user.Id;
            if (user.Role == UserRole.Teacher)
            {
                var teacher = await _dataService.GetTeacherByUserIdAsync(user.Id);
                if (teacher != null) entityId = teacher.Id;
            }
            else if (user.Role == UserRole.Student)
            {
                var student = await _dataService.GetStudentByUserIdAsync(user.Id);
                if (student != null) entityId = student.Id;
            }

            return Ok(new
            {
                message = "Giriş başarılı",
                user = new
                {
                    id = entityId,
                    userId = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    email = user.Email,
                    role = user.Role.ToString()
                }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Email kontrolü
            if (await _dataService.GetUserByEmailAsync(request.Email) != null)
                return BadRequest(new { message = "Bu email adresi zaten kullanılıyor" });

            // Rol kontrolü
            if (request.Role != "Student" && request.Role != "Teacher")
                return BadRequest(new { message = "Geçersiz rol. Sadece 'Student' veya 'Teacher' seçebilirsiniz" });

            // Otomatik bilgiler
            var uniqueId = DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 11);
            var userRole = request.Role == "Student" ? UserRole.Student : UserRole.Teacher;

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
                Role = userRole
            };

            var createdUser = await _dataService.CreateUserAsync(user);

            // Rol bazında ek tablo oluşturma
            if (userRole == UserRole.Student)
            {
                var studentNumber = $"STU{DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 6)}";
                var student = new Student
                {
                    UserId = createdUser.Id,
                    StudentNumber = studentNumber,
                    Department = "Bilgisayar Mühendisliği",
                    Class = "1. Sınıf"
                };
                await _dataService.CreateStudentAsync(student);
            }
            else if (userRole == UserRole.Teacher)
            {
                var employeeNumber = $"EMP{DateTime.Now.Ticks.ToString().Substring(DateTime.Now.Ticks.ToString().Length - 6)}";
                var teacher = new Teacher
                {
                    UserId = createdUser.Id,
                    EmployeeNumber = employeeNumber,
                    Department = "Bilgisayar Mühendisliği",
                    Title = "Öğretim Görevlisi"
                };
                await _dataService.CreateTeacherAsync(teacher);
            }

            return Ok(new
            {
                message = "Kayıt başarıyla tamamlandı",
                user = new
                {
                    id = createdUser.Id,
                    firstName = createdUser.FirstName,
                    lastName = createdUser.LastName,
                    email = createdUser.Email,
                    role = createdUser.Role.ToString()
                }
            });
        }
    }
}