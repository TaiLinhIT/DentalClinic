using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Infrastructure.Persistence;

internal static class DentalClinicSeedData
{
    public static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid ReceptionUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DoctorAnhUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid DoctorMinhUserId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid PatientLanUserId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid PatientNamUserId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    public static readonly Guid PatientLanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    public static readonly Guid PatientNamId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    public static readonly Guid DoctorAnhId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    public static readonly Guid DoctorMinhId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2");

    public static readonly Guid CleaningServiceId = Guid.Parse("70000000-0000-0000-0000-000000000001");
    public static readonly Guid WhiteningServiceId = Guid.Parse("70000000-0000-0000-0000-000000000002");
    public static readonly Guid RootCanalServiceId = Guid.Parse("70000000-0000-0000-0000-000000000003");
    public static readonly Guid BracesServiceId = Guid.Parse("70000000-0000-0000-0000-000000000004");

    public static readonly Guid RoomOneId = Guid.Parse("80000000-0000-0000-0000-000000000001");
    public static readonly Guid RoomTwoId = Guid.Parse("80000000-0000-0000-0000-000000000002");
    public static readonly Guid RoomThreeId = Guid.Parse("80000000-0000-0000-0000-000000000003");

    private static readonly DateTime SeededAt = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedUsers(modelBuilder);
        SeedMasterData(modelBuilder);
        SeedSchedules(modelBuilder);
        SeedAppointments(modelBuilder);
        SeedClinicalAndBilling(modelBuilder);
        SeedNotificationsAndSettings(modelBuilder);
    }

    private static void SeedUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasData(
            new
            {
                Id = AdminUserId,
                FullName = "Quản trị hệ thống",
                Email = "admin@dental.local",
                PhoneNumber = "0900000001",
                PasswordHash = Hash("admin@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=12",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = SeededAt
            },
            new
            {
                Id = ReceptionUserId,
                FullName = "Lễ tân Hồng Nhung",
                Email = "reception@dental.local",
                PhoneNumber = "0900000002",
                PasswordHash = Hash("reception@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=5",
                Role = UserRole.Receptionist,
                IsActive = true,
                CreatedAt = SeededAt
            },
            new
            {
                Id = DoctorAnhUserId,
                FullName = "BS. Nguyễn Minh Anh",
                Email = "doctor.anh@dental.local",
                PhoneNumber = "0900000003",
                PasswordHash = Hash("doctor.anh@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=32",
                Role = UserRole.Doctor,
                IsActive = true,
                CreatedAt = SeededAt
            },
            new
            {
                Id = DoctorMinhUserId,
                FullName = "BS. Trần Đức Minh",
                Email = "doctor.minh@dental.local",
                PhoneNumber = "0900000004",
                PasswordHash = Hash("doctor.minh@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=68",
                Role = UserRole.Doctor,
                IsActive = true,
                CreatedAt = SeededAt
            },
            new
            {
                Id = PatientLanUserId,
                FullName = "Nguyễn Hoàng Lan",
                Email = "patient.lan@dental.local",
                PhoneNumber = "0900000005",
                PasswordHash = Hash("patient.lan@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=47",
                Role = UserRole.Patient,
                IsActive = true,
                CreatedAt = SeededAt
            },
            new
            {
                Id = PatientNamUserId,
                FullName = "Phạm Quốc Nam",
                Email = "patient.nam@dental.local",
                PhoneNumber = "0900000006",
                PasswordHash = Hash("patient.nam@dental.local"),
                AvatarUrl = "https://i.pravatar.cc/160?img=11",
                Role = UserRole.Patient,
                IsActive = true,
                CreatedAt = SeededAt
            });

        modelBuilder.Entity<Patient>().HasData(
            new
            {
                Id = PatientLanId,
                UserId = PatientLanUserId,
                DateOfBirth = new DateOnly(1993, 4, 12),
                Gender = Gender.Female,
                Address = "Quận 1, TP. Hồ Chí Minh",
                AllergyNote = "Dị ứng nhẹ với penicillin",
                MedicalHistory = "Viêm lợi tái phát, đã lấy cao răng định kỳ",
                EmergencyContactName = "Nguyễn Hoàng Long",
                EmergencyContactPhone = "0911222333"
            },
            new
            {
                Id = PatientNamId,
                UserId = PatientNamUserId,
                DateOfBirth = new DateOnly(1988, 11, 2),
                Gender = Gender.Male,
                Address = "Thủ Đức, TP. Hồ Chí Minh",
                AllergyNote = "",
                MedicalHistory = "Sâu răng hàm số 6",
                EmergencyContactName = "Phạm Thu Hà",
                EmergencyContactPhone = "0988777666"
            });

        modelBuilder.Entity<Doctor>().HasData(
            new
            {
                Id = DoctorAnhId,
                UserId = DoctorAnhUserId,
                Specialty = "Nha khoa tổng quát",
                Bio = "10 năm kinh nghiệm điều trị phục hồi và chăm sóc nha chu.",
                LicenseNumber = "VN-DENT-1001",
                YearsOfExperience = 10,
                ConsultationFee = 250000m,
                IsAvailable = true
            },
            new
            {
                Id = DoctorMinhId,
                UserId = DoctorMinhUserId,
                Specialty = "Chỉnh nha",
                Bio = "Chuyên chỉnh nha trong suốt, niềng răng mắc cài và điều trị khớp cắn.",
                LicenseNumber = "VN-DENT-1002",
                YearsOfExperience = 12,
                ConsultationFee = 350000m,
                IsAvailable = true
            });
    }

    private static void SeedMasterData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>().HasData(
            new { Id = CleaningServiceId, Name = "Cạo vôi và đánh bóng", Description = "Làm sạch cao răng, mảng bám và tư vấn chăm sóc tại nhà.", DurationMinutes = 30, Price = 350000m, IconUrl = "/images/service-cleaning.svg", IsActive = true },
            new { Id = WhiteningServiceId, Name = "Tẩy trắng răng", Description = "Tẩy trắng an toàn với gel chuyên dụng và đèn hỗ trợ.", DurationMinutes = 60, Price = 1800000m, IconUrl = "/images/service-whitening.svg", IsActive = true },
            new { Id = RootCanalServiceId, Name = "Điều trị tủy", Description = "Điều trị viêm tủy, bảo tồn răng thật và phục hồi sau điều trị.", DurationMinutes = 90, Price = 2500000m, IconUrl = "/images/service-root.svg", IsActive = true },
            new { Id = BracesServiceId, Name = "Tư vấn chỉnh nha", Description = "Khám khớp cắn, chụp phim và lập kế hoạch niềng răng.", DurationMinutes = 45, Price = 500000m, IconUrl = "/images/service-braces.svg", IsActive = true });

        modelBuilder.Entity<Room>().HasData(
            new { Id = RoomOneId, RoomName = "Phòng 101", Description = "Ghế nha tổng quát", IsActive = true },
            new { Id = RoomTwoId, RoomName = "Phòng 102", Description = "Phòng chỉnh nha", IsActive = true },
            new { Id = RoomThreeId, RoomName = "Phòng X-Ray", Description = "Chụp phim và tư vấn", IsActive = true });
    }

    private static void SeedSchedules(ModelBuilder modelBuilder)
    {
        var schedules = new List<object>();
        var days = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

        for (var i = 0; i < days.Length; i++)
        {
            schedules.Add(new
            {
                Id = Guid.Parse($"c1000000-0000-0000-0000-00000000000{i + 1}"),
                DoctorId = DoctorAnhId,
                DayOfWeek = days[i],
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(17, 0),
                SlotDurationMinutes = 30,
                IsActive = true
            });

            schedules.Add(new
            {
                Id = Guid.Parse($"c2000000-0000-0000-0000-00000000000{i + 1}"),
                DoctorId = DoctorMinhId,
                DayOfWeek = days[i],
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(18, 0),
                SlotDurationMinutes = 30,
                IsActive = true
            });
        }

        modelBuilder.Entity<DoctorSchedule>().HasData(schedules);

        modelBuilder.Entity<DoctorTimeOff>().HasData(new
        {
            Id = Guid.Parse("d1000000-0000-0000-0000-000000000001"),
            DoctorId = DoctorMinhId,
            StartDateTime = new DateTime(2026, 6, 12, 13, 0, 0),
            EndDateTime = new DateTime(2026, 6, 12, 17, 0, 0),
            Reason = "Hội thảo chuyên môn"
        });
    }

    private static void SeedAppointments(ModelBuilder modelBuilder)
    {
        var appointmentOne = Guid.Parse("90000000-0000-0000-0000-000000000001");
        var appointmentTwo = Guid.Parse("90000000-0000-0000-0000-000000000002");
        var appointmentThree = Guid.Parse("90000000-0000-0000-0000-000000000003");

        modelBuilder.Entity<Appointment>().HasData(
            new
            {
                Id = appointmentOne,
                PatientId = PatientLanId,
                DoctorId = DoctorAnhId,
                ServiceId = CleaningServiceId,
                RoomId = RoomOneId,
                AppointmentDate = new DateOnly(2026, 6, 9),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                Status = AppointmentStatus.Completed,
                PatientNote = "Tái khám nha chu",
                CancelReason = (string?)null,
                CreatedAt = new DateTime(2026, 6, 6, 3, 20, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = appointmentTwo,
                PatientId = PatientNamId,
                DoctorId = DoctorAnhId,
                ServiceId = RootCanalServiceId,
                RoomId = RoomOneId,
                AppointmentDate = new DateOnly(2026, 6, 9),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(11, 30),
                Status = AppointmentStatus.CheckedIn,
                PatientNote = "Đau răng hàm dưới",
                CancelReason = (string?)null,
                CreatedAt = new DateTime(2026, 6, 7, 4, 10, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = appointmentThree,
                PatientId = PatientLanId,
                DoctorId = DoctorMinhId,
                ServiceId = BracesServiceId,
                RoomId = RoomTwoId,
                AppointmentDate = new DateOnly(2026, 6, 10),
                StartTime = new TimeOnly(14, 0),
                EndTime = new TimeOnly(14, 45),
                Status = AppointmentStatus.Confirmed,
                PatientNote = "Tư vấn niềng trong suốt",
                CancelReason = (string?)null,
                CreatedAt = new DateTime(2026, 6, 8, 4, 10, 0, DateTimeKind.Utc)
            });

        modelBuilder.Entity<AppointmentStatusHistory>().HasData(
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000001"), AppointmentId = appointmentOne, OldStatus = (AppointmentStatus?)null, NewStatus = AppointmentStatus.Pending, ChangedByUserId = PatientLanUserId, ChangedAt = new DateTime(2026, 6, 6, 3, 20, 0, DateTimeKind.Utc), Note = "Bệnh nhân tạo lịch" },
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000002"), AppointmentId = appointmentOne, OldStatus = (AppointmentStatus?)AppointmentStatus.Pending, NewStatus = AppointmentStatus.Confirmed, ChangedByUserId = ReceptionUserId, ChangedAt = new DateTime(2026, 6, 6, 4, 0, 0, DateTimeKind.Utc), Note = "Xác nhận lịch" },
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000003"), AppointmentId = appointmentOne, OldStatus = (AppointmentStatus?)AppointmentStatus.Confirmed, NewStatus = AppointmentStatus.Completed, ChangedByUserId = DoctorAnhUserId, ChangedAt = new DateTime(2026, 6, 9, 3, 10, 0, DateTimeKind.Utc), Note = "Hoàn tất điều trị" },
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000004"), AppointmentId = appointmentTwo, OldStatus = (AppointmentStatus?)null, NewStatus = AppointmentStatus.Pending, ChangedByUserId = PatientNamUserId, ChangedAt = new DateTime(2026, 6, 7, 4, 10, 0, DateTimeKind.Utc), Note = "Bệnh nhân tạo lịch" },
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000005"), AppointmentId = appointmentTwo, OldStatus = (AppointmentStatus?)AppointmentStatus.Pending, NewStatus = AppointmentStatus.CheckedIn, ChangedByUserId = ReceptionUserId, ChangedAt = new DateTime(2026, 6, 9, 2, 55, 0, DateTimeKind.Utc), Note = "Check-in tại quầy" },
            new { Id = Guid.Parse("91000000-0000-0000-0000-000000000006"), AppointmentId = appointmentThree, OldStatus = (AppointmentStatus?)null, NewStatus = AppointmentStatus.Confirmed, ChangedByUserId = ReceptionUserId, ChangedAt = new DateTime(2026, 6, 8, 4, 20, 0, DateTimeKind.Utc), Note = "Đã gọi xác nhận" });
    }

    private static void SeedClinicalAndBilling(ModelBuilder modelBuilder)
    {
        var appointmentOne = Guid.Parse("90000000-0000-0000-0000-000000000001");
        var treatmentId = Guid.Parse("a1000000-0000-0000-0000-000000000001");
        var prescriptionId = Guid.Parse("a2000000-0000-0000-0000-000000000001");
        var invoiceId = Guid.Parse("a3000000-0000-0000-0000-000000000001");

        modelBuilder.Entity<TreatmentRecord>().HasData(new
        {
            Id = treatmentId,
            AppointmentId = appointmentOne,
            PatientId = PatientLanId,
            DoctorId = DoctorAnhId,
            Diagnosis = "Viêm lợi nhẹ, cao răng nhiều vùng hàm dưới",
            TreatmentDescription = "Cạo vôi, đánh bóng, hướng dẫn dùng chỉ nha khoa.",
            DoctorNote = "Tái khám sau 6 tháng hoặc khi chảy máu lợi kéo dài.",
            FollowUpDate = new DateOnly(2026, 12, 9),
            CreatedAt = new DateTime(2026, 6, 9, 3, 5, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<Prescription>().HasData(new
        {
            Id = prescriptionId,
            TreatmentRecordId = treatmentId,
            PatientId = PatientLanId,
            DoctorId = DoctorAnhId,
            Note = "Dùng sau ăn, ngưng nếu kích ứng.",
            CreatedAt = new DateTime(2026, 6, 9, 3, 8, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<PrescriptionItem>().HasData(
            new { Id = Guid.Parse("a2100000-0000-0000-0000-000000000001"), PrescriptionId = prescriptionId, MedicineName = "Nước súc miệng chlorhexidine", Dosage = "10ml", Frequency = "2 lần/ngày", Duration = "7 ngày", Instruction = "Không ăn uống trong 30 phút sau khi súc miệng" },
            new { Id = Guid.Parse("a2100000-0000-0000-0000-000000000002"), PrescriptionId = prescriptionId, MedicineName = "Gel giảm ê buốt", Dosage = "Lượng nhỏ", Frequency = "Buổi tối", Duration = "14 ngày", Instruction = "Bôi sau khi chải răng" });

        modelBuilder.Entity<Invoice>().HasData(new
        {
            Id = invoiceId,
            AppointmentId = appointmentOne,
            PatientId = PatientLanId,
            TotalAmount = 600000m,
            DiscountAmount = 50000m,
            FinalAmount = 550000m,
            Status = InvoiceStatus.Paid,
            CreatedAt = new DateTime(2026, 6, 9, 3, 12, 0, DateTimeKind.Utc),
            PaidAt = (DateTime?)new DateTime(2026, 6, 9, 3, 20, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<InvoiceItem>().HasData(
            new { Id = Guid.Parse("a3100000-0000-0000-0000-000000000001"), InvoiceId = invoiceId, ItemName = "Cạo vôi và đánh bóng", Quantity = 1, UnitPrice = 350000m, TotalPrice = 350000m },
            new { Id = Guid.Parse("a3100000-0000-0000-0000-000000000002"), InvoiceId = invoiceId, ItemName = "Phí tư vấn bác sĩ", Quantity = 1, UnitPrice = 250000m, TotalPrice = 250000m });

        modelBuilder.Entity<Payment>().HasData(new
        {
            Id = Guid.Parse("a4000000-0000-0000-0000-000000000001"),
            InvoiceId = invoiceId,
            PaymentMethod = PaymentMethod.Card,
            Amount = 550000m,
            Status = PaymentStatus.Succeeded,
            TransactionCode = "MOCK-PAID-0001",
            PaidAt = (DateTime?)new DateTime(2026, 6, 9, 3, 20, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<Review>().HasData(new
        {
            Id = Guid.Parse("a5000000-0000-0000-0000-000000000001"),
            PatientId = PatientLanId,
            DoctorId = DoctorAnhId,
            AppointmentId = appointmentOne,
            Rating = 5,
            Comment = "Bác sĩ nhẹ nhàng, giải thích rõ ràng.",
            CreatedAt = new DateTime(2026, 6, 9, 8, 0, 0, DateTimeKind.Utc)
        });
    }

    private static void SeedNotificationsAndSettings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>().HasData(
            new { Id = Guid.Parse("b1000000-0000-0000-0000-000000000001"), UserId = PatientLanUserId, Title = "Lịch hẹn đã xác nhận", Message = "Lịch hẹn tư vấn chỉnh nha lúc 14:00 ngày 10/06/2026 đã được xác nhận.", Type = NotificationType.Appointment, IsRead = false, CreatedAt = new DateTime(2026, 6, 8, 4, 20, 0, DateTimeKind.Utc) },
            new { Id = Guid.Parse("b1000000-0000-0000-0000-000000000002"), UserId = PatientLanUserId, Title = "Hóa đơn đã thanh toán", Message = "Hóa đơn MOCK-PAID-0001 đã thanh toán thành công.", Type = NotificationType.Invoice, IsRead = true, CreatedAt = new DateTime(2026, 6, 9, 3, 20, 0, DateTimeKind.Utc) },
            new { Id = Guid.Parse("b1000000-0000-0000-0000-000000000003"), UserId = ReceptionUserId, Title = "Bệnh nhân đã check-in", Message = "Phạm Quốc Nam đang chờ khám lúc 10:00.", Type = NotificationType.Appointment, IsRead = false, CreatedAt = new DateTime(2026, 6, 9, 2, 55, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<Setting>().HasData(
            new { Id = Guid.Parse("b2000000-0000-0000-0000-000000000001"), SettingKey = "ClinicName", SettingValue = "BlueCare Dental Clinic" },
            new { Id = Guid.Parse("b2000000-0000-0000-0000-000000000002"), SettingKey = "ClinicPhone", SettingValue = "1900 1009" },
            new { Id = Guid.Parse("b2000000-0000-0000-0000-000000000003"), SettingKey = "WorkingHours", SettingValue = "Thứ 2 - Thứ 7, 08:00 - 18:00" },
            new { Id = Guid.Parse("b2000000-0000-0000-0000-000000000004"), SettingKey = "DefaultCurrency", SettingValue = "VND" });
    }

    private static string Hash(string email)
    {
        return email switch
        {
            "admin@dental.local" => "AQAAAAIAAYagAAAAEGSvvCjyxYt8+xn6alAhuCnxzg4+nh9vzTFD+u32wQMerYJeiBPrW1QjLwqMfmJWag==",
            "reception@dental.local" => "AQAAAAIAAYagAAAAENi5nLKiO7S9kVsygLHBvE/H5vVkB4WQIiD6QtPZG1VGSlwMFEuyIR3h2uwE4/hP6g==",
            "doctor.anh@dental.local" => "AQAAAAIAAYagAAAAEEVugGYpnh5vuogOHX1IzocrrRjR4pYv7rdN4RdDut9Bnpz6MV/Xz1BQnGvcZvM8Rw==",
            "doctor.minh@dental.local" => "AQAAAAIAAYagAAAAEIneERuNZys5YTAVQtlTPDuBAgTBXBrn0G4zdIp0GhqQic6xP6m0OsOv3P4mpS7SHA==",
            "patient.lan@dental.local" => "AQAAAAIAAYagAAAAEF8Ebe+TM2cMc93Z9HARYxjeTWsJ6aVuBk94i6nNTAbYjvR5+UvcpYP54hDaS+3oTQ==",
            "patient.nam@dental.local" => "AQAAAAIAAYagAAAAEGHuv54SNh5chrzjvMQV+uLa/7qy6xhm+VV2qy0FLVYu3c+kKOeLnLOslSu/j/kOBg==",
            _ => throw new InvalidOperationException($"Missing seed hash for {email}.")
        };
    }
}
