using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ApiDeEstudiantesAp2.Migrations
{
    /// <inheritdoc />
    public partial class inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estudiantes",
                columns: table => new
                {
                    EstudianteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstudianteNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EstudianteEdad = table.Column<int>(type: "int", nullable: false),
                    EstudianteCarrera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiantes", x => x.EstudianteId);
                });

            migrationBuilder.InsertData(
                table: "Estudiantes",
                columns: new[] { "EstudianteId", "EstudianteCarrera", "EstudianteEdad", "EstudianteNombre", "Fecha" },
                values: new object[,]
                {
                    { 1, "Ingeniería en sistemas y cómputos", 20, "Danielvi", new DateTime(2025, 10, 14, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Ingeniería en sistemas y cómputos", 23, "Esmailin", new DateTime(2025, 10, 14, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Ingeniería en sistemas y cómputos", 21, "Malvin", new DateTime(2025, 10, 14, 10, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estudiantes");
        }
    }
}
