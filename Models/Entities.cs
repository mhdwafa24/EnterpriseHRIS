using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseHRIS.Models;

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid? EmployeeId { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public class Role
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    public UserRoleType RoleType { get; set; }
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;
    public int HierarchyLevel { get; set; } = 1;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public class UserRole
{
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public Guid RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;
}

public class Department
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public Guid? HeadEmployeeId { get; set; }
    public virtual Employee? HeadEmployee { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();
}

public class Position
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public virtual Department Department { get; set; } = null!;
    [MaxLength(20)]
    public string JobGrade { get; set; } = "G1"; // G1 - G5
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

public class Employee
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Nik { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;
    [MaxLength(10)]
    public string Gender { get; set; } = "Laki-laki";
    public DateTime BirthDate { get; set; }
    [MaxLength(100)]
    public string BirthPlace { get; set; } = string.Empty;
    [MaxLength(50)]
    public string IdCardNumber { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Npwp { get; set; } = string.Empty;
    [MaxLength(50)]
    public string BpjsTkNumber { get; set; } = string.Empty;
    [MaxLength(50)]
    public string BpjsKesNumber { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Phone { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    [MaxLength(250)]
    public string DomicileAddress { get; set; } = string.Empty;
    [MaxLength(50)]
    public string MaritalStatus { get; set; } = "Belum Menikah";
    [MaxLength(10)]
    public string TaxStatusPtkp { get; set; } = "TK/0"; // TK/0, K/0, K/1, K/2, K/3
    public int DependentsCount { get; set; } = 0;

    // Banking
    [MaxLength(50)]
    public string BankName { get; set; } = "BCA";
    [MaxLength(50)]
    public string BankAccountNumber { get; set; } = string.Empty;
    [MaxLength(100)]
    public string BankAccountHolder { get; set; } = string.Empty;

    // Job & Org
    public Guid DepartmentId { get; set; }
    public virtual Department Department { get; set; } = null!;
    public Guid PositionId { get; set; }
    public virtual Position Position { get; set; } = null!;
    public Guid? ManagerId { get; set; }
    public virtual Employee? Manager { get; set; }

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Permanent;
    public DateTime JoinDate { get; set; }
    public DateTime? ContractEndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Financial Components
    public decimal BasicSalary { get; set; }
    public decimal PositionAllowance { get; set; }
    public decimal TransportAllowance { get; set; }
    public decimal MealAllowance { get; set; }

    [MaxLength(250)]
    public string ProfilePhotoUrl { get; set; } = "/images/avatars/default.png";

    // Navigations
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public virtual ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public virtual ICollection<OvertimeRequest> OvertimeRequests { get; set; } = new List<OvertimeRequest>();
    public virtual ICollection<MedicalClaim> MedicalClaims { get; set; } = new List<MedicalClaim>();
    public virtual ICollection<EmployeeLoan> EmployeeLoans { get; set; } = new List<EmployeeLoan>();
    public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();
}

public class WorkLocation
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int RadiusMeters { get; set; } = 150;
    public bool IsActive { get; set; } = true;
}

public class Shift
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Name { get; set; } = "Reguler Office Hours";
    public TimeSpan StartTime { get; set; } = new TimeSpan(8, 30, 0);
    public TimeSpan EndTime { get; set; } = new TimeSpan(17, 30, 0);
    public int GracePeriodMinutes { get; set; } = 15;
    public bool IsCrossDate { get; set; } = false;
}

public class AttendanceRecord
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public Guid ShiftId { get; set; }
    public virtual Shift Shift { get; set; } = null!;
    public DateTime WorkDate { get; set; }
    public DateTime? ClockInTime { get; set; }
    public double? ClockInLatitude { get; set; }
    public double? ClockInLongitude { get; set; }
    [MaxLength(250)]
    public string? ClockInPhotoUrl { get; set; }
    public DateTime? ClockOutTime { get; set; }
    public double? ClockOutLatitude { get; set; }
    public double? ClockOutLongitude { get; set; }
    [MaxLength(250)]
    public string? ClockOutPhotoUrl { get; set; }
    public int LateMinutes { get; set; }
    public int EarlyDepartureMinutes { get; set; }
    public double WorkHours { get; set; }
    public bool IsWfh { get; set; } = false;
    public bool IsFaceVerified { get; set; } = false;
    public double? FaceConfidence { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    [MaxLength(250)]
    public string? Notes { get; set; }
}

public class AttendanceCorrection
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string RequestNumber { get; set; } = string.Empty; // CORR-YYYYMM-XXX
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public DateTime TargetDate { get; set; }
    public TimeSpan CorrectedClockIn { get; set; }
    public TimeSpan CorrectedClockOut { get; set; }
    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
    [MaxLength(250)]
    public string? AttachmentUrl { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class LeaveType
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public int DefaultQuota { get; set; } = 12;
    public bool IsDeductAnnual { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class LeaveBalance
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public Guid LeaveTypeId { get; set; }
    public virtual LeaveType LeaveType { get; set; } = null!;
    public int PeriodYear { get; set; } = 2026;
    public int AllocatedQuota { get; set; } = 12;
    public int CarriedForward { get; set; } = 0;
    public int UsedQuota { get; set; } = 0;
    public int ReservedQuota { get; set; } = 0;
    public int RemainingQuota => AllocatedQuota + CarriedForward - UsedQuota - ReservedQuota;
}

public class LeaveRequest
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string RequestNumber { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public Guid LeaveTypeId { get; set; }
    public virtual LeaveType LeaveType { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
    public Guid? SubstituteEmployeeId { get; set; }
    public virtual Employee? SubstituteEmployee { get; set; }
    [MaxLength(250)]
    public string? AttachmentUrl { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class OvertimeRequest
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string RequestNumber { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public DateTime OvertimeDate { get; set; }
    public TimeSpan PlanStartTime { get; set; }
    public TimeSpan PlanEndTime { get; set; }
    public double PlanHours { get; set; }
    public TimeSpan? ActualStartTime { get; set; }
    public TimeSpan? ActualEndTime { get; set; }
    public double? ActualHours { get; set; }
    public bool IsHoliday { get; set; } = false;
    public decimal RateMultiplier { get; set; } = 1.5m;
    public decimal CalculatedAmount { get; set; }
    [Required, MaxLength(500)]
    public string TaskDescription { get; set; } = string.Empty;
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MedicalPolicy
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(20)]
    public string JobGrade { get; set; } = "G1";
    public decimal AnnualLimitEmployee { get; set; } = 15000000m;
    public decimal AnnualLimitFamily { get; set; } = 25000000m;
    public decimal DentalLimit { get; set; } = 3000000m;
    public decimal OpticalLimit { get; set; } = 2000000m;
    public bool IsActive { get; set; } = true;
}

public class MedicalEntitlement
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public Guid MedicalPolicyId { get; set; }
    public virtual MedicalPolicy MedicalPolicy { get; set; } = null!;
    public int PeriodYear { get; set; } = 2026;
    public decimal AnnualLimit { get; set; }
    public decimal UsedAmount { get; set; }
    public decimal ReservedAmount { get; set; }
    public decimal RemainingBalance => AnnualLimit - UsedAmount - ReservedAmount;
}

public class MedicalClaim
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    [Required, MaxLength(150)]
    public string PatientName { get; set; } = string.Empty;
    [MaxLength(50)]
    public string PatientRelationship { get; set; } = "Diri Sendiri";
    public DateTime ServiceDate { get; set; }
    public ClaimCategory Category { get; set; } = ClaimCategory.RawatJalan;
    [MaxLength(150)]
    public string HealthcareFacility { get; set; } = string.Empty;
    public decimal TotalReceiptAmount { get; set; }
    public decimal EligibleAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    [MaxLength(250)]
    public string? InvoiceUrl { get; set; }
    [MaxLength(250)]
    public string? EncryptedMedicalDocUrl { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.WaitingPayment;
    public DateTime? PaidAt { get; set; }
    [MaxLength(50)]
    public string? PaymentReference { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class EmployeeLoan
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string LoanNumber { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public decimal PrincipalAmount { get; set; }
    public int TenorMonths { get; set; }
    public decimal MonthlyInstallment => PrincipalAmount / (TenorMonths > 0 ? TenorMonths : 1);
    public decimal RemainingBalance { get; set; }
    [MaxLength(250)]
    public string Reason { get; set; } = string.Empty;
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public bool IsSettled { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class PayrollPeriod
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string PeriodCode { get; set; } = "2026-10";
    [Required, MaxLength(100)]
    public string Name { get; set; } = "Periode Penggajian Oktober 2026";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CutOffDate { get; set; }
    public DateTime PaymentDate { get; set; }
    public bool IsLocked { get; set; } = false;
    public DateTime? LockedAt { get; set; }
    [MaxLength(100)]
    public string? LockedBy { get; set; }

    public virtual ICollection<PayrollCalculation> Calculations { get; set; } = new List<PayrollCalculation>();
}

public class PayrollCalculation
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PayrollPeriodId { get; set; }
    public virtual PayrollPeriod PayrollPeriod { get; set; } = null!;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;

    // Pendapatan
    public decimal BasicSalary { get; set; }
    public decimal PositionAllowance { get; set; }
    public decimal TransportAllowance { get; set; }
    public decimal MealAllowance { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal ReimbursementPay { get; set; }
    public decimal GrossIncome => BasicSalary + PositionAllowance + TransportAllowance + MealAllowance + OvertimePay + ReimbursementPay;

    // Potongan BPJS
    public decimal BpjsKesehatanEmployee { get; set; } // 1%
    public decimal BpjsKesehatanCompany { get; set; }  // 4%
    public decimal BpjsTkJhtEmployee { get; set; }     // 2%
    public decimal BpjsTkJhtCompany { get; set; }      // 3.7%
    public decimal BpjsTkJpEmployee { get; set; }      // 1%
    public decimal BpjsTkJpCompany { get; set; }       // 2%
    public decimal BpjsTkJkkCompany { get; set; }      // 0.24%
    public decimal BpjsTkJkmCompany { get; set; }      // 0.3%

    // Potongan Pajak & Pinjaman
    public decimal Pph21Rate { get; set; }             // Tarif TER %
    public decimal Pph21Amount { get; set; }
    public decimal LoanDeduction { get; set; }
    public decimal AbsenceDeduction { get; set; }
    public decimal TotalDeductions => BpjsKesehatanEmployee + BpjsTkJhtEmployee + BpjsTkJpEmployee + Pph21Amount + LoanDeduction + AbsenceDeduction;

    // Bersih diterima
    public decimal NetTakeHomePay => GrossIncome - TotalDeductions;
    public bool IsFinalized { get; set; } = false;
}

public class ApprovalInstance
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string DocumentType { get; set; } = string.Empty; // Leave, Overtime, Medical, Loan
    public Guid DocumentId { get; set; }
    [Required, MaxLength(50)]
    public string DocumentNumber { get; set; } = string.Empty;
    public Guid ApplicantId { get; set; }
    public virtual Employee Applicant { get; set; } = null!;
    public int CurrentStep { get; set; } = 1;
    public Guid? CurrentApproverId { get; set; }
    public virtual Employee? CurrentApprover { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ApprovalHistory> Histories { get; set; } = new List<ApprovalHistory>();
}

public class ApprovalHistory
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApprovalInstanceId { get; set; }
    public virtual ApprovalInstance ApprovalInstance { get; set; } = null!;
    public int StepNumber { get; set; }
    public Guid ApproverId { get; set; }
    public virtual Employee Approver { get; set; } = null!;
    [Required, MaxLength(50)]
    public string Action { get; set; } = "Approved"; // Approved, Rejected, RevisionRequested
    [MaxLength(500)]
    public string? DecisionNotes { get; set; }
    public DateTime ActionTimestamp { get; set; } = DateTime.UtcNow;
}

public class Delegation
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DelegatorId { get; set; }
    public virtual Employee Delegator { get; set; } = null!;
    public Guid DelegateeId { get; set; }
    public virtual Employee Delegatee { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [MaxLength(100)]
    public string AllowedDocumentTypes { get; set; } = "ALL";
    [MaxLength(250)]
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class Asset
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string AssetCode { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = "Laptop";
    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Condition { get; set; } = "Good";
    public bool IsAssigned { get; set; } = false;
}

public class AssetAssignment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssetId { get; set; }
    public virtual Asset Asset { get; set; } = null!;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public DateTime? ReturnedDate { get; set; }
    [MaxLength(250)]
    public string? Notes { get; set; }
}

public class AuditLog
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    [MaxLength(50)]
    public string ModuleName { get; set; } = string.Empty;
    [MaxLength(50)]
    public string ActionType { get; set; } = string.Empty;
    [MaxLength(100)]
    public string EntityName { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}

public class ReimbursementClaim
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string ClaimNumber { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public DateTime ClaimDate { get; set; } = DateTime.Today;
    public decimal TotalAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.WaitingPayment;
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ReimbursementItem> Items { get; set; } = new List<ReimbursementItem>();
}

public class ReimbursementItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReimbursementClaimId { get; set; }
    public virtual ReimbursementClaim ReimbursementClaim { get; set; } = null!;
    [Required, MaxLength(50)]
    public string Category { get; set; } = "Transport"; // Transport, Tol, Parkir, Konsumsi, Akomodasi
    public DateTime ReceiptDate { get; set; }
    [MaxLength(50)]
    public string ReceiptNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(250)]
    public string? ReceiptUrl { get; set; }
}

public class BusinessTrip
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string TripNumber { get; set; } = string.Empty; // SPPD-YYYYMM-XXX
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    [Required, MaxLength(100)]
    public string DestinationCity { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public int DurationDays => Math.Max(1, (int)(ReturnDate.Date - DepartureDate.Date).TotalDays + 1);
    [Required, MaxLength(500)]
    public string Purpose { get; set; } = string.Empty;
    public decimal EstimatedBudget { get; set; }
    public decimal CashAdvanceRequested { get; set; }
    public decimal ActualExpenseSettled { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Submitted;
    public bool IsSettled { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class KpiItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public int PeriodYear { get; set; } = 2026;
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = "Strategic";
    public decimal WeightPercentage { get; set; } = 20m; // Bobot %
    [MaxLength(50)]
    public string TargetValue { get; set; } = "100%";
    [MaxLength(50)]
    public string ActualValue { get; set; } = "95%";
    public decimal AchievementPercentage { get; set; } = 95m;
    public decimal Score => (AchievementPercentage * WeightPercentage) / 100m;
}

public class OnboardingTaskItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(50)]
    public string DueSubtitle { get; set; } = "Due in 2 days";
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }
    public int SortOrder { get; set; } = 1;
}

public class Candidate
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string AppliedPosition { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Phone { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Stage { get; set; } = "Prescreen"; // Prescreen, Interview, Offered, Hired
    public decimal Rating { get; set; } = 4.5m;
    public DateTime AppliedDate { get; set; } = DateTime.Today;
}

// ─── PHASE 3 NEW ENTITIES ────────────────────────────────────────────────────

public class Notification
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Type { get; set; } = "Info"; // Info, Success, Warning, Error, Approval
    [MaxLength(250)]
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}

public class Announcement
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Content { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = "Umum"; // Umum, Kebijakan, Event, Darurat
    [MaxLength(50)]
    public string Priority { get; set; } = "Normal"; // Normal, Penting, Mendesak
    public Guid AuthorId { get; set; }
    public virtual Employee Author { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
}

public class PerformanceReview
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RevieweeId { get; set; }
    public virtual Employee Reviewee { get; set; } = null!;
    public Guid ReviewerId { get; set; }
    public virtual Employee Reviewer { get; set; } = null!;
    public int PeriodYear { get; set; } = DateTime.UtcNow.Year;
    [MaxLength(20)]
    public string PeriodHalf { get; set; } = "H1"; // H1 or H2
    // Scores 1-5
    public decimal WorkQualityScore { get; set; } = 0m;
    public decimal ProductivityScore { get; set; } = 0m;
    public decimal TeamworkScore { get; set; } = 0m;
    public decimal InitiativeScore { get; set; } = 0m;
    public decimal AttitudeScore { get; set; } = 0m;
    public decimal OverallScore => (WorkQualityScore + ProductivityScore + TeamworkScore + InitiativeScore + AttitudeScore) / 5m;
    public string OverallRating => OverallScore >= 4.5m ? "Sangat Baik" : OverallScore >= 3.5m ? "Baik" : OverallScore >= 2.5m ? "Cukup" : OverallScore >= 1.5m ? "Kurang" : "Sangat Kurang";
    [MaxLength(1000)]
    public string? ReviewerNotes { get; set; }
    [MaxLength(1000)]
    public string? DevelopmentPlan { get; set; }
    [MaxLength(50)]
    public string Status { get; set; } = "Draft"; // Draft, Submitted, Acknowledged
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
}

public class TrainingSession
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = "Technical"; // Technical, Soft Skills, Compliance, Leadership
    [MaxLength(1000)]
    public string? Description { get; set; }
    [MaxLength(100)]
    public string Trainer { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DurationHours { get; set; }
    public int MaxParticipants { get; set; } = 30;
    [MaxLength(50)]
    public string Status { get; set; } = "Planned"; // Planned, OnGoing, Completed, Cancelled
    public Guid OrganizerId { get; set; }
    public virtual Employee Organizer { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public virtual ICollection<TrainingParticipant> Participants { get; set; } = new List<TrainingParticipant>();
}

public class TrainingParticipant
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TrainingSessionId { get; set; }
    public virtual TrainingSession TrainingSession { get; set; } = null!;
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    [MaxLength(50)]
    public string Status { get; set; } = "Registered"; // Registered, Attended, Absent, Completed
    public decimal? Score { get; set; }
    [MaxLength(250)]
    public string? CertificateUrl { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}

public class EmployeeDocument
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    [Required, MaxLength(200)]
    public string DocumentName { get; set; } = string.Empty;
    [MaxLength(50)]
    public string Category { get; set; } = "Kontrak"; // Kontrak, SK, Sertifikat, Pajak, BPJS, Identitas, Lainnya
    [MaxLength(50)]
    public string FileType { get; set; } = "PDF";
    [MaxLength(500)]
    public string FileUrl { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime? ExpiryDate { get; set; }
    [MaxLength(50)]
    public string Visibility { get; set; } = "HRDOnly"; // HRDOnly, Employee, Manager
    public Guid UploadedById { get; set; }
    public virtual Employee UploadedBy { get; set; } = null!;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    [MaxLength(500)]
    public string? Notes { get; set; }
}

