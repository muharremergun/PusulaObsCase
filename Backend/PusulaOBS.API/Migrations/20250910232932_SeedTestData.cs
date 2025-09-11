using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PusulaOBS.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "BirthDate", "CreatedAt", "Email", "FirstName", "IdentityNumber", "IsActive", "LastName", "Password", "PhoneNumber", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Admin Adresi, İstanbul", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@test.com", "Admin", "11111111111", true, "User", "$2a$11$5xpNfM9CIfwbYiplhDzN5OE/WXqnwpcAw5vJkj.K5V2Yon9ifRi/q", "05550000001", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Öğretmen Adresi, Ankara", new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "teacher@test.com", "Ahmet", "22222222222", true, "Öğretmen", "$2a$11$7jyOrGrFZigDba.kJIjPlOHQ.zmzM3MuVTmnxvybPYfvP57rukWVK", "05550000002", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Öğretmen Adresi, İzmir", new DateTime(1988, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ayse@test.com", "Ayşe", "33333333333", true, "Öğretmen", "$2a$11$XUcNQBuNXUD/6i1eXjde8e3qAk4Y0/BOu0dKnEeu64gULkh0l3/OO", "05550000003", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "Öğretmen Adresi, Bursa", new DateTime(1982, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mehmet@test.com", "Mehmet", "44444444444", true, "Öğretmen", "$2a$11$eI9jxCwMDBBghwp7IZjp0.dop7SKWL7r2xSA.LLDvln395UbdACCy", "05550000004", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "Öğrenci Adresi, İstanbul", new DateTime(2000, 7, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "student@test.com", "Emre", "55555555555", true, "Öğrenci", "$2a$11$Gze2MLPCQYVhVGfz.622OukOEDYCEmhbOT87xztuXedFF1CcZnuq2", "05550000005", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "Öğrenci Adresi, Ankara", new DateTime(2001, 4, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "zeynep@test.com", "Zeynep", "66666666666", true, "Öğrenci", "$2a$11$Lmwjx9ZcPIQu.JbBuZZxNe/ZMX7Hp4Q5r6IujJRmIH.Wk10f2x6dK", "05550000006", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "Öğrenci Adresi, İzmir", new DateTime(2002, 11, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ali@test.com", "Ali", "77777777777", true, "Öğrenci", "$2a$11$YlRltljWv.InWYcqYkpKq.9Z8RY1up.yRMZjfyiUIpk6ANnqEghVu", "05550000007", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Class", "CreatedAt", "Department", "EnrollmentDate", "IsActive", "StudentNumber", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "4. Sınıf", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bilgisayar Mühendisliği", new DateTime(2020, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "S001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 2, "3. Sınıf", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bilgisayar Mühendisliği", new DateTime(2021, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "S002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6 },
                    { 3, "2. Sınıf", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Matematik", new DateTime(2022, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "S003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7 }
                });

            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "Id", "CreatedAt", "Department", "EmployeeNumber", "HireDate", "IsActive", "Title", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bilgisayar Mühendisliği", "T001", new DateTime(2020, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dr. Öğretim Üyesi", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Matematik", "T002", new DateTime(2019, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dr. Öğretim Üyesi", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Fizik", "T003", new DateTime(2018, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), true, "Prof. Dr.", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4 }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CourseCode", "CourseName", "CreatedAt", "Credits", "Department", "Description", "EndDate", "IsActive", "StartDate", "Status", "TeacherId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "BM101", "Programlama Temelleri", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, "Bilgisayar Mühendisliği", "Temel programlama kavramları ve C# dili", new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "BM201", "Veri Yapıları", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Bilgisayar Mühendisliği", "Temel veri yapıları ve algoritmalar", new DateTime(2025, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
