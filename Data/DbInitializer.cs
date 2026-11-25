using EnterpriseHRIS.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHRIS.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        // Safe automatic SQLite column migrations
        try
        {
            context.Database.ExecuteSqlRaw(@"ALTER TABLE ""AttendanceRecords"" ADD COLUMN ""IsFaceVerified"" INTEGER NOT NULL DEFAULT 0;");
        }
        catch { /* Column already exists */ }

        try
        {
            context.Database.ExecuteSqlRaw(@"ALTER TABLE ""AttendanceRecords"" ADD COLUMN ""FaceConfidence"" REAL NULL;");
        }
        catch { /* Column already exists */ }

        if (context.Employees.Any())
        {
            SeedPhase3Data(context);
            return; // DB already seeded for base
        }

        // 1. ROLES
        var roleSuperAdmin = new Role { Name = "Super Admin", RoleType = UserRoleType.SuperAdmin, HierarchyLevel = 10, Description = "Sistem & Konfigurasi Teknis" };
        var roleAdminHrd = new Role { Name = "Admin HRD", RoleType = UserRoleType.AdminHrd, HierarchyLevel = 7, Description = "Operasional SDM & Payroll" };
        var roleDireksi = new Role { Name = "Direksi", RoleType = UserRoleType.Direksi, HierarchyLevel = 9, Description = "Persetujuan Eksekutif & Manajemen" };
        var roleKadep = new Role { Name = "Kepala Departemen", RoleType = UserRoleType.KepalaDepartemen, HierarchyLevel = 5, Description = "Pimpinan & Pengawas Departemen" };
        var roleStaff = new Role { Name = "Staff Karyawan", RoleType = UserRoleType.Staff, HierarchyLevel = 1, Description = "Portal ESS Karyawan" };
        var roleDelegasi = new Role { Name = "Approver Delegasi", RoleType = UserRoleType.ApproverDelegasi, HierarchyLevel = 6, Description = "Pelaksana Tugas Persetujuan Sementara" };

        context.Roles.AddRange(roleSuperAdmin, roleAdminHrd, roleDireksi, roleKadep, roleStaff, roleDelegasi);
        context.SaveChanges();

        // 2. DEPARTMENTS
        var deptBoard = new Department { Code = "BOD", Name = "Board of Directors" };
        var deptHrd = new Department { Code = "HRD", Name = "Human Capital & General Affair" };
        var deptIt = new Department { Code = "ITD", Name = "Engineering & Technology" };
        var deptFin = new Department { Code = "FIN", Name = "Finance & Accounting" };

        context.Departments.AddRange(deptBoard, deptHrd, deptIt, deptFin);
        context.SaveChanges();

        // 3. POSITIONS
        var posCeo = new Position { Code = "CEO", Title = "Chief Executive Officer", DepartmentId = deptBoard.Id, JobGrade = "G5", MinSalary = 50000000, MaxSalary = 100000000 };
        var posCfo = new Position { Code = "CFO", Title = "Chief Financial Officer", DepartmentId = deptBoard.Id, JobGrade = "G5", MinSalary = 40000000, MaxSalary = 80000000 };
        var posHeadHr = new Position { Code = "MGR-HR", Title = "Head of HRD", DepartmentId = deptHrd.Id, JobGrade = "G4", MinSalary = 20000000, MaxSalary = 35000000 };
        var posHeadIt = new Position { Code = "MGR-IT", Title = "Head of Engineering", DepartmentId = deptIt.Id, JobGrade = "G4", MinSalary = 25000000, MaxSalary = 40000000 };
        var posSrDev = new Position { Code = "SR-DEV", Title = "Senior Software Engineer", DepartmentId = deptIt.Id, JobGrade = "G2", MinSalary = 15000000, MaxSalary = 24000000 };
        var posUiDev = new Position { Code = "UI-UX", Title = "Lead UI/UX Designer", DepartmentId = deptIt.Id, JobGrade = "G2", MinSalary = 13000000, MaxSalary = 20000000 };

        context.Positions.AddRange(posCeo, posCfo, posHeadHr, posHeadIt, posSrDev, posUiDev);
        context.SaveChanges();

        // 4. WORK LOCATION & SHIFTS
        var locSudirman = new WorkLocation
        {
            Name = "Enterprise Tower Sudirman (HQ)",
            Latitude = -6.21462,
            Longitude = 106.81832,
            RadiusMeters = 200,
            IsActive = true
        };
        context.WorkLocations.Add(locSudirman);

        var shiftReguler = new Shift
        {
            Name = "Reguler Office Hours",
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(17, 30, 0),
            GracePeriodMinutes = 15,
            IsCrossDate = false
        };
        context.Shifts.Add(shiftReguler);
        context.SaveChanges();

        // 5. EMPLOYEES
        // Aiko Chen (CEO - matching reference image)
        var empAiko = new Employee
        {
            Nik = "EMP-0281",
            FullName = "Aiko Chen",
            Gender = "Laki-laki",
            BirthDate = new DateTime(1989, 5, 14),
            BirthPlace = "Jakarta",
            IdCardNumber = "3171011405890001",
            Npwp = "09.123.456.7-012.000",
            BpjsTkNumber = "12003456789",
            BpjsKesNumber = "0001234567890",
            Phone = "081234567890",
            Email = "aiko.chen@enterprise.com",
            DomicileAddress = "Jl. Senopati No. 42, Kebayoran Baru, Jakarta Selatan",
            MaritalStatus = "Menikah",
            TaxStatusPtkp = "K/2",
            DependentsCount = 2,
            BankName = "BCA",
            BankAccountNumber = "5420987123",
            BankAccountHolder = "AIKO CHEN",
            DepartmentId = deptBoard.Id,
            PositionId = posCeo.Id,
            EmploymentStatus = EmploymentStatus.Permanent,
            JoinDate = new DateTime(2020, 1, 15),
            BasicSalary = 65000000m,
            PositionAllowance = 15000000m,
            TransportAllowance = 5000000m,
            MealAllowance = 3000000m,
            ProfilePhotoUrl = "/images/avatars/aiko.png"
        };
        context.Employees.Add(empAiko);
        context.SaveChanges();

        // Bambang (Direktur Keuangan)
        var empBambang = new Employee
        {
            Nik = "EMP-0002",
            FullName = "Bambang Soedirjo",
            Gender = "Laki-laki",
            BirthDate = new DateTime(1984, 8, 20),
            BirthPlace = "Surabaya",
            Email = "bambang.cfo@enterprise.com",
            Phone = "081398765432",
            DepartmentId = deptBoard.Id,
            PositionId = posCfo.Id,
            ManagerId = empAiko.Id,
            EmploymentStatus = EmploymentStatus.Permanent,
            JoinDate = new DateTime(2020, 2, 1),
            BasicSalary = 45000000m,
            PositionAllowance = 10000000m,
            TransportAllowance = 4000000m,
            MealAllowance = 2500000m,
            ProfilePhotoUrl = "/images/avatars/bambang.png"
        };
        context.Employees.Add(empBambang);
        context.SaveChanges();

        // Hendra Pratama (Head of HRD)
        var empHendra = new Employee
        {
            Nik = "EMP-0010",
            FullName = "Hendra Pratama",
            Gender = "Laki-laki",
            BirthDate = new DateTime(1987, 11, 12),
            BirthPlace = "Bandung",
            Email = "hendra.hrd@enterprise.com",
            Phone = "081122334455",
            DepartmentId = deptHrd.Id,
            PositionId = posHeadHr.Id,
            ManagerId = empAiko.Id,
            EmploymentStatus = EmploymentStatus.Permanent,
            JoinDate = new DateTime(2021, 3, 1),
            BasicSalary = 28000000m,
            PositionAllowance = 6000000m,
            TransportAllowance = 2500000m,
            MealAllowance = 1500000m,
            ProfilePhotoUrl = "/images/avatars/hendra.png"
        };
        context.Employees.Add(empHendra);
        context.SaveChanges();

        deptHrd.HeadEmployeeId = empHendra.Id;

        // Rian Wijaya (Head of IT)
        var empRian = new Employee
        {
            Nik = "EMP-0105",
            FullName = "Rian Wijaya",
            Gender = "Laki-laki",
            BirthDate = new DateTime(1988, 3, 22),
            BirthPlace = "Semarang",
            Email = "rian.kadepit@enterprise.com",
            Phone = "081567890123",
            DepartmentId = deptIt.Id,
            PositionId = posHeadIt.Id,
            ManagerId = empAiko.Id,
            EmploymentStatus = EmploymentStatus.Permanent,
            JoinDate = new DateTime(2021, 6, 1),
            BasicSalary = 30000000m,
            PositionAllowance = 7000000m,
            TransportAllowance = 3000000m,
            MealAllowance = 1500000m,
            ProfilePhotoUrl = "/images/avatars/rian.png"
        };
        context.Employees.Add(empRian);
        context.SaveChanges();

        deptIt.HeadEmployeeId = empRian.Id;

        // Nixtio Alamsyah (Staff / Senior Dev - matching greeting "Welcome in, Nixtio")
        var empNixtio = new Employee
        {
            Nik = "EMP-0350",
            FullName = "Nixtio Alamsyah",
            Gender = "Laki-laki",
            BirthDate = new DateTime(1994, 9, 18),
            BirthPlace = "Yogyakarta",
            Email = "nixtio@enterprise.com",
            Phone = "081987654321",
            DomicileAddress = "Apartemen Kuningan City Tower B Lt. 15, Jakarta Selatan",
            MaritalStatus = "Belum Menikah",
            TaxStatusPtkp = "TK/0",
            BankName = "BCA",
            BankAccountNumber = "7891234501",
            BankAccountHolder = "NIXTIO ALAMSYAH",
            DepartmentId = deptIt.Id,
            PositionId = posSrDev.Id,
            ManagerId = empRian.Id, // Atasan langsung: Rian (Kadep IT)
            EmploymentStatus = EmploymentStatus.Permanent,
            JoinDate = new DateTime(2023, 1, 10),
            BasicSalary = 18000000m,
            PositionAllowance = 2500000m,
            TransportAllowance = 1500000m,
            MealAllowance = 1200000m,
            ProfilePhotoUrl = "/images/avatars/nixtio.png"
        };
        context.Employees.Add(empNixtio);
        context.SaveChanges();

        // 6. USERS & LINK ROLES
        void CreateUserWithRole(string username, string email, Employee? emp, Role role)
        {
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = "hashed_password_enterprise", // Secure demo hash
                EmployeeId = emp?.Id,
                IsActive = true
            };
            context.Users.Add(user);
            context.SaveChanges();

            context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            context.SaveChanges();
        }

        CreateUserWithRole("admin", "admin@enterprise.com", null, roleSuperAdmin);
        CreateUserWithRole("hendra.hrd", "hendra.hrd@enterprise.com", empHendra, roleAdminHrd);
        CreateUserWithRole("aiko.ceo", "aiko.chen@enterprise.com", empAiko, roleDireksi);
        CreateUserWithRole("rian.kadep", "rian.kadepit@enterprise.com", empRian, roleKadep);
        CreateUserWithRole("nixtio", "nixtio@enterprise.com", empNixtio, roleStaff);

        // 7. LEAVE TYPES & BALANCES
        var leaveAnnual = new LeaveType { Code = "CT-01", Name = "Cuti Tahunan", DefaultQuota = 12, IsDeductAnnual = true };
        var leaveSick = new LeaveType { Code = "CK-01", Name = "Cuti Sakit", DefaultQuota = 14, IsDeductAnnual = false };
        var leaveMaternity = new LeaveType { Code = "CM-01", Name = "Cuti Melahirkan", DefaultQuota = 90, IsDeductAnnual = false };
        var leaveMarriage = new LeaveType { Code = "CN-01", Name = "Cuti Menikah", DefaultQuota = 3, IsDeductAnnual = false };
        context.LeaveTypes.AddRange(leaveAnnual, leaveSick, leaveMaternity, leaveMarriage);
        context.SaveChanges();

        foreach (var emp in new[] { empAiko, empBambang, empHendra, empRian, empNixtio })
        {
            context.LeaveBalances.Add(new LeaveBalance
            {
                EmployeeId = emp.Id,
                LeaveTypeId = leaveAnnual.Id,
                PeriodYear = 2026,
                AllocatedQuota = 12,
                CarriedForward = 2,
                UsedQuota = 3,
                ReservedQuota = 1
            });
        }
        context.SaveChanges();

        // 8. MEDICAL POLICIES & ENTITLEMENTS
        var policyG5 = new MedicalPolicy { Code = "POL-G5", Name = "Executive Benefit G5", JobGrade = "G5", AnnualLimitEmployee = 35000000m, AnnualLimitFamily = 50000000m, DentalLimit = 6000000m, OpticalLimit = 4000000m };
        var policyG4 = new MedicalPolicy { Code = "POL-G4", Name = "Management Benefit G4", JobGrade = "G4", AnnualLimitEmployee = 25000000m, AnnualLimitFamily = 35000000m, DentalLimit = 4500000m, OpticalLimit = 3000000m };
        var policyG2 = new MedicalPolicy { Code = "POL-G2", Name = "Professional Benefit G2", JobGrade = "G2", AnnualLimitEmployee = 15000000m, AnnualLimitFamily = 25000000m, DentalLimit = 3000000m, OpticalLimit = 2000000m };
        context.MedicalPolicies.AddRange(policyG5, policyG4, policyG2);
        context.SaveChanges();

        context.MedicalEntitlements.Add(new MedicalEntitlement { EmployeeId = empAiko.Id, MedicalPolicyId = policyG5.Id, PeriodYear = 2026, AnnualLimit = 35000000m, UsedAmount = 4500000m, ReservedAmount = 1200000m });
        context.MedicalEntitlements.Add(new MedicalEntitlement { EmployeeId = empRian.Id, MedicalPolicyId = policyG4.Id, PeriodYear = 2026, AnnualLimit = 25000000m, UsedAmount = 3000000m, ReservedAmount = 0m });
        context.MedicalEntitlements.Add(new MedicalEntitlement { EmployeeId = empNixtio.Id, MedicalPolicyId = policyG2.Id, PeriodYear = 2026, AnnualLimit = 15000000m, UsedAmount = 2100000m, ReservedAmount = 850000m });
        context.SaveChanges();

        // 9. ASSETS
        var assetMac1 = new Asset { AssetCode = "AST-LPT-001", Name = "MacBook Air 15\" M3 (Midnight)", Category = "Laptop", SerialNumber = "C02XYZ123456", Condition = "Excellent", IsAssigned = true };
        var assetMac2 = new Asset { AssetCode = "AST-LPT-002", Name = "MacBook Air 13\" M3 (Space Gray)", Category = "Laptop", SerialNumber = "C02ABC987654", Condition = "Good", IsAssigned = true };
        context.Assets.AddRange(assetMac1, assetMac2);
        context.SaveChanges();

        context.AssetAssignments.Add(new AssetAssignment { AssetId = assetMac1.Id, EmployeeId = empAiko.Id, AssignedDate = new DateTime(2024, 1, 10), Notes = "Device Eksekutif" });
        context.AssetAssignments.Add(new AssetAssignment { AssetId = assetMac2.Id, EmployeeId = empNixtio.Id, AssignedDate = new DateTime(2023, 1, 15), Notes = "Device Kerja Development" });
        context.SaveChanges();

        // 10. ATTENDANCE HISTORY FOR NIXTIO (For the 6.1 h bar chart!)
        var today = DateTime.Today;
        // Generate M, T, W, T, F, S, S
        double[] hours = { 7.5, 8.2, 6.1, 7.8, 8.0, 0, 0 };
        for (int i = 0; i < 7; i++)
        {
            var date = today.AddDays(-6 + i);
            if (hours[i] > 0)
            {
                context.AttendanceRecords.Add(new AttendanceRecord
                {
                    EmployeeId = empNixtio.Id,
                    ShiftId = shiftReguler.Id,
                    WorkDate = date,
                    ClockInTime = date.AddHours(8).AddMinutes(30),
                    ClockOutTime = date.AddHours(8).AddMinutes(30).AddHours(hours[i]),
                    WorkHours = hours[i],
                    Status = AttendanceStatus.Present
                });
            }
        }
        context.SaveChanges();

        // 11. APPROVAL SAMPLES FOR THE WORKFLOW TEST
        // Test Case 1: Staff Nixtio submit leave -> Kadep Rian -> HRD Hendra
        var leaveReq = new LeaveRequest
        {
            RequestNumber = "LV-202610-001",
            EmployeeId = empNixtio.Id,
            LeaveTypeId = leaveAnnual.Id,
            StartDate = today.AddDays(5),
            EndDate = today.AddDays(6),
            TotalDays = 2,
            Reason = "Keperluan urusan keluarga di kampung halaman",
            Status = ApprovalStatus.PendingDeptHead,
            CreatedAt = DateTime.UtcNow.AddHours(-3)
        };
        context.LeaveRequests.Add(leaveReq);
        context.SaveChanges();

        var appInstance = new ApprovalInstance
        {
            DocumentType = "Leave",
            DocumentId = leaveReq.Id,
            DocumentNumber = leaveReq.RequestNumber,
            ApplicantId = empNixtio.Id,
            CurrentStep = 1,
            CurrentApproverId = empRian.Id, // Kadep IT
            Status = ApprovalStatus.PendingDeptHead
        };
        context.ApprovalInstances.Add(appInstance);
        context.SaveChanges();

        // 12. PAYROLL PERIOD
        var periodOct = new PayrollPeriod
        {
            PeriodCode = "2026-10",
            Name = "Periode Penggajian Oktober 2026",
            StartDate = new DateTime(2026, 9, 26),
            EndDate = new DateTime(2026, 10, 25),
            CutOffDate = new DateTime(2026, 10, 20),
            PaymentDate = new DateTime(2026, 10, 28),
            IsLocked = false
        };
        context.PayrollPeriods.Add(periodOct);
        context.SaveChanges();

        // Sample calculated payroll for Nixtio
        var calcNixtio = new PayrollCalculation
        {
            PayrollPeriodId = periodOct.Id,
            EmployeeId = empNixtio.Id,
            BasicSalary = 18000000m,
            PositionAllowance = 2500000m,
            TransportAllowance = 1500000m,
            MealAllowance = 1200000m,
            OvertimePay = 1450000m,
            ReimbursementPay = 450000m,
            // BPJS Kes (1% emp, 4% comp)
            BpjsKesehatanEmployee = 120000m, // capped at 12M * 1%
            BpjsKesehatanCompany = 480000m,
            // BPJS TK
            BpjsTkJhtEmployee = 360000m, // 18M * 2%
            BpjsTkJhtCompany = 666000m,  // 18M * 3.7%
            BpjsTkJpEmployee = 100423m,  // capped at 10.042.300 * 1%
            BpjsTkJpCompany = 200846m,
            BpjsTkJkkCompany = 43200m,
            BpjsTkJkmCompany = 54000m,
            // PPh 21 TER TK/0 (Kategori A) approx 9%
            Pph21Rate = 9.0m,
            Pph21Amount = 2220300m,
            LoanDeduction = 0m,
            AbsenceDeduction = 0m,
            IsFinalized = false
        };
        context.PayrollCalculations.Add(calcNixtio);
        context.SaveChanges();

        // 13. ONBOARDING TASKS FOR NIXTIO (Matching the exact items on the Crestio image!)
        var task1 = new OnboardingTaskItem { EmployeeId = empNixtio.Id, Title = "Fill Profile", DueSubtitle = "Due in 2 days", IsCompleted = true, CompletedAt = DateTime.UtcNow.AddDays(-2), SortOrder = 1 };
        var task2 = new OnboardingTaskItem { EmployeeId = empNixtio.Id, Title = "Office Tour", DueSubtitle = "HQ Sudirman", IsCompleted = true, CompletedAt = DateTime.UtcNow.AddDays(-1), SortOrder = 2 };
        var task3 = new OnboardingTaskItem { EmployeeId = empNixtio.Id, Title = "Team Lunch", DueSubtitle = "Engineering Div", IsCompleted = true, CompletedAt = DateTime.UtcNow, SortOrder = 3 };
        var task4 = new OnboardingTaskItem { EmployeeId = empNixtio.Id, Title = "Create HR Code", DueSubtitle = "Assign badge & keycard", IsCompleted = false, SortOrder = 4 };
        var task5 = new OnboardingTaskItem { EmployeeId = empNixtio.Id, Title = "HR Doc Review", DueSubtitle = "Contract & BPJS form", IsCompleted = false, SortOrder = 5 };
        context.OnboardingTaskItems.AddRange(task1, task2, task3, task4, task5);
        context.SaveChanges();

        // 14. KPI ITEMS FOR NIXTIO
        var kpi1 = new KpiItem { EmployeeId = empNixtio.Id, PeriodYear = 2026, Category = "Delivery", Title = "Core Feature Sprint Delivery (On-Time)", WeightPercentage = 40m, TargetValue = "100%", ActualValue = "98%", AchievementPercentage = 98m };
        var kpi2 = new KpiItem { EmployeeId = empNixtio.Id, PeriodYear = 2026, Category = "Quality", Title = "Code Review & Zero Production Bug", WeightPercentage = 30m, TargetValue = "< 2 bugs", ActualValue = "0 bug", AchievementPercentage = 100m };
        var kpi3 = new KpiItem { EmployeeId = empNixtio.Id, PeriodYear = 2026, Category = "System", Title = "Enterprise System Reliability & Uptime", WeightPercentage = 20m, TargetValue = "99.9%", ActualValue = "99.95%", AchievementPercentage = 100m };
        var kpi4 = new KpiItem { EmployeeId = empNixtio.Id, PeriodYear = 2026, Category = "Mentoring", Title = "Technical Documentation & Mentoring", WeightPercentage = 10m, TargetValue = "4 sessions", ActualValue = "4 sessions", AchievementPercentage = 100m };
        context.KpiItems.AddRange(kpi1, kpi2, kpi3, kpi4);
        context.SaveChanges();

        // 15. REIMBURSEMENT SAMPLE
        var reimb = new ReimbursementClaim
        {
            ClaimNumber = "RC-202610-001",
            EmployeeId = empNixtio.Id,
            ClaimDate = DateTime.Today.AddDays(-3),
            TotalAmount = 450000m,
            ApprovedAmount = 450000m,
            Status = ApprovalStatus.Approved,
            PaymentStatus = PaymentStatus.Paid,
            PaidAt = DateTime.Today.AddDays(-1)
        };
        context.ReimbursementClaims.Add(reimb);
        context.SaveChanges();

        context.ReimbursementItems.AddRange(
            new ReimbursementItem { ReimbursementClaimId = reimb.Id, Category = "Transport", ReceiptNumber = "RCP-001", ReceiptDate = DateTime.Today.AddDays(-4), Amount = 185000m, Description = "Taksi Bluebird ke Kemenaker Meeting" },
            new ReimbursementItem { ReimbursementClaimId = reimb.Id, Category = "Tol", ReceiptNumber = "RCP-002", ReceiptDate = DateTime.Today.AddDays(-4), Amount = 65000m, Description = "Tol Dalam Kota & JORR" },
            new ReimbursementItem { ReimbursementClaimId = reimb.Id, Category = "Konsumsi", ReceiptNumber = "RCP-003", ReceiptDate = DateTime.Today.AddDays(-4), Amount = 200000m, Description = "Konsumsi Koordinasi Tim Teknis" }
        );
        context.SaveChanges();

        // 16. BUSINESS TRIP (SPPD)
        var trip = new BusinessTrip
        {
            TripNumber = "SPPD-202610-001",
            EmployeeId = empNixtio.Id,
            DestinationCity = "Surabaya, Jawa Timur",
            DepartureDate = DateTime.Today.AddDays(10),
            ReturnDate = DateTime.Today.AddDays(13),
            Purpose = "Implementasi Arsitektur Server Cabang Surabaya & Pelatihan Karyawan",
            EstimatedBudget = 4500000m,
            CashAdvanceRequested = 3000000m,
            Status = ApprovalStatus.PendingDeptHead
        };
        context.BusinessTrips.Add(trip);
        context.SaveChanges();

        // 17. CANDIDATE PIPELINE SAMPLE
        context.Candidates.AddRange(
            new Candidate { FullName = "Budi Santoso", AppliedPosition = "Senior Frontend Engineer", Email = "budi.s@example.com", Stage = "Prescreen", Rating = 4.8m },
            new Candidate { FullName = "Sarah Wijayanti", AppliedPosition = "HR Generalist", Email = "sarah.w@example.com", Stage = "Interview", Rating = 4.6m },
            new Candidate { FullName = "Dimas Anggara", AppliedPosition = "DevOps Specialist", Email = "dimas.a@example.com", Stage = "Offered", Rating = 4.9m },
            new Candidate { FullName = "Fitriani Maharani", AppliedPosition = "Accountant", Email = "fitri.m@example.com", Stage = "Hired", Rating = 4.7m }
        );
        context.SaveChanges();

        SeedPhase3Data(context);
    }

    private static void SeedPhase3Data(AppDbContext context)
    {
        var empAiko = context.Employees.FirstOrDefault(e => e.Nik == "EMP-0281");
        var empBambang = context.Employees.FirstOrDefault(e => e.Nik == "EMP-0002");
        var empHendra = context.Employees.FirstOrDefault(e => e.Nik == "EMP-0010");
        var empRian = context.Employees.FirstOrDefault(e => e.Nik == "EMP-0105");
        var empNixtio = context.Employees.FirstOrDefault(e => e.Nik == "EMP-0350");

        var userNixtio = context.Users.FirstOrDefault(u => u.Username == "nixtio");
        var userRian = context.Users.FirstOrDefault(u => u.Username == "rian.kadep");
        var userHendra = context.Users.FirstOrDefault(u => u.Username == "hendra.hrd");
        var userAiko = context.Users.FirstOrDefault(u => u.Username == "aiko.ceo");
        var userAdmin = context.Users.FirstOrDefault(u => u.Username == "admin");

        if (userNixtio != null && !context.Notifications.Any())
        {
            context.Notifications.AddRange(
                new Notification
                {
                    UserId = userNixtio.Id,
                    Title = "Reimbursement Disetujui",
                    Message = "Klaim transportasi taksi dan tol senilai Rp 450.000 telah disetujui oleh HRD dan ditransfer.",
                    Type = "Success",
                    LinkUrl = "/Reimbursement",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new Notification
                {
                    UserId = userNixtio.Id,
                    Title = "Pengajuan SPPD Diterima",
                    Message = "Pengajuan perjalanan dinas SPPD-202610-001 (Surabaya) sedang ditinjau Kepala Departemen IT.",
                    Type = "Approval",
                    LinkUrl = "/Approvals",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-5)
                },
                new Notification
                {
                    UserId = userNixtio.Id,
                    Title = "Onboarding Kuartal 4",
                    Message = "Selamat bergabung! Silakan selesaikan formulir BPJS dan review dokumen kepegawaian.",
                    Type = "Info",
                    LinkUrl = "/",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                }
            );

            if (userRian != null)
            {
                context.Notifications.Add(new Notification
                {
                    UserId = userRian.Id,
                    Title = "Persetujuan SPPD Baru",
                    Message = "Nixtio Alamsyah mengajukan SPPD Surabaya Rp 4.500.000. Mohon review persetujuan.",
                    Type = "Approval",
                    LinkUrl = "/Approvals",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-4)
                });
            }

            if (userHendra != null)
            {
                context.Notifications.Add(new Notification
                {
                    UserId = userHendra.Id,
                    Title = "Pelamar Baru Masuk",
                    Message = "Kandidat Budi Santoso (Senior Frontend Engineer) masuk ke pipeline Prescreen.",
                    Type = "Info",
                    LinkUrl = "/Recruitment",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-6)
                });
            }

            if (userAiko != null)
            {
                context.Notifications.Add(new Notification
                {
                    UserId = userAiko.Id,
                    Title = "Review Periode Payroll",
                    Message = "Kalkulasi pra-gaji periode Oktober 2026 telah difinalisasi HRD dan siap disetujui Direksi.",
                    Type = "Approval",
                    LinkUrl = "/Payroll",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                });
            }

            context.SaveChanges();
        }

        if (empHendra != null && empAiko != null && !context.Announcements.Any())
        {
            context.Announcements.AddRange(
                new Announcement
                {
                    Title = "Pengumuman Kalender Libur Nasional & Cuti Bersama 2026",
                    Content = "Berdasarkan SKB 3 Menteri, cuti bersama Idul Fitri dan libur nasional telah disinkronkan ke dalam kalender kerja sistem HRIS. Karyawan yang mengajukan cuti tahunan terhubung dapat mengajukan permohonan melalui modul Cuti selambat-lambatnya H-7.",
                    Category = "Kebijakan",
                    Priority = "Penting",
                    AuthorId = empHendra.Id,
                    PublishedAt = DateTime.UtcNow.AddDays(-3)
                },
                new Announcement
                {
                    Title = "Townhall Q4 2026: Go Live Enterprise HRIS",
                    Content = "Seluruh jajaran manajemen dan staf diundang untuk menghadiri All-Hands Townhall Meeting secara hibrida pada hari Jumat, 24 Oktober 2026 pukul 14.00 WIB bertempat di Auditorium Lt. 3 & Zoom Enterprise.",
                    Category = "Event",
                    Priority = "Normal",
                    AuthorId = empAiko.Id,
                    PublishedAt = DateTime.UtcNow.AddDays(-1)
                },
                new Announcement
                {
                    Title = "Ketentuan Plafon Kacamata & Rawat Jalan Baru",
                    Content = "Mulai kuartal ini, reimbursement optik/kacamata dapat diklaim hingga plafon maksimal Rp 2.500.000 dengan melampirkan resep dokter spesialis mata dan kwitansi resmi optik rekanan.",
                    Category = "Kebijakan",
                    Priority = "Normal",
                    AuthorId = empHendra.Id,
                    PublishedAt = DateTime.UtcNow.AddDays(-5)
                }
            );
            context.SaveChanges();
        }

        if (empNixtio != null && empRian != null && !context.PerformanceReviews.Any())
        {
            context.PerformanceReviews.Add(new PerformanceReview
            {
                RevieweeId = empNixtio.Id,
                ReviewerId = empRian.Id,
                PeriodYear = 2026,
                PeriodHalf = "H1",
                WorkQualityScore = 4.8m,
                ProductivityScore = 4.9m,
                TeamworkScore = 4.7m,
                InitiativeScore = 4.6m,
                AttitudeScore = 4.8m,
                ReviewerNotes = "Nixtio mendemonstrasikan kapabilitas rekayasa perangkat lunak luar biasa. Arsitektur ASP.NET Core 10 dan performa database sangat optimal dengan nol bug kritis pada deployment tahap awal.",
                DevelopmentPlan = "Disarankan mengambil sertifikasi Enterprise Architecture dan memimpin program mentoring teknis internal tim engineering.",
                Status = "Submitted",
                SubmittedAt = DateTime.UtcNow.AddDays(-10)
            });
            context.SaveChanges();
        }

        if (empHendra != null && !context.TrainingSessions.Any())
        {
            var sessionCloud = new TrainingSession
            {
                Title = "Cloud-Native Architecture & Modern C# 14",
                Category = "Technical",
                Description = "Pelatihan intensif arsitektur cloud, microservices, containerization Docker, dan fitur mutakhir C# 14 / .NET 10 LTS untuk enterprise scale.",
                Trainer = "Dr. Pratama Irwan (Microsoft Regional Director / MVP)",
                Location = "Training Center Lt. 5 & Hybrid Zoom",
                StartDate = DateTime.Today.AddDays(5),
                EndDate = DateTime.Today.AddDays(7),
                DurationHours = 16,
                MaxParticipants = 25,
                Status = "Planned",
                OrganizerId = empHendra.Id
            };

            var sessionLead = new TrainingSession
            {
                Title = "Transformational Leadership & Team Mentoring",
                Category = "Leadership",
                Description = "Workshop kepemimpinan transformasional, manajemen konflik, dan pembinaan performa tim kerja berkinerja tinggi bagi level supervisor ke atas.",
                Trainer = "Sisca Handayani, M.Psi., Psikolog",
                Location = "Executive Lounge Lt. 10",
                StartDate = DateTime.Today.AddDays(-15),
                EndDate = DateTime.Today.AddDays(-14),
                DurationHours = 12,
                MaxParticipants = 15,
                Status = "Completed",
                OrganizerId = empHendra.Id
            };

            context.TrainingSessions.AddRange(sessionCloud, sessionLead);
            context.SaveChanges();

            if (empNixtio != null)
            {
                context.TrainingParticipants.Add(new TrainingParticipant
                {
                    TrainingSessionId = sessionCloud.Id,
                    EmployeeId = empNixtio.Id,
                    Status = "Registered",
                    RegisteredAt = DateTime.UtcNow.AddDays(-2)
                });
            }

            if (empRian != null)
            {
                context.TrainingParticipants.Add(new TrainingParticipant
                {
                    TrainingSessionId = sessionLead.Id,
                    EmployeeId = empRian.Id,
                    Status = "Completed",
                    Score = 95m,
                    CertificateUrl = "/docs/cert_leadership_rian.pdf",
                    CompletedAt = DateTime.UtcNow.AddDays(-14)
                });
            }
            context.SaveChanges();
        }

        if (empNixtio != null && empHendra != null && !context.EmployeeDocuments.Any())
        {
            context.EmployeeDocuments.AddRange(
                new EmployeeDocument
                {
                    EmployeeId = empNixtio.Id,
                    DocumentName = "Perjanjian Kerja Waktu Tertentu (PKWT) 2026.pdf",
                    Category = "Kontrak",
                    FileType = "PDF",
                    FileUrl = "/docs/pkwt_nixtio_signed.pdf",
                    FileSizeBytes = 1548200,
                    Visibility = "Employee",
                    UploadedById = empHendra.Id,
                    Notes = "Kontrak kerja digital bermaterai elektronik PERURI."
                },
                new EmployeeDocument
                {
                    EmployeeId = empNixtio.Id,
                    DocumentName = "Sertifikat Microsoft Solutions Architect Expert.pdf",
                    Category = "Sertifikat",
                    FileType = "PDF",
                    FileUrl = "/docs/cert_solutions_architect.pdf",
                    FileSizeBytes = 2415000,
                    Visibility = "Employee",
                    UploadedById = empNixtio.Id,
                    Notes = "Sertifikasi resmi Microsoft berlaku hingga 2028."
                },
                new EmployeeDocument
                {
                    EmployeeId = empNixtio.Id,
                    DocumentName = "Kartu NPWP & Bukti Potong Pajak 1721-A1.pdf",
                    Category = "Pajak",
                    FileType = "PDF",
                    FileUrl = "/docs/tax_1721_nixtio.pdf",
                    FileSizeBytes = 824100,
                    Visibility = "Employee",
                    UploadedById = empHendra.Id,
                    Notes = "Bukti potong pajak tahun fiskal berjalan."
                }
            );
            context.SaveChanges();
        }

        if (empAiko != null && empBambang != null && !context.Delegations.Any())
        {
            context.Delegations.Add(new Delegation
            {
                DelegatorId = empAiko.Id,
                DelegateeId = empBambang.Id,
                StartDate = DateTime.Today.AddDays(-2),
                EndDate = DateTime.Today.AddDays(12),
                AllowedDocumentTypes = "LeaveRequest,OvertimeRequest,ReimbursementClaim",
                Reason = "Pelimpahan hak persetujuan manajerial selama Direktur Utama melakukan kunjungan kerja luar negeri.",
                IsActive = true
            });
            context.SaveChanges();
        }

        if (!context.AuditLogs.Any())
        {
            context.AuditLogs.AddRange(
                new AuditLog
                {
                    Username = "admin",
                    ModuleName = "Security",
                    ActionType = "Login",
                    EntityName = "System",
                    Description = "Super Admin successfully authenticated from IP 192.168.1.100 (Internal Secure Gateway).",
                    Timestamp = DateTime.UtcNow.AddHours(-1)
                },
                new AuditLog
                {
                    Username = "hendra.hrd",
                    ModuleName = "Payroll",
                    ActionType = "Calculate",
                    EntityName = "PayrollPeriod",
                    Description = "Generated batch salary calculations for Period PR-202610 (5 Employees).",
                    Timestamp = DateTime.UtcNow.AddHours(-3)
                },
                new AuditLog
                {
                    Username = "rian.kadep",
                    ModuleName = "Performance",
                    ActionType = "SubmitReview",
                    EntityName = "PerformanceReview",
                    Description = "Submitted H1-2026 performance evaluation score for Nixtio Alamsyah.",
                    Timestamp = DateTime.UtcNow.AddDays(-10)
                },
                new AuditLog
                {
                    Username = "nixtio",
                    ModuleName = "Expense",
                    ActionType = "SubmitClaim",
                    EntityName = "ReimbursementClaim",
                    Description = "Submitted transport reimbursement RC-202610-001 Rp 450.000.",
                    Timestamp = DateTime.UtcNow.AddDays(-3)
                }
            );
            context.SaveChanges();
        }

        if (empNixtio != null && !context.AttendanceCorrections.Any())
        {
            context.AttendanceCorrections.Add(new AttendanceCorrection
            {
                RequestNumber = "CORR-202610-001",
                EmployeeId = empNixtio.Id,
                TargetDate = DateTime.Today.AddDays(-2),
                CorrectedClockIn = new TimeSpan(8, 30, 0),
                CorrectedClockOut = new TimeSpan(17, 30, 0),
                Reason = "Mesin geofencing gagal membaca sinyal GPS akibat renovasi ruang server Gedung Tower.",
                Status = ApprovalStatus.Approved,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            });
            context.SaveChanges();
        }
    }
}
