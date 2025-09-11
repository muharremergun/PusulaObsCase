using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PusulaOBS.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Department",
                value: "");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Department",
                value: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$oT6H3LUpAlPVQnvmMM5JTO72YrRNbAiJrdX3z/X9NPxet4J2xHTZu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$NvCl1JGkAXKjipqedi6WQOUOHwaS7gv9IF6nqNp4fJH9lM86A6y6S");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$LD7xMBfilYynMPILsZEOHuaRcyKDmVww2gJUhBiUzWnBRDaQsWiqC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(1982, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$oEsmoAnthBBK3uV8atDXxOKEupraMn5j1iaN6dzUmB4BZZw40Md9m" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(2000, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$pwT8fIleeb321pG9LquXi.vM0bNKg38fxyfbS4m1a.B3THbG1x5km" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(2001, 7, 22, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$GWmjGPrlVjYtc0sHn6KiBeX8CUVqkuYJd82I8qtDbdIuB/nEpajUG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(1999, 11, 8, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$1WTzuDZKGpPcBjjIrk5FeeTz4d3Zbr25kRJJlyvKO7vEuSO3lzAJa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Department",
                value: "Bilgisayar Mühendisliği");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Department",
                value: "Bilgisayar Mühendisliği");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$5xpNfM9CIfwbYiplhDzN5OE/WXqnwpcAw5vJkj.K5V2Yon9ifRi/q");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$7jyOrGrFZigDba.kJIjPlOHQ.zmzM3MuVTmnxvybPYfvP57rukWVK");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$XUcNQBuNXUD/6i1eXjde8e3qAk4Y0/BOu0dKnEeu64gULkh0l3/OO");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(1982, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$eI9jxCwMDBBghwp7IZjp0.dop7SKWL7r2xSA.LLDvln395UbdACCy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(2000, 7, 12, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$Gze2MLPCQYVhVGfz.622OukOEDYCEmhbOT87xztuXedFF1CcZnuq2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(2001, 4, 8, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$Lmwjx9ZcPIQu.JbBuZZxNe/ZMX7Hp4Q5r6IujJRmIH.Wk10f2x6dK" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BirthDate", "Password" },
                values: new object[] { new DateTime(2002, 11, 25, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$YlRltljWv.InWYcqYkpKq.9Z8RY1up.yRMZjfyiUIpk6ANnqEghVu" });
        }
    }
}
