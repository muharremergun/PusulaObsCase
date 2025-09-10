using Microsoft.AspNetCore.Mvc;
using PusulaOBS.API.Models;
using PusulaOBS.API.Models.DTOs;
using PusulaOBS.API.Services;

namespace PusulaOBS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IDataService _dataService;

        public AttendanceController(IDataService dataService)
        {
            _dataService = dataService;
        }

        // Öğretmen: Ders için devamsızlık kaydı oluştur
        [HttpPost]
        public async Task<IActionResult> CreateAttendance([FromBody] AttendanceCreateRequest request)
        {
            try
            {
                // Öğrenci ve ders kontrolü
                var student = await _dataService.GetStudentByIdAsync(request.StudentId);
                var course = await _dataService.GetCourseByIdAsync(request.CourseId);
                
                if (student == null || !student.IsActive)
                    return NotFound(new { message = "Öğrenci bulunamadı" });
                
                if (course == null || !course.IsActive)
                    return NotFound(new { message = "Ders bulunamadı" });

                // Aynı tarih için zaten kayıt var mı kontrol et
                var existingAttendance = await _dataService.GetAttendanceByStudentCourseAndDateAsync(
                    request.StudentId, request.CourseId, request.Date);
                
                if (existingAttendance != null)
                    return BadRequest(new { message = "Bu tarih için zaten devamsızlık kaydı mevcut" });

                var attendance = new Attendance
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    Date = request.Date,
                    Status = (AttendanceStatus)request.Status,
                    Note = request.Note
                };

                var createdAttendance = await _dataService.CreateAttendanceAsync(attendance);
                
                var response = new AttendanceResponse
                {
                    Id = createdAttendance.Id,
                    StudentId = createdAttendance.StudentId,
                    CourseId = createdAttendance.CourseId,
                    Date = createdAttendance.Date,
                    Status = (int)createdAttendance.Status,
                    Note = createdAttendance.Note,
                    CreatedAt = createdAttendance.CreatedAt,
                    StudentName = $"{createdAttendance.Student?.User?.FirstName} {createdAttendance.Student?.User?.LastName}",
                    CourseName = createdAttendance.Course?.CourseName ?? ""
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık kaydı oluşturulurken hata oluştu", error = ex.Message });
            }
        }

        // Öğretmen: Devamsızlık kaydını güncelle
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, [FromBody] AttendanceUpdateRequest request)
        {
            try
            {
                var attendance = await _dataService.GetAttendanceByIdAsync(id);
                if (attendance == null)
                    return NotFound(new { message = "Devamsızlık kaydı bulunamadı" });

                attendance.Status = (AttendanceStatus)request.Status;
                attendance.Note = request.Note;
                await _dataService.UpdateAttendanceAsync(attendance);

                var response = new AttendanceResponse
                {
                    Id = attendance.Id,
                    StudentId = attendance.StudentId,
                    CourseId = attendance.CourseId,
                    Date = attendance.Date,
                    Status = (int)attendance.Status,
                    Note = attendance.Note,
                    CreatedAt = attendance.CreatedAt,
                    StudentName = $"{attendance.Student?.User?.FirstName} {attendance.Student?.User?.LastName}",
                    CourseName = attendance.Course?.CourseName ?? ""
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık kaydı güncellenirken hata oluştu", error = ex.Message });
            }
        }

        // Öğretmen: Ders için tüm devamsızlık kayıtlarını getir
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseAttendances(int courseId)
        {
            try
            {
                var course = await _dataService.GetCourseByIdAsync(courseId);
                if (course == null || !course.IsActive)
                    return NotFound(new { message = "Ders bulunamadı" });

                var attendances = await _dataService.GetAttendancesByCourseIdAsync(courseId);
                var response = attendances.Select(a => new AttendanceResponse
                {
                    Id = a.Id,
                    StudentId = a.StudentId,
                    CourseId = a.CourseId,
                    Date = a.Date,
                    Status = (int)a.Status,
                    Note = a.Note,
                    CreatedAt = a.CreatedAt,
                    StudentName = $"{a.Student?.User?.FirstName} {a.Student?.User?.LastName}",
                    CourseName = a.Course?.CourseName ?? "",
                    CourseCode = a.Course?.CourseCode ?? ""
                }).OrderByDescending(a => a.Date).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık kayıtları yüklenirken hata oluştu", error = ex.Message });
            }
        }

        // Öğrenci: Kendi devamsızlık kayıtlarını getir
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentAttendances(int studentId)
        {
            try
            {
                var student = await _dataService.GetStudentByIdAsync(studentId);
                if (student == null || !student.IsActive)
                    return NotFound(new { message = "Öğrenci bulunamadı" });

                var attendances = await _dataService.GetAttendancesByStudentIdAsync(studentId);
                var response = attendances.Select(a => new AttendanceResponse
                {
                    Id = a.Id,
                    StudentId = a.StudentId,
                    CourseId = a.CourseId,
                    Date = a.Date,
                    Status = (int)a.Status,
                    Note = a.Note,
                    CreatedAt = a.CreatedAt,
                    StudentName = $"{a.Student?.User?.FirstName} {a.Student?.User?.LastName}",
                    CourseName = a.Course?.CourseName ?? "",
                    CourseCode = a.Course?.CourseCode ?? ""
                }).OrderByDescending(a => a.Date).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık kayıtları yüklenirken hata oluştu", error = ex.Message });
            }
        }

        // Devamsızlık kaydını sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            try
            {
                var success = await _dataService.DeleteAttendanceAsync(id);
                if (!success)
                    return NotFound(new { message = "Devamsızlık kaydı bulunamadı" });

                return Ok(new { message = "Devamsızlık kaydı başarıyla silindi" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık kaydı silinirken hata oluştu", error = ex.Message });
            }
        }

        // Devamsızlık istatistikleri
        [HttpGet("stats/student/{studentId}/course/{courseId}")]
        public async Task<IActionResult> GetAttendanceStats(int studentId, int courseId)
        {
            try
            {
                var attendances = await _dataService.GetAttendancesByStudentAndCourseAsync(studentId, courseId);
                
                var totalDays = attendances.Count;
                var presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
                var absentDays = attendances.Count(a => a.Status == AttendanceStatus.Absent);
                var excusedDays = attendances.Count(a => a.Status == AttendanceStatus.Excused);
                var lateDays = attendances.Count(a => a.Status == AttendanceStatus.Late);
                
                var attendanceRate = totalDays > 0 ? (double)(presentDays + excusedDays) / totalDays * 100 : 0;

                var stats = new
                {
                    totalDays,
                    presentDays,
                    absentDays,
                    excusedDays,
                    lateDays,
                    attendanceRate = Math.Round(attendanceRate, 2)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Devamsızlık istatistikleri yüklenirken hata oluştu", error = ex.Message });
            }
        }
    }
}
