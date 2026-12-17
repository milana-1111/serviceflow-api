using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Masters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    MasterId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appointments_Masters_MasterId",
                        column: x => x.MasterId,
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appointments_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Email", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, "ivan@mail.ru", "Иван Петров", "+79000000001" },
                    { 2, "anna@mail.ru", "Анна Смирнова", "+79000000002" },
                    { 3, "sergey@mail.ru", "Сергей Кузнецов", "+79000000003" },
                    { 4, "maria@mail.ru", "Мария Иванова", "+79000000004" },
                    { 5, "dmitry@mail.ru", "Дмитрий Соколов", "+79000000005" }
                });

            migrationBuilder.InsertData(
                table: "Masters",
                columns: new[] { "Id", "FullName", "Specialization" },
                values: new object[,]
                {
                    { 1, "Алексей Орлов", "Барбер" },
                    { 2, "Елена Волкова", "Парикмахер-стилист" },
                    { 3, "Никита Зайцев", "Барбер" },
                    { 4, "Ольга Морозова", "Колорист" },
                    { 5, "Павел Лебедев", "Универсал" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "DurationMinutes", "Price", "Title" },
                values: new object[,]
                {
                    { 1, 45, 1500m, "Мужская стрижка" },
                    { 2, 90, 3000m, "Женская стрижка" },
                    { 3, 120, 5000m, "Окрашивание" },
                    { 4, 30, 1000m, "Борода" },
                    { 5, 40, 1200m, "Укладка" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "ClientId", "MasterId", "ServiceId", "StartTime", "Status" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Planned" },
                    { 2, 2, 2, 2, new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc), "Planned" },
                    { 3, 3, 3, 4, new DateTime(2026, 12, 19, 14, 0, 0, 0, DateTimeKind.Utc), "Planned" },
                    { 4, 4, 4, 3, new DateTime(2026, 12, 19, 16, 0, 0, 0, DateTimeKind.Utc), "Planned" },
                    { 5, 5, 5, 5, new DateTime(2026, 12, 20, 11, 0, 0, 0, DateTimeKind.Utc), "Completed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClientId",
                table: "Appointments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MasterId",
                table: "Appointments",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ServiceId",
                table: "Appointments",
                column: "ServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Masters");

            migrationBuilder.DropTable(
                name: "Services");
        }
    }
}
