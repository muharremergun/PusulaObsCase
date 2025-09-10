using Microsoft.AspNetCore.Mvc;
using PusulaOBS.API.Models;
using PusulaOBS.API.Models.DTOs;
using PusulaOBS.API.Services;
using System.ComponentModel.DataAnnotations;

namespace PusulaOBS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly IDataService _dataService;

        public CoursesController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _dataService.GetAllCoursesAsync();
            var result = courses.Select(c => new
            {
                id = c.Id,
                courseCode = c.CourseCode,
                courseName = c.CourseName,
                description = c.Description,
                teacherName = c.Teacher?.User != null ? $"{c.Teacher.User.FirstName} {c.Teacher.User.LastName}" : "Bilinmiyor",
                credit = c.Credits,
                department = c.Department,
                status = c.Status.ToString(),
                startDate = c.StartDate,
                endDate = c.EndDate,
                studentCount = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Active)
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var result = new
            {
                id = course.Id,
                courseCode = course.CourseCode,
                courseName = course.CourseName,
                description = course.Description,
                teacher = new
                {
                    id = course.Teacher.Id,
                    name = $"{course.Teacher.User.FirstName} {course.Teacher.User.LastName}",
                    title = course.Teacher.Title,
                    department = course.Teacher.Department
                },
                credit = course.Credits,
                department = course.Department,
                status = course.Status.ToString(),
                startDate = course.StartDate,
                endDate = course.EndDate,
                createdAt = course.CreatedAt,
                enrollments = course.Enrollments.Select(e => new
                {
                    id = e.Id,
                    studentName = $"{e.Student.User.FirstName} {e.Student.User.LastName}",
                    studentNumber = e.Student.StudentNumber,
                    status = e.Status.ToString(),
                    enrollmentDate = e.EnrollmentDate,
                    comment = e.Comment,
                    grade = e.Grade
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] CourseCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Ders kodu kontrolü
            if (await _dataService.GetCourseByCodeAsync(request.CourseCode) != null)
                return BadRequest(new { message = "Bu ders kodu zaten kullanılıyor" });

            // Öğretmen kontrolü
            var teacher = await _dataService.GetTeacherByIdAsync(request.TeacherId);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            var course = new Course
            {
                CourseCode = request.CourseCode,
                CourseName = request.CourseName,
                Description = request.Description,
                TeacherId = request.TeacherId,
                Credits = request.Credits,
                Department = request.Department,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = CourseStatus.NotStarted
            };

            var createdCourse = await _dataService.CreateCourseAsync(course);

            return CreatedAtAction(nameof(GetCourse), new { id = createdCourse.Id }, new
            {
                message = "Ders başarıyla oluşturuldu",
                course = new
                {
                    id = createdCourse.Id,
                    courseCode = createdCourse.CourseCode,
                    courseName = createdCourse.CourseName,
                    teacherName = $"{teacher.User.FirstName} {teacher.User.LastName}"
                }
            });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateCourseStatus(int id, [FromBody] CourseStatusUpdateRequest request)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            course.Status = request.Status;
            await _dataService.UpdateCourseAsync(course);

            return Ok(new { message = "Ders durumu başarıyla güncellendi", status = (int)course.Status });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            // Ders kodu kontrolü (kendisi hariç)
            var existingCourse = await _dataService.GetCourseByCodeAsync(request.CourseCode);
            if (existingCourse != null && existingCourse.Id != course.Id)
                return BadRequest(new { message = "Bu ders kodu zaten kullanılıyor" });

            // Öğretmen kontrolü
            var teacher = await _dataService.GetTeacherByIdAsync(request.TeacherId);
            if (teacher == null || !teacher.IsActive)
                return NotFound(new { message = "Öğretmen bulunamadı" });

            course.CourseCode = request.CourseCode;
            course.CourseName = request.CourseName;
            course.Description = request.Description;
            course.TeacherId = request.TeacherId;
            course.Credits = request.Credits;
            course.Department = request.Department;
            course.StartDate = request.StartDate;
            course.EndDate = request.EndDate;

            await _dataService.UpdateCourseAsync(course);
            return Ok(new { message = "Ders başarıyla güncellendi" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            await _dataService.DeleteCourseAsync(id);
            return Ok(new { message = "Ders başarıyla silindi" });
        }

        [HttpPost("{id}/enroll")]
        public async Task<IActionResult> EnrollStudent(int id, [FromBody] EnrollmentRequest request)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var student = await _dataService.GetStudentByIdAsync(request.StudentId);
            if (student == null || !student.IsActive)
                return NotFound(new { message = "Öğrenci bulunamadı" });

            // Zaten kayıtlı mı kontrolü
            var existingEnrollment = await _dataService.GetEnrollmentByStudentAndCourseAsync(request.StudentId, id);
            if (existingEnrollment != null)
            {
                // Eğer enrollment varsa ve durumu Dropped ise, Active yap
                if (existingEnrollment.Status == EnrollmentStatus.Dropped)
                {
                    existingEnrollment.Status = EnrollmentStatus.Active;
                    existingEnrollment.EnrollmentDate = DateTime.Now; // Yeni kayıt tarihi
                    await _dataService.UpdateEnrollmentAsync(existingEnrollment);
                    
                    return Ok(new
                    {
                        message = "Öğrenci tekrar derse kaydedildi",
                        enrollment = new
                        {
                            id = existingEnrollment.Id,
                            studentName = $"{student.User.FirstName} {student.User.LastName}",
                            courseName = course.CourseName
                        }
                    });
                }
                else
                {
                    return BadRequest(new { message = "Öğrenci zaten bu derse kayıtlı" });
                }
            }

            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = id,
                Status = EnrollmentStatus.Active
            };

            var createdEnrollment = await _dataService.CreateEnrollmentAsync(enrollment);

            return Ok(new
            {
                message = "Öğrenci başarıyla derse kaydedildi",
                enrollment = new
                {
                    id = createdEnrollment.Id,
                    studentName = $"{student.User.FirstName} {student.User.LastName}",
                    courseName = course.CourseName
                }
            });
        }

        [HttpDelete("{id}/enroll/{enrollmentId}")]
        public async Task<IActionResult> RemoveStudentFromCourse(int id, int enrollmentId)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var enrollment = await _dataService.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null || enrollment.CourseId != id)
                return NotFound(new { message = "Kayıt bulunamadı" });

            enrollment.Status = EnrollmentStatus.Dropped;
            await _dataService.UpdateEnrollmentAsync(enrollment);

            return Ok(new { message = "Öğrenci dersten çıkarıldı" });
        }

        [HttpPut("{id}/students/{enrollmentId}/comment")]
        public async Task<IActionResult> CommentStudent(int id, int enrollmentId, [FromBody] StudentCommentRequest request)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var enrollment = await _dataService.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null || enrollment.CourseId != id)
                return NotFound(new { message = "Kayıt bulunamadı" });

            enrollment.Comment = request.Comment;
            await _dataService.UpdateEnrollmentAsync(enrollment);

            return Ok(new { message = "Öğrenci yorumu başarıyla güncellendi" });
        }

        [HttpPut("{id}/students/{enrollmentId}/grade")]
        public async Task<IActionResult> GradeStudent(int id, int enrollmentId, [FromBody] StudentGradeRequest request)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var enrollment = await _dataService.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null || enrollment.CourseId != id)
                return NotFound(new { message = "Kayıt bulunamadı" });

            enrollment.Grade = request.Grade;
            if (!string.IsNullOrEmpty(request.Comment))
            {
                enrollment.Comment = request.Comment;
            }
            await _dataService.UpdateEnrollmentAsync(enrollment);

            return Ok(new 
            { 
                message = "Öğrenci notu başarıyla güncellendi",
                grade = request.Grade,
                comment = request.Comment
            });
        }

        [HttpGet("{id}/students")]
        public async Task<IActionResult> GetCourseStudents(int id)
        {
            var course = await _dataService.GetCourseByIdAsync(id);
            if (course == null || !course.IsActive)
                return NotFound(new { message = "Ders bulunamadı" });

            var enrollments = await _dataService.GetEnrollmentsByCourseIdAsync(id);
            var activeEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.Active);
            var result = activeEnrollments.Select(e => new
            {
                id = e.StudentId,
                studentId = e.StudentId,
                enrollmentId = e.Id,
                courseId = id,
                firstName = e.Student.User.FirstName,
                lastName = e.Student.User.LastName,
                studentName = $"{e.Student.User.FirstName} {e.Student.User.LastName}",
                studentNumber = e.Student.StudentNumber,
                department = e.Student.Department,
                @class = e.Student.Class,
                status = e.Status.ToString(),
                enrollmentDate = e.EnrollmentDate,
                comment = e.Comment,
                grade = e.Grade,
                email = e.Student.User.Email,
                phoneNumber = e.Student.User.PhoneNumber
            }).ToList();

            return Ok(result);
        }
    }

    public class CourseStatusUpdateRequest
    {
        [Required]
        public CourseStatus Status { get; set; }
    }


    public class StudentCommentRequest
    {
        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }

    public class StudentGradeRequest
    {
        [Required]
        [Range(0, 100)]
        public int Grade { get; set; }
        
        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}
