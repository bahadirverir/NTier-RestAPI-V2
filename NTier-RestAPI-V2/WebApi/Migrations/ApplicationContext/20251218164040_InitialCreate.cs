using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApi.Migrations.ApplicationContext
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FirstName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RegisterDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DepartmentName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailAddress = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    JobID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    JobTitle = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "date", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.JobID);
                    table.ForeignKey(
                        name: "FK_Jobs_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FirstName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Salary = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DepartmentID = table.Column<int>(type: "int", nullable: true),
                    JobID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeID);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Employees_Jobs_JobID",
                        column: x => x.JobID,
                        principalTable: "Jobs",
                        principalColumn: "JobID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Description", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0f81a02b-5914-4cd5-8e8a-c2d8af4b0b8b", null, "Default role for newly registered users", "User", "USER" },
                    { "cd961689-2048-4ab0-a1fe-138f609d9e25", null, "Manager role with elevated permissions", "Manager", "MANAGER" },
                    { "d582517c-fa2b-46b7-8ad0-c12515b71a01", null, "Administrator role with full permissions", "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RegisterDate", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "2c1935c9-7b4a-4b41-864e-15c8d5e204ed", 0, "7ecaf697-b512-408a-a737-04fdf5c16ce5", "admin@test.com", true, "Admin", "User", false, null, "ADMIN@TEST.COM", "ADMIN", "AQAAAAIAAYagAAAAEDewRJr+howckUo/nryafgsCby9TRDW9BASjqfIZL44IQUy5uSDCH51LYg7kjqCnJw==", null, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "b2047d2d-cb05-4f41-9ff4-e3da8287a2c4", false, "admin" },
                    { "3f2945d2-6b12-4c8f-9f33-123abc456def", 0, "09214e4d-e785-41f7-9484-a7fd50e88e02", "manager@test.com", true, "Manager", "User", false, null, "MANAGER@TEST.COM", "MANAGER", "AQAAAAIAAYagAAAAEGuxtM457zdNaCo1IvkSrxl5KpJbCU9VTLjptR0bChDLG3gmLmZXw5vcvV3vmkCF0g==", null, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "37d1e821-7944-4dc3-9b75-1e10a8997647", false, "manager" },
                    { "4a3856e7-7c23-4d9a-8b44-234bcd567ghi", 0, "ac9eed6e-b1fe-4af2-8f50-3a36a210a01c", "user@test.com", true, "Default", "User", false, null, "USER@TEST.COM", "USER", "AQAAAAIAAYagAAAAEEipFMRPBFXAaz9sJ9EkRFRkjtLdhGmAbG2UCkkhtU+JL8C1BoSnoSfVgVtchfBgKw==", null, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "5bf9a446-4eb5-489c-a497-228065463d16", false, "user" }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DepartmentID", "CreatedAt", "DepartmentName", "EmailAddress", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", "it@example.com", "+90 212 111 1111" },
                    { 2, new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "İnsan Kaynakları", "hr@example.com", "+90 212 222 2222" },
                    { 3, new DateTime(2025, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yazılım", "software@example.com", "+90 212 333 3333" },
                    { 4, new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finans", "finance@example.com", "+90 212 444 4444" },
                    { 5, new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pazarlama", "marketing@example.com", "+90 212 555 5555" },
                    { 6, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Satış", "sales@example.com", "+90 212 666 6666" },
                    { 7, new DateTime(2025, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Müşteri Hizmetleri", "customer@example.com", "+90 212 777 7777" },
                    { 8, new DateTime(2025, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lojistik", "logistics@example.com", "+90 212 888 8888" },
                    { 9, new DateTime(2025, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mali İşler", "finance@example.com", "+90 212 999 9999" },
                    { 10, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ar-Ge", "rnd@example.com", "+90 212 101 0101" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "d582517c-fa2b-46b7-8ad0-c12515b71a01", "2c1935c9-7b4a-4b41-864e-15c8d5e204ed" },
                    { "cd961689-2048-4ab0-a1fe-138f609d9e25", "3f2945d2-6b12-4c8f-9f33-123abc456def" },
                    { "0f81a02b-5914-4cd5-8e8a-c2d8af4b0b8b", "4a3856e7-7c23-4d9a-8b44-234bcd567ghi" }
                });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "JobID", "CreatedAt", "DepartmentID", "JobTitle" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Yazılım Mühendisi" },
                    { 2, new DateTime(2025, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Sistem Analisti" },
                    { 3, new DateTime(2025, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "İşe Alım Uzmanı" },
                    { 4, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Finans Uzmanı" },
                    { 5, new DateTime(2025, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Ağ Mühendisi" },
                    { 6, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Pazarlama Müdürü" },
                    { 7, new DateTime(2025, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "Satış Yöneticisi" },
                    { 8, new DateTime(2025, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "Müşteri Hizmetleri" },
                    { 9, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "Lojistik Uzmanı" },
                    { 10, new DateTime(2025, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "Mali İşler Müdürü" },
                    { 11, new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Ar-Ge Yöneticisi" },
                    { 12, new DateTime(2025, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Sistem Yöneticisi" },
                    { 13, new DateTime(2025, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "İç Denetçi" },
                    { 14, new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, "Hukuk Danışmanı" },
                    { 15, new DateTime(2025, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Mobil Yazılım Uzmanı" },
                    { 16, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "Satış Temsilcisi" },
                    { 17, new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Dijital Pazarlama" },
                    { 18, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Teknik Servis" },
                    { 19, new DateTime(2025, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Yazılım Test Uzmanı" },
                    { 20, new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, "Maliye Uzmanı" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeID", "DepartmentID", "Email", "FirstName", "JobID", "LastName", "Salary" },
                values: new object[,]
                {
                    { 1, 3, "bahadir.verir@example.com", "Bahadır", 1, "Verir", 30000m },
                    { 2, 4, "hakan.yildirim@example.com", "Hakan", 4, "Yıldırım", 42000m },
                    { 3, 2, "miyaw.miyawoglu@example.com", "Miyaw", 3, "Miyawoğlu", 47500m },
                    { 4, 3, "burak.bozkurt@example.com", "Burak", 2, "Bozkurt", 28000m },
                    { 5, 3, "furkan.nerse@example.com", "Furkan", 1, "Nerse", 30000m },
                    { 6, 4, "yasin.burma@example.com", "Yasin", 4, "Burma", 35000m },
                    { 7, 1, "baha.saglam@example.com", "Baha", 5, "Sağlam", 27500m },
                    { 8, 1, "emre.aydin@example.com", "Emre", 12, "Aydın", 46000m },
                    { 9, 6, "gokhan.kaya@example.com", "Gökhan", 7, "Kaya", 38000m },
                    { 10, 5, "mehmet.ozturk@example.com", "Mehmet", 6, "Öztürk", 42000m },
                    { 11, 3, "ismail.guven@example.com", "İsmail", 2, "Güven", 39000m },
                    { 12, 10, "ayse.kara@example.com", "Ayşe", 11, "Kara", 52000m },
                    { 13, 9, "zeynep.ekinci@example.com", "Zeynep", 14, "Ekinci", 41000m },
                    { 14, 3, "serdar.turan@example.com", "Serdar", 15, "Turan", 48000m },
                    { 15, 1, "hasan.demir@example.com", "Hasan", 18, "Demir", 37500m },
                    { 16, 6, "seda.koc@example.com", "Seda", 16, "Koç", 34000m },
                    { 17, 7, "deniz.buyuk@example.com", "Deniz", 8, "Büyük", 47000m },
                    { 18, 8, "ali.sahin@example.com", "Ali", 9, "Şahin", 39000m },
                    { 19, 5, "zeynep.can@example.com", "Zeynep", 17, "Can", 47000m },
                    { 20, 4, "omer.gorkem@example.com", "Ömer", 13, "Görkem", 46000m },
                    { 21, 3, "cem.yilmaz@example.com", "Cem", 19, "Yılmaz", 42000m },
                    { 22, 3, "huseyin.topal@example.com", "Hüseyin", 2, "Topal", 43000m },
                    { 23, 1, "ozgur.balkaya@example.com", "Özgür", 5, "Balkaya", 55000m },
                    { 24, 9, "gul.aslan@example.com", "Gül", 20, "Aslan", 46000m },
                    { 25, 5, "burcu.duman@example.com", "Burcu", 6, "Duman", 35000m },
                    { 26, 10, "sefa.sari@example.com", "Sefa", 11, "Sarı", 52000m },
                    { 27, 4, "neslihan.guzel@example.com", "Neslihan", 4, "Güzel", 42000m },
                    { 28, 1, "murat.ozturk@example.com", "Murat", 12, "Öztürk", 46000m },
                    { 29, 2, "emine.celik@example.com", "Emine", 3, "Çelik", 43000m },
                    { 30, 3, "fatma.kocaoglu@example.com", "Fatma", 2, "Kocaoğlu", 48000m },
                    { 31, 6, "bahadir.akdogan@example.com", "Bahadır", 16, "Akdoğan", 44000m },
                    { 32, 7, "mert.ozdemir@example.com", "Mert", 8, "Özdemir", 47000m },
                    { 33, 8, "irem.erdem@example.com", "İrem", 9, "Erdem", 42000m },
                    { 34, 5, "fatih.duran@example.com", "Fatih", 17, "Duran", 50000m },
                    { 35, 9, "busra.aslan@example.com", "Büşra", 14, "Arslan", 46000m },
                    { 36, 3, "hakan.aksu@example.com", "Hakan", 19, "Aksu", 49000m },
                    { 37, 4, "eda.aslan@example.com", "Eda", 13, "Aslan", 42000m },
                    { 38, 10, "selim.kilic@example.com", "Selim", 11, "Kılıç", 43000m },
                    { 39, 1, "cemre.cetin@example.com", "Cemre", 5, "Çetin", 46000m },
                    { 40, 2, "berk.koc@example.com", "Berk", 3, "Koç", 48000m },
                    { 41, 2, "sinem.yalcin@example.com", "Sinem", 3, "Yalçın", 45000m },
                    { 42, 3, "tolga.demirtas@example.com", "Tolga", 1, "Demirtaş", 32000m },
                    { 43, 6, "melis.ozkan@example.com", "Melis", 16, "Özkan", 38000m },
                    { 44, 1, "kerem.akin@example.com", "Kerem", 18, "Akın", 29000m },
                    { 45, 5, "derya.karatas@example.com", "Derya", 17, "Karataş", 47000m },
                    { 46, 10, "baris.erdogan@example.com", "Barış", 11, "Erdoğan", 44000m },
                    { 47, 4, "ebru.acar@example.com", "Ebru", 13, "Acar", 36000m },
                    { 48, 3, "can.uysal@example.com", "Can", 15, "Uysal", 31000m },
                    { 49, 9, "nazli.ozsoy@example.com", "Nazlı", 14, "Özsoy", 42000m },
                    { 50, 3, "firat.sari@example.com", "Fırat", 19, "Sarı", 48000m },
                    { 51, 7, "aylin.guney@example.com", "Aylin", 8, "Güney", 35000m },
                    { 52, 1, "serkan.dogan@example.com", "Serkan", 12, "Doğan", 41000m },
                    { 53, 6, "pelin.kaya@example.com", "Pelin", 7, "Kaya", 47000m },
                    { 54, 4, "murat.sen@example.com", "Murat", 13, "Şen", 45000m },
                    { 55, 2, "elif.cetin@example.com", "Elif", 3, "Çetin", 39000m },
                    { 56, 8, "onur.demir@example.com", "Onur", 9, "Demir", 30000m },
                    { 57, 5, "ilker.yilmaz@example.com", "İlker", 6, "Yılmaz", 50000m },
                    { 58, 10, "selin.ozdemir@example.com", "Selin", 11, "Özdemir", 43000m },
                    { 59, 1, "tuna.kilic@example.com", "Tuna", 18, "Kılıç", 34000m },
                    { 60, 9, "damla.aydin@example.com", "Damla", 20, "Aydın", 46000m },
                    { 61, 3, "eren.yucel@example.com", "Eren", 2, "Yücel", 39000m },
                    { 62, 4, "sude.kara@example.com", "Sude", 13, "Kara", 48000m },
                    { 63, 6, "bora.gunes@example.com", "Bora", 16, "Güneş", 42000m },
                    { 64, 7, "merve.polat@example.com", "Merve", 8, "Polat", 45000m },
                    { 65, 8, "cihan.yildiz@example.com", "Cihan", 9, "Yıldız", 41000m },
                    { 66, 2, "arda.kurt@example.com", "Arda", 5, "Kurt", 37000m },
                    { 67, 7, "dilan.sen@example.com", "Dilan", 12, "Şen", 44000m },
                    { 68, 5, "emir.tas@example.com", "Emir", 9, "Taş", 39000m },
                    { 69, 8, "yasemin.polat@example.com", "Yasemin", 2, "Polat", 41000m },
                    { 70, 1, "kaan.celik@example.com", "Kaan", 17, "Çelik", 48000m },
                    { 71, 6, "eylul.guler@example.com", "Eylül", 3, "Güler", 35000m },
                    { 72, 9, "volkan.sever@example.com", "Volkan", 20, "Sever", 46000m },
                    { 73, 4, "melike.kara@example.com", "Melike", 6, "Kara", 42000m },
                    { 74, 3, "bora.demirtas@example.com", "Bora", 1, "Demirtaş", 43000m },
                    { 75, 2, "selin.er@example.com", "Selin", 7, "Er", 39000m },
                    { 76, 10, "cemal.karaca@example.com", "Cemal", 11, "Karaca", 47000m },
                    { 77, 5, "aysu.donmez@example.com", "Aysu", 8, "Dönmez", 45000m },
                    { 78, 6, "kerim.turan@example.com", "Kerim", 14, "Turan", 38000m },
                    { 79, 7, "hira.ari@example.com", "Hira", 16, "Arı", 42000m },
                    { 80, 3, "tunc.oz@example.com", "Tunç", 19, "Öz", 36000m },
                    { 81, 8, "naz.ercan@example.com", "Naz", 9, "Ercan", 47000m },
                    { 82, 4, "baran.kaya@example.com", "Baran", 13, "Kaya", 43000m },
                    { 83, 1, "derya.yilmaz@example.com", "Derya", 18, "Yılmaz", 40000m },
                    { 84, 9, "feyza.uslu@example.com", "Feyza", 20, "Uslu", 49000m },
                    { 85, 2, "mete.oner@example.com", "Mete", 12, "Öner", 46000m },
                    { 86, 6, "sena.cetin@example.com", "Sena", 16, "Çetin", 37000m },
                    { 87, 5, "ozan.kurtulus@example.com", "Ozan", 5, "Kurtuluş", 45000m },
                    { 88, 3, "ela.sari@example.com", "Ela", 2, "Sarı", 42000m },
                    { 89, 7, "levent.polat@example.com", "Levent", 8, "Polat", 48000m },
                    { 90, 8, "mina.ozkan@example.com", "Mina", 3, "Özkan", 41000m },
                    { 91, 1, "firat.demirci@example.com", "Fırat", 6, "Demirci", 44000m },
                    { 92, 2, "cansu.acar@example.com", "Cansu", 14, "Acar", 39000m },
                    { 93, 10, "yigit.aksoy@example.com", "Yigit", 11, "Aksoy", 47000m },
                    { 94, 4, "ilayda.koc@example.com", "İlayda", 7, "Koç", 43000m },
                    { 95, 3, "serhat.guzel@example.com", "Serhat", 1, "Güzel", 40000m },
                    { 96, 6, "asli.yildirim@example.com", "Aslı", 16, "Yıldırım", 46000m },
                    { 97, 5, "tunahan.eren@example.com", "Tunahan", 9, "Eren", 42000m },
                    { 98, 7, "selma.arslan@example.com", "Selma", 12, "Arslan", 45000m },
                    { 99, 8, "baris.demir@example.com", "Barış", 18, "Demir", 37000m },
                    { 100, 9, "ece.kara@example.com", "Ece", 20, "Kara", 48000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments",
                column: "DepartmentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentID",
                table: "Employees",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_JobID",
                table: "Employees",
                column: "JobID");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_DepartmentID",
                table: "Jobs",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_JobTitle",
                table: "Jobs",
                column: "JobTitle",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
