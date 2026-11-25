namespace EnterpriseHRIS.Models;

public enum UserRoleType
{
    SuperAdmin,
    AdminHrd,
    Direksi,
    KepalaDepartemen,
    Staff,
    ApproverDelegasi
}

public enum EmploymentStatus
{
    Permanent,
    Contract,
    Probation,
    Resigned
}

public enum ApprovalStatus
{
    Draft,
    Submitted,
    PendingDeptHead,
    PendingDirector,
    PendingHrd,
    Approved,
    Rejected,
    RevisionRequested,
    Cancelled,
    Completed
}

public enum ClaimCategory
{
    RawatJalan,
    RawatInap,
    KonsultasiDokter,
    Obat,
    Gigi,
    Kacamata,
    Laboratorium,
    TindakanMedis
}

public enum PaymentStatus
{
    ApprovedForPayment,
    WaitingPayment,
    PartiallyPaid,
    Paid,
    PaymentFailed
}

public enum AttendanceStatus
{
    Present,
    Late,
    EarlyDeparture,
    Absent,
    OnLeave,
    Sick,
    BusinessTrip
}
