using Microsoft.EntityFrameworkCore;
using PusulaOBS.API.Models;

namespace PusulaOBS.API.Data
{
    public class PusulaDbContext : DbContext
    {
        public PusulaDbContext(DbContextOptions<PusulaDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.IdentityNumber).IsRequired().HasMaxLength(11);
                entity.Property(e => e.Role).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.IdentityNumber).IsUnique();
            });

            // Student entity configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.StudentNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Class).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasIndex(e => e.StudentNumber).IsUnique();

                entity.HasOne(e => e.User)
                    .WithOne()
                    .HasForeignKey<Student>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Teacher entity configuration
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Title).HasMaxLength(100);
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasIndex(e => e.EmployeeNumber).IsUnique();

                entity.HasOne(e => e.User)
                    .WithOne()
                    .HasForeignKey<Teacher>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Course entity configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.CourseName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CourseCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Credits).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasIndex(e => e.CourseCode).IsUnique();

                entity.HasOne(e => e.Teacher)
                    .WithMany(t => t.Courses)
                    .HasForeignKey(e => e.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Enrollment entity configuration
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.EnrollmentDate).IsRequired();
                entity.Property(e => e.Comment).HasMaxLength(500);
                entity.Property(e => e.Grade).HasColumnType("decimal(5,2)");
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            });

            // Attendance entity configuration
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Note).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Attendances)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Attendances)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            
            // Admin user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@test.com",
                    Password = "$2a$11$oT6H3LUpAlPVQnvmMM5JTO72YrRNbAiJrdX3z/X9NPxet4J2xHTZu",
                    PhoneNumber = "05550000001",
                    IdentityNumber = "11111111111",
                    BirthDate = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Admin Adresi, İstanbul",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Teacher users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 2,
                    FirstName = "Ahmet",
                    LastName = "Öğretmen",
                    Email = "teacher@test.com",
                    Password = "$2a$11$NvCl1JGkAXKjipqedi6WQOUOHwaS7gv9IF6nqNp4fJH9lM86A6y6S",
                    PhoneNumber = "05550000002",
                    IdentityNumber = "22222222222",
                    BirthDate = new DateTime(1985, 5, 15, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğretmen Adresi, Ankara",
                    Role = UserRole.Teacher,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new User
                {
                    Id = 3,
                    FirstName = "Ayşe",
                    LastName = "Öğretmen",
                    Email = "ayse@test.com",
                    Password = "$2a$11$LD7xMBfilYynMPILsZEOHuaRcyKDmVww2gJUhBiUzWnBRDaQsWiqC",
                    PhoneNumber = "05550000003",
                    IdentityNumber = "33333333333",
                    BirthDate = new DateTime(1988, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğretmen Adresi, İzmir",
                    Role = UserRole.Teacher,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new User
                {
                    Id = 4,
                    FirstName = "Mehmet",
                    LastName = "Öğretmen",
                    Email = "mehmet@test.com",
                    Password = "$2a$11$oEsmoAnthBBK3uV8atDXxOKEupraMn5j1iaN6dzUmB4BZZw40Md9m",
                    PhoneNumber = "05550000004",
                    IdentityNumber = "44444444444",
                    BirthDate = new DateTime(1982, 12, 10, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğretmen Adresi, Bursa",
                    Role = UserRole.Teacher,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Student users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 5,
                    FirstName = "Emre",
                    LastName = "Öğrenci",
                    Email = "student@test.com",
                    Password = "$2a$11$pwT8fIleeb321pG9LquXi.vM0bNKg38fxyfbS4m1a.B3THbG1x5km",
                    PhoneNumber = "05550000005",
                    IdentityNumber = "55555555555",
                    BirthDate = new DateTime(2000, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğrenci Adresi, İstanbul",
                    Role = UserRole.Student,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new User
                {
                    Id = 6,
                    FirstName = "Zeynep",
                    LastName = "Öğrenci",
                    Email = "zeynep@test.com",
                    Password = "$2a$11$GWmjGPrlVjYtc0sHn6KiBeX8CUVqkuYJd82I8qtDbdIuB/nEpajUG",
                    PhoneNumber = "05550000006",
                    IdentityNumber = "66666666666",
                    BirthDate = new DateTime(2001, 7, 22, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğrenci Adresi, Ankara",
                    Role = UserRole.Student,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new User
                {
                    Id = 7,
                    FirstName = "Ali",
                    LastName = "Öğrenci",
                    Email = "ali@test.com",
                    Password = "$2a$11$1WTzuDZKGpPcBjjIrk5FeeTz4d3Zbr25kRJJlyvKO7vEuSO3lzAJa",
                    PhoneNumber = "05550000007",
                    IdentityNumber = "77777777777",
                    BirthDate = new DateTime(1999, 11, 8, 0, 0, 0, DateTimeKind.Utc),
                    Address = "Öğrenci Adresi, İzmir",
                    Role = UserRole.Student,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Teachers
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher
                {
                    Id = 1,
                    UserId = 2,
                    EmployeeNumber = "T001",
                    Department = "Bilgisayar Mühendisliği",
                    Title = "Dr. Öğretim Üyesi",
                    HireDate = new DateTime(2020, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Teacher
                {
                    Id = 2,
                    UserId = 3,
                    EmployeeNumber = "T002",
                    Department = "Matematik",
                    Title = "Dr. Öğretim Üyesi",
                    HireDate = new DateTime(2019, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Teacher
                {
                    Id = 3,
                    UserId = 4,
                    EmployeeNumber = "T003",
                    Department = "Fizik",
                    Title = "Prof. Dr.",
                    HireDate = new DateTime(2018, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    UserId = 5,
                    StudentNumber = "S001",
                    Department = "Bilgisayar Mühendisliği",
                    Class = "4. Sınıf",
                    EnrollmentDate = new DateTime(2020, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Student
                {
                    Id = 2,
                    UserId = 6,
                    StudentNumber = "S002",
                    Department = "Bilgisayar Mühendisliği",
                    Class = "3. Sınıf",
                    EnrollmentDate = new DateTime(2021, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Student
                {
                    Id = 3,
                    UserId = 7,
                    StudentNumber = "S003",
                    Department = "Matematik",
                    Class = "2. Sınıf",
                    EnrollmentDate = new DateTime(2022, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Courses
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    CourseName = "Programlama Temelleri",
                    CourseCode = "BM101",
                    Description = "Temel programlama kavramları ve C# dili",
                    Credits = 4,
                    TeacherId = 1,
                    StartDate = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2024, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                    Status = CourseStatus.InProgress,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Course
                {
                    Id = 2,
                    CourseName = "Veri Yapıları",
                    CourseCode = "BM201",
                    Description = "Temel veri yapıları ve algoritmalar",
                    Credits = 3,
                    TeacherId = 1,
                    StartDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2025, 5, 31, 0, 0, 0, DateTimeKind.Utc),
                    Status = CourseStatus.NotStarted,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Enrollments - Öğrencileri derslere kaydet
            modelBuilder.Entity<Enrollment>().HasData(
                // Programlama Temelleri dersine kayıtlı öğrenciler
                new Enrollment
                {
                    Id = 1,
                    StudentId = 1, // Emre
                    CourseId = 1,  // Programlama Temelleri
                    EnrollmentDate = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = EnrollmentStatus.Active,
                    Grade = 85,
                    Comment = "Çok başarılı bir öğrenci. Kodlama konusunda yetenekli.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Enrollment
                {
                    Id = 2,
                    StudentId = 2, // Zeynep
                    CourseId = 1,  // Programlama Temelleri
                    EnrollmentDate = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = EnrollmentStatus.Active,
                    Grade = 92,
                    Comment = "Mükemmel performans. Ödevleri zamanında teslim ediyor.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Enrollment
                {
                    Id = 3,
                    StudentId = 3, // Ali
                    CourseId = 1,  // Programlama Temelleri
                    EnrollmentDate = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = EnrollmentStatus.Active,
                    Grade = 78,
                    Comment = "İyi çalışıyor ama daha fazla pratik yapması gerekiyor.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // Attendance - Devamsızlık kayıtları
            modelBuilder.Entity<Attendance>().HasData(
                // Emre'nin devamsızlık kayıtları
                new Attendance
                {
                    Id = 1,
                    StudentId = 1, // Emre
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 2,
                    StudentId = 1, // Emre
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 22, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Late,
                    Note = "10 dakika geç geldi",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 3,
                    StudentId = 1, // Emre
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 29, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },

                // Zeynep'in devamsızlık kayıtları
                new Attendance
                {
                    Id = 4,
                    StudentId = 2, // Zeynep
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 5,
                    StudentId = 2, // Zeynep
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 22, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 6,
                    StudentId = 2, // Zeynep
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 29, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Excused,
                    Note = "Hastalık nedeniyle mazeretli",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },

                // Ali'nin devamsızlık kayıtları
                new Attendance
                {
                    Id = 7,
                    StudentId = 3, // Ali
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 8,
                    StudentId = 3, // Ali
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 22, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Absent,
                    Note = "Devamsız",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Attendance
                {
                    Id = 9,
                    StudentId = 3, // Ali
                    CourseId = 1,  // Programlama Temelleri
                    Date = new DateTime(2024, 9, 29, 0, 0, 0, DateTimeKind.Utc),
                    Status = AttendanceStatus.Present,
                    Note = "Derse katıldı",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );
        }
    }
}
