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

            // Seed data - disabled due to dynamic values
            // SeedData(modelBuilder);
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
                    Email = "admin@pusula.edu.tr",
                    Password = "admin123",
                    PhoneNumber = "555-0001",
                    IdentityNumber = "11111111111",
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
                    Email = "ahmet@pusula.edu.tr",
                    Password = "ahmet123",
                    PhoneNumber = "555-0002",
                    IdentityNumber = "22222222222",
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
                    Email = "ayse@pusula.edu.tr",
                    Password = "ayse123",
                    PhoneNumber = "555-0003",
                    IdentityNumber = "33333333333",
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
                    Email = "mehmet@pusula.edu.tr",
                    Password = "mehmet123",
                    PhoneNumber = "555-0004",
                    IdentityNumber = "44444444444",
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
                    Email = "emre@pusula.edu.tr",
                    Password = "emre123",
                    PhoneNumber = "555-0005",
                    IdentityNumber = "55555555555",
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
                    Email = "zeynep@pusula.edu.tr",
                    Password = "zeynep123",
                    PhoneNumber = "555-0006",
                    IdentityNumber = "66666666666",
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
                    Email = "ali@pusula.edu.tr",
                    Password = "ali123",
                    PhoneNumber = "555-0007",
                    IdentityNumber = "77777777777",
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
                    Status = CourseStatus.NotStarted,
                    IsActive = true,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );
        }
    }
}
