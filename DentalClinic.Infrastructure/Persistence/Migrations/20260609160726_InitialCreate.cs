using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DentalClinic.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IconUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SettingKey = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SettingValue = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    ConsultationFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctors_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AllergyNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MedicalHistory = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorSchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    SlotDurationMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorTimeOffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorTimeOffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorTimeOffs_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PatientNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentStatusHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OldStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentStatusHistory_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppointmentStatusHistory_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Diagnosis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TreatmentDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DoctorNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    FollowUpDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreatmentRecords_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreatmentRecords_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreatmentRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TransactionCode = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TreatmentRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_TreatmentRecords_TreatmentRecordId",
                        column: x => x.TreatmentRecordId,
                        principalTable: "TreatmentRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicineName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Instruction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Description", "IsActive", "RoomName" },
                values: new object[,]
                {
                    { new Guid("80000000-0000-0000-0000-000000000001"), "Ghế nha tổng quát", true, "Phòng 101" },
                    { new Guid("80000000-0000-0000-0000-000000000002"), "Phòng chỉnh nha", true, "Phòng 102" },
                    { new Guid("80000000-0000-0000-0000-000000000003"), "Chụp phim và tư vấn", true, "Phòng X-Ray" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "DurationMinutes", "IconUrl", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("70000000-0000-0000-0000-000000000001"), "Làm sạch cao răng, mảng bám và tư vấn chăm sóc tại nhà.", 30, "/images/service-cleaning.svg", true, "Cạo vôi và đánh bóng", 350000m },
                    { new Guid("70000000-0000-0000-0000-000000000002"), "Tẩy trắng an toàn với gel chuyên dụng và đèn hỗ trợ.", 60, "/images/service-whitening.svg", true, "Tẩy trắng răng", 1800000m },
                    { new Guid("70000000-0000-0000-0000-000000000003"), "Điều trị viêm tủy, bảo tồn răng thật và phục hồi sau điều trị.", 90, "/images/service-root.svg", true, "Điều trị tủy", 2500000m },
                    { new Guid("70000000-0000-0000-0000-000000000004"), "Khám khớp cắn, chụp phim và lập kế hoạch niềng răng.", 45, "/images/service-braces.svg", true, "Tư vấn chỉnh nha", 500000m }
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "SettingKey", "SettingValue" },
                values: new object[,]
                {
                    { new Guid("b2000000-0000-0000-0000-000000000001"), "ClinicName", "BlueCare Dental Clinic" },
                    { new Guid("b2000000-0000-0000-0000-000000000002"), "ClinicPhone", "1900 1009" },
                    { new Guid("b2000000-0000-0000-0000-000000000003"), "WorkingHours", "Thứ 2 - Thứ 7, 08:00 - 18:00" },
                    { new Guid("b2000000-0000-0000-0000-000000000004"), "DefaultCurrency", "VND" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AvatarUrl", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "PhoneNumber", "Role" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "https://i.pravatar.cc/160?img=12", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "admin@dental.local", "Quản trị hệ thống", true, "AQAAAAIAAYagAAAAEGSvvCjyxYt8+xn6alAhuCnxzg4+nh9vzTFD+u32wQMerYJeiBPrW1QjLwqMfmJWag==", "0900000001", "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "https://i.pravatar.cc/160?img=5", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "reception@dental.local", "Lễ tân Hồng Nhung", true, "AQAAAAIAAYagAAAAENi5nLKiO7S9kVsygLHBvE/H5vVkB4WQIiD6QtPZG1VGSlwMFEuyIR3h2uwE4/hP6g==", "0900000002", "Receptionist" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "https://i.pravatar.cc/160?img=32", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "doctor.anh@dental.local", "BS. Nguyễn Minh Anh", true, "AQAAAAIAAYagAAAAEEVugGYpnh5vuogOHX1IzocrrRjR4pYv7rdN4RdDut9Bnpz6MV/Xz1BQnGvcZvM8Rw==", "0900000003", "Doctor" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "https://i.pravatar.cc/160?img=68", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "doctor.minh@dental.local", "BS. Trần Đức Minh", true, "AQAAAAIAAYagAAAAEIneERuNZys5YTAVQtlTPDuBAgTBXBrn0G4zdIp0GhqQic6xP6m0OsOv3P4mpS7SHA==", "0900000004", "Doctor" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "https://i.pravatar.cc/160?img=47", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "patient.lan@dental.local", "Nguyễn Hoàng Lan", true, "AQAAAAIAAYagAAAAEF8Ebe+TM2cMc93Z9HARYxjeTWsJ6aVuBk94i6nNTAbYjvR5+UvcpYP54hDaS+3oTQ==", "0900000005", "Patient" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "https://i.pravatar.cc/160?img=11", new DateTime(2026, 6, 1, 8, 0, 0, 0, DateTimeKind.Utc), "patient.nam@dental.local", "Phạm Quốc Nam", true, "AQAAAAIAAYagAAAAEGHuv54SNh5chrzjvMQV+uLa/7qy6xhm+VV2qy0FLVYu3c+kKOeLnLOslSu/j/kOBg==", "0900000006", "Patient" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Bio", "ConsultationFee", "IsAvailable", "LicenseNumber", "Specialty", "UserId", "YearsOfExperience" },
                values: new object[,]
                {
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), "10 năm kinh nghiệm điều trị phục hồi và chăm sóc nha chu.", 250000m, true, "VN-DENT-1001", "Nha khoa tổng quát", new Guid("33333333-3333-3333-3333-333333333333"), 10 },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), "Chuyên chỉnh nha trong suốt, niềng răng mắc cài và điều trị khớp cắn.", 350000m, true, "VN-DENT-1002", "Chỉnh nha", new Guid("44444444-4444-4444-4444-444444444444"), 12 }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAt", "IsRead", "Message", "Title", "Type", "UserId" },
                values: new object[,]
                {
                    { new Guid("b1000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 8, 4, 20, 0, 0, DateTimeKind.Utc), false, "Lịch hẹn tư vấn chỉnh nha lúc 14:00 ngày 10/06/2026 đã được xác nhận.", "Lịch hẹn đã xác nhận", "Appointment", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b1000000-0000-0000-0000-000000000002"), new DateTime(2026, 6, 9, 3, 20, 0, 0, DateTimeKind.Utc), true, "Hóa đơn MOCK-PAID-0001 đã thanh toán thành công.", "Hóa đơn đã thanh toán", "Invoice", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("b1000000-0000-0000-0000-000000000003"), new DateTime(2026, 6, 9, 2, 55, 0, 0, DateTimeKind.Utc), false, "Phạm Quốc Nam đang chờ khám lúc 10:00.", "Bệnh nhân đã check-in", "Appointment", new Guid("22222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "AllergyNote", "DateOfBirth", "EmergencyContactName", "EmergencyContactPhone", "Gender", "MedicalHistory", "UserId" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), "Quận 1, TP. Hồ Chí Minh", "Dị ứng nhẹ với penicillin", new DateOnly(1993, 4, 12), "Nguyễn Hoàng Long", "0911222333", "Female", "Viêm lợi tái phát, đã lấy cao răng định kỳ", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"), "Thủ Đức, TP. Hồ Chí Minh", "", new DateOnly(1988, 11, 2), "Phạm Thu Hà", "0988777666", "Male", "Sâu răng hàm số 6", new Guid("66666666-6666-6666-6666-666666666666") }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "CancelReason", "CreatedAt", "DoctorId", "EndTime", "PatientId", "PatientNote", "RoomId", "ServiceId", "StartTime", "Status" },
                values: new object[,]
                {
                    { new Guid("90000000-0000-0000-0000-000000000001"), new DateOnly(2026, 6, 9), null, new DateTime(2026, 6, 6, 3, 20, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(9, 30, 0), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), "Tái khám nha chu", new Guid("80000000-0000-0000-0000-000000000001"), new Guid("70000000-0000-0000-0000-000000000001"), new TimeOnly(9, 0, 0), "Completed" },
                    { new Guid("90000000-0000-0000-0000-000000000002"), new DateOnly(2026, 6, 9), null, new DateTime(2026, 6, 7, 4, 10, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(11, 30, 0), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"), "Đau răng hàm dưới", new Guid("80000000-0000-0000-0000-000000000001"), new Guid("70000000-0000-0000-0000-000000000003"), new TimeOnly(10, 0, 0), "CheckedIn" },
                    { new Guid("90000000-0000-0000-0000-000000000003"), new DateOnly(2026, 6, 10), null, new DateTime(2026, 6, 8, 4, 10, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(14, 45, 0), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), "Tư vấn niềng trong suốt", new Guid("80000000-0000-0000-0000-000000000002"), new Guid("70000000-0000-0000-0000-000000000004"), new TimeOnly(14, 0, 0), "Confirmed" }
                });

            migrationBuilder.InsertData(
                table: "DoctorSchedules",
                columns: new[] { "Id", "DayOfWeek", "DoctorId", "EndTime", "IsActive", "SlotDurationMinutes", "StartTime" },
                values: new object[,]
                {
                    { new Guid("c1000000-0000-0000-0000-000000000001"), "Monday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(17, 0, 0), true, 30, new TimeOnly(8, 0, 0) },
                    { new Guid("c1000000-0000-0000-0000-000000000002"), "Tuesday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(17, 0, 0), true, 30, new TimeOnly(8, 0, 0) },
                    { new Guid("c1000000-0000-0000-0000-000000000003"), "Wednesday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(17, 0, 0), true, 30, new TimeOnly(8, 0, 0) },
                    { new Guid("c1000000-0000-0000-0000-000000000004"), "Thursday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(17, 0, 0), true, 30, new TimeOnly(8, 0, 0) },
                    { new Guid("c1000000-0000-0000-0000-000000000005"), "Friday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new TimeOnly(17, 0, 0), true, 30, new TimeOnly(8, 0, 0) },
                    { new Guid("c2000000-0000-0000-0000-000000000001"), "Monday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(18, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { new Guid("c2000000-0000-0000-0000-000000000002"), "Tuesday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(18, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { new Guid("c2000000-0000-0000-0000-000000000003"), "Wednesday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(18, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { new Guid("c2000000-0000-0000-0000-000000000004"), "Thursday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(18, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { new Guid("c2000000-0000-0000-0000-000000000005"), "Friday", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new TimeOnly(18, 0, 0), true, 30, new TimeOnly(9, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "DoctorTimeOffs",
                columns: new[] { "Id", "DoctorId", "EndDateTime", "Reason", "StartDateTime" },
                values: new object[] { new Guid("d1000000-0000-0000-0000-000000000001"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), new DateTime(2026, 6, 12, 17, 0, 0, 0, DateTimeKind.Unspecified), "Hội thảo chuyên môn", new DateTime(2026, 6, 12, 13, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "AppointmentStatusHistory",
                columns: new[] { "Id", "AppointmentId", "ChangedAt", "ChangedByUserId", "NewStatus", "Note", "OldStatus" },
                values: new object[,]
                {
                    { new Guid("91000000-0000-0000-0000-000000000001"), new Guid("90000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 6, 3, 20, 0, 0, DateTimeKind.Utc), new Guid("55555555-5555-5555-5555-555555555555"), "Pending", "Bệnh nhân tạo lịch", null },
                    { new Guid("91000000-0000-0000-0000-000000000002"), new Guid("90000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 6, 4, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Confirmed", "Xác nhận lịch", "Pending" },
                    { new Guid("91000000-0000-0000-0000-000000000003"), new Guid("90000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 9, 3, 10, 0, 0, DateTimeKind.Utc), new Guid("33333333-3333-3333-3333-333333333333"), "Completed", "Hoàn tất điều trị", "Confirmed" },
                    { new Guid("91000000-0000-0000-0000-000000000004"), new Guid("90000000-0000-0000-0000-000000000002"), new DateTime(2026, 6, 7, 4, 10, 0, 0, DateTimeKind.Utc), new Guid("66666666-6666-6666-6666-666666666666"), "Pending", "Bệnh nhân tạo lịch", null },
                    { new Guid("91000000-0000-0000-0000-000000000005"), new Guid("90000000-0000-0000-0000-000000000002"), new DateTime(2026, 6, 9, 2, 55, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "CheckedIn", "Check-in tại quầy", "Pending" },
                    { new Guid("91000000-0000-0000-0000-000000000006"), new Guid("90000000-0000-0000-0000-000000000003"), new DateTime(2026, 6, 8, 4, 20, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Confirmed", "Đã gọi xác nhận", null }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "Id", "AppointmentId", "CreatedAt", "DiscountAmount", "FinalAmount", "PaidAt", "PatientId", "Status", "TotalAmount" },
                values: new object[] { new Guid("a3000000-0000-0000-0000-000000000001"), new Guid("90000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 9, 3, 12, 0, 0, DateTimeKind.Utc), 50000m, 550000m, new DateTime(2026, 6, 9, 3, 20, 0, 0, DateTimeKind.Utc), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), "Paid", 600000m });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "AppointmentId", "Comment", "CreatedAt", "DoctorId", "PatientId", "Rating" },
                values: new object[] { new Guid("a5000000-0000-0000-0000-000000000001"), new Guid("90000000-0000-0000-0000-000000000001"), "Bác sĩ nhẹ nhàng, giải thích rõ ràng.", new DateTime(2026, 6, 9, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), 5 });

            migrationBuilder.InsertData(
                table: "TreatmentRecords",
                columns: new[] { "Id", "AppointmentId", "CreatedAt", "Diagnosis", "DoctorId", "DoctorNote", "FollowUpDate", "PatientId", "TreatmentDescription" },
                values: new object[] { new Guid("a1000000-0000-0000-0000-000000000001"), new Guid("90000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 9, 3, 5, 0, 0, DateTimeKind.Utc), "Viêm lợi nhẹ, cao răng nhiều vùng hàm dưới", new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), "Tái khám sau 6 tháng hoặc khi chảy máu lợi kéo dài.", new DateOnly(2026, 12, 9), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), "Cạo vôi, đánh bóng, hướng dẫn dùng chỉ nha khoa." });

            migrationBuilder.InsertData(
                table: "InvoiceItems",
                columns: new[] { "Id", "InvoiceId", "ItemName", "Quantity", "TotalPrice", "UnitPrice" },
                values: new object[,]
                {
                    { new Guid("a3100000-0000-0000-0000-000000000001"), new Guid("a3000000-0000-0000-0000-000000000001"), "Cạo vôi và đánh bóng", 1, 350000m, 350000m },
                    { new Guid("a3100000-0000-0000-0000-000000000002"), new Guid("a3000000-0000-0000-0000-000000000001"), "Phí tư vấn bác sĩ", 1, 250000m, 250000m }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "InvoiceId", "PaidAt", "PaymentMethod", "Status", "TransactionCode" },
                values: new object[] { new Guid("a4000000-0000-0000-0000-000000000001"), 550000m, new Guid("a3000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 9, 3, 20, 0, 0, DateTimeKind.Utc), "Card", "Succeeded", "MOCK-PAID-0001" });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "Id", "CreatedAt", "DoctorId", "Note", "PatientId", "TreatmentRecordId" },
                values: new object[] { new Guid("a2000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 9, 3, 8, 0, 0, DateTimeKind.Utc), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), "Dùng sau ăn, ngưng nếu kích ứng.", new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), new Guid("a1000000-0000-0000-0000-000000000001") });

            migrationBuilder.InsertData(
                table: "PrescriptionItems",
                columns: new[] { "Id", "Dosage", "Duration", "Frequency", "Instruction", "MedicineName", "PrescriptionId" },
                values: new object[,]
                {
                    { new Guid("a2100000-0000-0000-0000-000000000001"), "10ml", "7 ngày", "2 lần/ngày", "Không ăn uống trong 30 phút sau khi súc miệng", "Nước súc miệng chlorhexidine", new Guid("a2000000-0000-0000-0000-000000000001") },
                    { new Guid("a2100000-0000-0000-0000-000000000002"), "Lượng nhỏ", "14 ngày", "Buổi tối", "Bôi sau khi chải răng", "Gel giảm ê buốt", new Guid("a2000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId_AppointmentDate_StartTime",
                table: "Appointments",
                columns: new[] { "DoctorId", "AppointmentDate", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_RoomId_AppointmentDate_StartTime",
                table: "Appointments",
                columns: new[] { "RoomId", "AppointmentDate", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ServiceId",
                table: "Appointments",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentStatusHistory_AppointmentId",
                table: "AppointmentStatusHistory",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentStatusHistory_ChangedByUserId",
                table: "AppointmentStatusHistory",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNumber",
                table: "Doctors",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_DoctorId_DayOfWeek_StartTime",
                table: "DoctorSchedules",
                columns: new[] { "DoctorId", "DayOfWeek", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorTimeOffs_DoctorId_StartDateTime_EndDateTime",
                table: "DoctorTimeOffs",
                columns: new[] { "DoctorId", "StartDateTime", "EndDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId",
                table: "InvoiceItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_AppointmentId",
                table: "Invoices",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_PatientId",
                table: "Invoices",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_IsRead",
                table: "Notifications",
                columns: new[] { "UserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_UserId",
                table: "Patients",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_InvoiceId",
                table: "Payments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_PrescriptionId",
                table: "PrescriptionItems",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PatientId",
                table: "Prescriptions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_TreatmentRecordId",
                table: "Prescriptions",
                column: "TreatmentRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_AppointmentId",
                table: "Reviews",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_DoctorId",
                table: "Reviews",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_PatientId",
                table: "Reviews",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomName",
                table: "Rooms",
                column: "RoomName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_Name",
                table: "Services",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Settings_SettingKey",
                table: "Settings",
                column: "SettingKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentRecords_AppointmentId",
                table: "TreatmentRecords",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentRecords_DoctorId",
                table: "TreatmentRecords",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentRecords_PatientId",
                table: "TreatmentRecords",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppointmentStatusHistory");

            migrationBuilder.DropTable(
                name: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "DoctorTimeOffs");

            migrationBuilder.DropTable(
                name: "InvoiceItems");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "PrescriptionItems");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "TreatmentRecords");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
