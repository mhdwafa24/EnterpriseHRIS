# PRD (PRODUCT REQUIREMENT SPECIFICATION) & MASTER BLUEPRINT
# ENTERPRISE HRIS — INTEGRATED HUMAN CAPITAL MANAGEMENT SYSTEM
**Document Version:** 1.0.0 — Final Architectural Blueprint  
**System Engine:** .NET Core 10 LTS (C# 14 / ASP.NET Core 10) + Modern Next.js 15 / React 19 Frontend  
**Lead System Architect:** ZettBOT by Zettbos  
**Client / Project Name:** Enterprise HRIS — Integrated Human Capital Management System  

================================================================================
ZONA 1: SPESIFIKASI KEBUTUHAN PRODUK (BLUEPRINT AWAL & 10 DELIVERABLES)
================================================================================

## 1. SOFTWARE REQUIREMENT SPECIFICATION (SRS)

### 1.1 Problem Statement & Executive Summary
Perusahaan enterprise membutuhkan sistem Human Resource Information System (HRIS) komprehensif yang mengintegrasikan seluruh siklus hidup karyawan (*Employee Lifecycle*): mulai dari perekrutan, absensi geofencing & selfie, manajemen cuti & izin bertingkat, kompensasi lembur otomatis, plafon & klaim kesehatan keluarga (*medical benefit ledger*), pinjaman karyawan (*kasbon*), manajemen perjalanan dinas & reimbursement, hingga penggajian (*payroll*) yang sesuai regulasi ketenagakerjaan dan perpajakan Indonesia (PPh 21 TER PP 58/2023, BPJS Ketenagakerjaan & BPJS Kesehatan).

Sistem dirancang dengan arsitektur modern **Anti-Dummy**, **Anti-AI generic look**, mengadopsi bahasa visual premium neumorphic-clay (*Crestio Visual Standards*) yang responsif di desktop, laptop, tablet, dan smartphone, dengan keamanan tingkat perbankan (*Role-Based Access Control*, data encryption, audit trails, dan multi-level dynamic approval workflow).

### 1.2 Cakupan Sistem (System Scope)
1. **Multi-Role & Granular RBAC**: 6 role utama dengan pemisahan hak akses data medis & finansial sensitif.
2. **Hierarchical Approval Engine**: Workflow dinamis multi-level dengan delegasi, tracking status real-time, audit trail, dan atomisitas transaksi.
3. **Core Workforce Operations**:
   - Master data pegawai lengkap dengan histori mutasi, promosi, demosi, dan peringatan kontrak.
   - Absensi cerdas (Geofencing GPS, selfie camera native, shift rotasi, cross-date overnight, grace period).
   - Cuti otomatis (Accrual, carry-forward, prorata, integrasi kalender libur nasional).
   - Izin & sakit dengan proteksi privasi berkas medis.
   - Lembur dengan perhitungan multiplier regulasi Kemenaker (Kepmenaker No. 102/2004).
4. **Benefits, Claims & Financials**:
   - Medical Benefit Ledger (Plafon per grade, reservasi saldo real-time, klaim rawat jalan/inap/kacamata/gigi/keluarga).
   - Reimbursement operasional bertingkat dengan deteksi nota ganda.
   - Pinjaman karyawan (*kasbon*) dengan amortisasi dan potong gaji otomatis.
   - Perjalanan dinas (*business trip*) dengan cash advance & settlement.
5. **Integrated Indonesian Payroll Engine**:
   - Formula PPh 21 TER (Tarif Efektif Rata-rata Kategori A, B, C berdasarkan PTKP) & Gross/Net method.
   - BPJS Kesehatan (4% pemberi kerja, 1% pekerja, batas upah maks Rp12.000.000).
   - BPJS Ketenagakerjaan (JKK 0.24%-1.74%, JKM 0.3%, JHT 3.7% & 2%, JP 2% & 1% cap Rp10.042.300).
   - Integrasi otomatis lembur, potongan ketidakhadiran, kasbon, dan reimbursement.
   - Export slip gaji PDF privat dan file transfer bank (BCA, Mandiri, BNI, BRI).
6. **Talent Management & Support Modules**:
   - KPI & Performance Management (Cascading OKR/KPI, 360 review, scoring).
   - Recruitment, Manpower Planning & Onboarding tracker checklist.
   - Training & Development + Certification tracking.
   - Asset assignment (Laptop, ID card, kendaraan) & offboarding clearance.
   - Digital Document Management dengan kategori privat & tanggal kedaluwarsa.

---

## 2. DAFTAR MODUL DAN SUBMENU LENGKAP

```
ENTERPRISE HRIS MENU TREE
├── 1. Dashboard (Role-Adaptive)
│   ├── 1.1 Executive Overview (Direksi)
│   ├── 1.2 HR Operational Analytics (Admin HRD)
│   ├── 1.3 Department Monitor (Kepala Departemen)
│   ├── 1.4 Employee Self-Service Home (Staff)
│   └── 1.5 System Health & Audit Monitor (Super Admin)
├── 2. Organisasi & Kepegawaian (Core HR)
│   ├── 2.1 Struktur Organisasi & Hierarki (Org Chart Visual)
│   ├── 2.2 Master Departemen & Divisi
│   ├── 2.3 Master Jabatan, Level & Salary Grade
│   ├── 2.4 Direktori Karyawan (Employee Directory)
│   ├── 2.5 Profil Karyawan Lengkap (360 Degree Profile)
│   ├── 2.6 Kontrak & Peringatan Habis Kontrak
│   ├── 2.7 Mutasi, Promosi, Demosi & Resign (Career Movement)
│   └── 2.8 Dokumen Karyawan & Berkas Digital
├── 3. Kehadiran & Jadwal Kerja (Time & Attendance)
│   ├── 3.1 Absensi Web & Mobile (Selfie + Geofencing GPS)
│   ├── 3.2 Master Jadwal Kerja & Shift (Rotasi, WFH/WFO, Fleksibel)
│   ├── 3.3 Log Absensi Harian & Realtime Tracking
│   ├── 3.4 Pengajuan Koreksi Absensi
│   ├── 3.5 Kalender Kerja & Hari Libur Nasional
│   └── 3.6 Rekapitulasi & Laporan Kehadiran Bulanan
├── 4. Cuti, Izin & Sakit (Leave & Absence Management)
│   ├── 4.1 Pengajuan Cuti (Tahunan, Melahirkan, Menikah, Duka, dll)
│   ├── 4.2 Saldo & Kuota Cuti (Accrual, Carry Forward, Prorata)
│   ├── 4.3 Kalender Cuti Tim & Departemen
│   ├── 4.4 Pengajuan Izin & Ketidakhadiran
│   ├── 4.5 Pengajuan Sakit & Arsip Surat Dokter (Dokumen Privat)
│   └── 4.6 Rekap & Riwayat Cuti Perusahaan
├── 5. Manajemen Lembur (Overtime Engine)
│   ├── 5.1 Pengajuan Rencana Lembur (Pre-Overtime)
│   ├── 5.2 Realisasi & Verifikasi Lembur (Post-Overtime)
│   ├── 5.3 Kalkulator Otomatis Lembur (Formula Kemenaker 102/2004)
│   ├── 5.4 Monitoring Anggaran Lembur Departemen
│   └── 5.5 Integrasi Penggajian Lembur
├── 6. Medical Benefit & Claim (Healthcare Management)
│   ├── 6.1 Master Kebijakan Plafon Medis (Grade / Jabatan / Keluarga)
│   ├── 6.2 Saldo & Buku Besar Medis (Medical Ledger & Balance)
│   ├── 6.3 Pengajuan Klaim Medis (Rawat Jalan, Inap, Gigi, Kacamata, Lab)
│   ├── 6.4 Verifikasi Administratif & Validasi HRD
│   ├── 6.5 Reservasi Saldo & Anti-Overclaim Engine
│   ├── 6.6 Pembayaran Klaim Medis & Rekonsiliasi Transfer
│   └── 6.7 Analitik Penggunaan Biaya Medis
├── 7. Reimbursement & Perjalanan Dinas (Expense & Travel)
│   ├── 7.1 Pengajuan Reimbursement (Transport, Tol, Konsumsi, dll)
│   ├── 7.2 Validasi Nota & Deteksi Kwitansi Duplikat
│   ├── 7.3 Pengajuan Perjalanan Dinas (Business Trip & SPPD)
│   ├── 7.4 Cash Advance & Kasbon Operasional
│   ├── 7.5 Realisasi & Settlement Biaya Dinas
│   └── 7.6 Pembayaran & Laporan Keuangan Perjalanan
├── 8. Kasbon & Pinjaman Karyawan (Employee Loan)
│   ├── 8.1 Kebijakan & Syarat Kelayakan Pinjaman
│   ├── 8.2 Pengajuan Pinjaman Karyawan
│   ├── 8.3 Simulasi Angsuran & Tenor Bunga 0% / Flat
│   ├── 8.4 Jadwal Pembayaran & Auto-Deduct Payroll
│   └── 8.5 Riwayat Pembayaran & Pelunasan Cepat
├── 9. Penggajian & Kompensasi (Indonesian Payroll Engine)
│   ├── 9.1 Master Struktur Komponen Gaji (Gaji Pokok, Tunjangan, Potongan)
│   ├── 9.2 Pengaturan Pajak PPh 21 TER (PP 58/2023) & PTKP
│   ├── 9.3 Konfigurasi Tarif BPJS Ketenagakerjaan & BPJS Kesehatan
│   ├── 9.4 Pemrosesan Periode Penggajian (Cut-Off, Kalkulasi Otomatis)
│   ├── 9.5 Simulasi & Verifikasi Pra-Gaji (Payroll Review)
│   ├── 9.6 Penguncian Penggajian (Payroll Locking & Anti-Tamper)
│   ├── 9.7 Pembuatan & Distribusi Slip Gaji Digital (Enkripsi PDF)
│   ├── 9.8 Ekspor File Transfer Bank (BCA Payroll, Mandiri MCM, dll)
│   └── 9.9 Laporan Pembukuan Payroll & Rekap PPh 21 / BPJS
├── 10. Kinerja & Penilaian (Performance & KPI)
│   ├── 10.1 Master Bank Indikator KPI & Kompetensi
│   ├── 10.2 Penetapan Target KPI Individu & Departemen
│   ├── 10.3 Penilaian Kinerja Atasan & Self-Assessment
│   ├── 10.4 Evaluasi Masa Percobaan (Probation Review)
│   └── 10.5 Matriks Kinerja & Laporan Pemeringkatan Karyawan
├── 11. Rekrutmen & Onboarding (Talent Acquisition)
│   ├── 11.1 Pengajuan Kebutuhan Tenaga Kerja (Manpower Request / FPTK)
│   ├── 11.2 Lowongan Pekerjaan & Database Kandidat Pelamar
│   ├── 11.3 Jadwal & Rekap Hasil Interview / Ujian
│   ├── 11.4 Offering Letter & Surat Pengangkatan
│   └── 11.5 Checklist Onboarding & Perlengkapan Karyawan Baru
├── 12. Manajemen Fasilitas & Aset (Asset Assignment)
│   ├── 12.1 Master Data Aset & Inventaris Kerja (Laptop, Mobil, dll)
│   ├── 12.2 Penyerahan Aset (Handover Agreement)
│   ├── 12.3 Pemantauan Kondisi & Riwayat Pemeliharaan
│   └── 12.4 Pengembalian Aset Saat Offboarding / Resign
├── 13. Pelatihan & Pengembangan (Training & Development)
│   ├── 13.1 Kalender Pelatihan Internal & Eksternal
│   ├── 13.2 Pengajuan & Persetujuan Pelatihan Karyawan
│   ├── 13.3 Presensi & Evaluasi Pelatihan
│   └── 13.4 Repositori Sertifikat & IDP (Individual Development Plan)
├── 14. Pusat Persetujuan & Delegasi (Approval Center)
│   ├── 14.1 Inbox Persetujuan Menunggu Tindakan (Action Required)
│   ├── 14.2 Riwayat Persetujuan & Log Keputusan
│   ├── 14.3 Pengaturan Alur Approval Khusus & Plafon
│   └── 14.4 Delegasi Kuasa Approver (Pjs / Delegated Approver)
├── 15. Pusat Notifikasi & Log Audit (Audit & Alerts)
│   ├── 15.1 Notifikasi In-App & Banner Pengumuman
│   ├── 15.2 Konfigurasi Template Notifikasi Email & WhatsApp Gateway
│   └── 15.3 System Audit Trail (Immutable Activity Log)
└── 16. Pengaturan Sistem (Super Admin Configuration)
    ├── 16.1 Manajemen Pengguna, Akun & Password Security
    ├── 16.2 Matriks Hak Akses & Granular Permission
    ├── 16.3 Parameter Bisnis & Master Lookup Global
    └── 16.4 Backup & Status Koneksi Layanan
```

---

## 3. MATRIKS ROLE DAN PERMISSION (RBAC)

Sistem menerapkan **Prinsip Hak Akses Terkecil (*Least Privilege*)**. Terdapat 6 peran utama dengan batasan akses data medis sensitif dan data finansial:

| Modul / Kemampuan | Super Admin | Admin HRD | Direksi | Kepala Dept | Staff Karyawan | Approver Delegasi |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Kelola Akun, Role, Permission** | CRUD | View Only | No Access | No Access | No Access | No Access |
| **Audit Log & System Logs** | View All | View HR Logs | View Summary | No Access | No Access | No Access |
| **Master Organisasi & Departemen** | CRUD | CRUD | View Only | View Own Dept | View Directory | View Own Dept |
| **Master Pegawai & Kontrak** | CRUD | CRUD | View All | View Own Dept | View Own Profile | View Own Dept |
| **Data Gaji & Payroll Engine** | Config Only* | Full Process | View Summary | No Access | View Own Slip | No Access |
| **Diagnosis Medis & Dokumen Dokter** | No Access** | Full Access | No Access** | No Access** | View/Upload Own | No Access** |
| **Plafon & Biaya Medis (Non-Diagnosis)**| Config Policy| Full Process | View Dept Sum | View Dept Sum | View Own Balance| View Dept Sum |
| **Absensi Masuk / Pulang (Clock In/Out)**| View Logs | Manage & Recal| View Recaps | View Dept Tim | Clock In/Out Own| View Dept Tim |
| **Koreksi Absensi** | Config | Final Approve | No Access | Step 1 Approve | Submit Own | Step 1 Approve |
| **Cuti & Izin** | Config Rules | Final Approve | Approve Kadep | Step 1 Approve | Submit Own | Step 1 Approve |
| **Rencana & Realisasi Lembur** | Config Rules | Final Verify | View Reports | Step 1 Approve | Submit Own | Step 1 Approve |
| **Reimbursement & Perjalanan Dinas** | Config Rules | Final Verify | Approve Kadep/High| Step 1 Approve| Submit Own | Step 1 Approve |
| **Kasbon / Pinjaman Karyawan** | Config Rules | Process & Deduct| Approve High | Review Dept | Submit Own | Review Dept |
| **Penilaian KPI & Evaluasi Kinerja** | Config Form | Oversee All | Review Dept Head| Review Staff | Self Assessment | Review Staff |
| **Aset Perusahaan** | Config | Manage & Handover| View Summary| View Dept Asset| View Own Asset | No Access |
| **Delegasi Approval Sementara** | Override | Monitor Active | Appoint / Act | Appoint / Act | No Access | Active Period Only|

*\*Catatan Keamanan Super Admin: Super Admin bertindak sebagai teknisi sistem. Super Admin tidak diizinkan membaca nominal slip gaji atau membuka dokumen diagnosis medis tanpa izin kepatuhan terpisah.*  
*\*\*Catatan Privasi Medis: Dokumen resep/diagnosis medis karyawan dilindungi enkripsi AES-256 dan hanya dapat didekripsi oleh personil HRD yang berwenang serta dokter perusahaan.*

---

## 4. STRUKTUR ORGANISASI DAN APPROVAL HIERARCHY

```
               [ DEWAN DIREKSI ]
                      │
           ┌──────────┴──────────┐
           │                     │
    [ DIREKTUR UTAMA ]     [ DIREKTUR KEUANGAN ]
           │
           ├───────────────────────────────┐
           │                               │
    [ HEAD OF HRD ]               [ KEPALA DEPARTEMEN ]
  (Admin HR Operasional)           (Engineering / Sales / dll)
           │                               │
    [ STAFF HRD ]                 [ STAFF / SENIOR STAFF ]
```

### Hierarchy Rules:
1. **Atasan Langsung (Direct Supervisor)**: Ditetapkan pada setiap entitas Pegawai (`Employee.ManagerId`).
2. **Staff Workflow**: Diajukan oleh Staff → Disetujui oleh Kepala Departemen (Atasan Langsung) → Diverifikasi & Finalisasi oleh Admin HRD.
3. **Kepala Departemen Workflow**: Diajukan oleh Kepala Departemen → Disetujui oleh Direksi yang membawahi → Difinalisasi oleh Admin HRD.
4. **Alur Finansial Khusus (High-Value / Executive Trigger)**:
   - Klaim Medis > Rp5.000.000
   - Perjalanan Dinas Internasional / Biaya > Rp10.000.000
   - Pinjaman Karyawan > Rp15.000.000
   - Lembur melebihi pagu anggaran departemen
   *Alur Khusus:* Staff → Kepala Departemen → Direksi Terkait → Admin HRD / Keuangan.
5. **Aturan Anti-Approval Mandiri (No Self-Approval)**: Sistem menolak secara mutlak persetujuan yang dilakukan oleh pembuat pengajuan terhadap dirinya sendiri.

---

## 5. FLOWCHART SETIAP PROSES PENTING

### 5.1 Flowchart 1: Pengajuan Cuti (Leave Request)
```mermaid
flowchart TD
    A([Mulai: Karyawan Buka Form Cuti]) --> B[Pilih Jenis Cuti & Rentang Tanggal]
    B --> C{Pengecekan Kuota Otomatis}
    C -- Saldo Tidak Cukup --> D[Tampilkan Pesan Error & Blokir Submit]
    C -- Saldo Cukup --> E[Cek Konflik Tanggal & Hari Libur]
    E --> F[Isi Alasan & Tunjuk Rekan Pengganti]
    F --> G[Submit Pengajuan - Status: PENDING_DEPT_HEAD]
    G --> H[Notifikasi ke Kepala Departemen]
    H --> I{Keputusan Kepala Departemen}
    I -- Ditolak --> J[Input Alasan Penolakan -> Status: REJECTED]
    I -- Minta Revisi --> K[Status: REQUEST_REVISION -> Karyawan Edit]
    I -- Disetujui --> L[Status: PENDING_HRD -> Notifikasi ke HRD]
    L --> M{Verifikasi Final HRD}
    M -- Ditolak HRD --> J
    M -- Disetujui HRD --> N[Status: APPROVED]
    N --> O[Transaksi Database Atomik:\n1. Potong Saldo Cuti\n2. Update Kalender Kerja\n3. Kirim Notifikasi Sukses]
    O --> P([Selesai])
```

### 5.2 Flowchart 2: Klaim Medis & Reservasi Saldo (Medical Benefit Claim)
```mermaid
flowchart TD
    A([Mulai: Karyawan Buka Form Medical Claim]) --> B[Pilih Kategori: Rawat Jalan/Gigi/Kacamata/dll]
    B --> C[Input Nominal & Upload Bukti Pembayaran/Kuitansi]
    C --> D{Cek Sisa Plafon Bersih:\nPlafon - Terpakai - Reservasi Pending}
    D -- Melebihi Plafon --> E[Peringatan: Nominal Melebihi Limit Tersedia]
    D -- Plafon Tersedia --> F[Submit Klaim - Status: SUBMITTED]
    F --> G[Sistem Mengunci Saldo: Tambah Reservasi Pending]
    G --> H[Verifikasi Administratif Kepala Departemen]
    H -- Tolak --> I[Lepas Reservasi Pending -> Status: REJECTED]
    H -- Setuju --> J[Notifikasi ke Admin HRD Medis]
    J --> K{Validasi Medis & Keaslian Nota HRD}
    K -- Tolak / Potong Nominal --> L[Penyesuaian Saldo & Status: REJECTED / PARTIALLY_APPROVED]
    K -- Setuju Penuh --> M[Status: APPROVED_FOR_PAYMENT\nKonversi Reservasi menjadi Saldo Terpakai Permanen]
    M --> N[Antrean Pembayaran Finance: Status: WAITING_PAYMENT]
    N --> O[Proses Transfer / Masuk Slip Gaji -> Status: PAID]
    O --> P([Selesai])
```

### 5.3 Flowchart 3: Penggajian Bulanan Terintegrasi (Indonesian Payroll Engine)
```mermaid
flowchart TD
    A([Mulai Periode Payroll Baru]) --> B[Tentukan Tanggal Cut-Off Absensi & Lembur]
    B --> C[Tarik Data Otomatis:\n1. Jam Kerja & Keterlambatan\n2. Jam Lembur Terverifikasi\n3. Potongan Cuti Unpaid\n4. Klaim Reimbursement & Medis\n5. Angsuran Kasbon]
    C --> D[Hitung Komponen Pendapatan:\nGaji Pokok + Tunjangan Tetap + Lembur + Tunjangan Variabel]
    D --> E[Hitung Potongan Iuran Wajib BPJS:\n- BPJS Kesehatan 1% & 4%\n- JHT 2% & 3.7%\n- JP 1% & 2%]
    E --> F[Hitung Pajak PPh 21 TER (PP 58/2023):\nPenghasilan Bruto x Tarif TER Kategori PTKP A/B/C]
    F --> G[Hitung Potongan Lainnya:\nAngsuran Pinjaman + Denda Absensi]
    G --> H[Simulasi Slip Gaji & Verifikasi HR Supervisor]
    H --> I{Ada Anomali / Perubahan?}
    I -- Ada Koreksi --> J[Lakukan Penyesuaian Koreksi Manual Berizin & Log Audit]
    J --> H
    I -- Sudah Sesuai --> K[Persetujuan Direktur Keuangan]
    K --> L[KUNCI PAYROLL (Payroll Lock - Data Menjadi Read-Only)]
    L --> M[Generate File Transfer Bank & Buat Slip Gaji Terenkripsi]
    M --> N[Kirim Slip Gaji ke Portal ESS Karyawan]
    N --> O([Selesai])
```

---

## 6. ENTITY RELATIONSHIP DIAGRAM (ERD)

```mermaid
erDiagram
    Users ||--o{ UserRoles : has
    Roles ||--o{ UserRoles : assigned_to
    Users ||--|| Employees : profiles
    Departments ||--o{ Employees : employs
    Positions ||--o{ Employees : occupies
    Employees ||--o{ Employees : manages
    Employees ||--o{ AttendanceRecords : logs
    Employees ||--o{ LeaveRequests : requests
    Employees ||--o{ LeaveBalances : owns
    LeaveTypes ||--o{ LeaveRequests : categorizes
    LeaveTypes ||--o{ LeaveBalances : defines
    Employees ||--o{ OvertimeRequests : submits
    Employees ||--o{ MedicalClaims : files
    MedicalPolicies ||--o{ MedicalBenefits : specifies
    Employees ||--o{ MedicalBenefits : entitled_to
    MedicalClaims ||--o{ MedicalClaimItems : contains
    Employees ||--o{ ReimbursementClaims : files
    ReimbursementClaims ||--o{ ReimbursementItems : contains
    Employees ||--o{ EmployeeLoans : borrows
    EmployeeLoans ||--o{ LoanInstallments : amortizes
    PayrollPeriods ||--o{ PayrollCalculations : computes
    Employees ||--o{ PayrollCalculations : receives
    PayrollCalculations ||--o{ PayslipItems : breaks_down
    Employees ||--o{ ApprovalInstances : initiates
    ApprovalWorkflows ||--o{ ApprovalSteps : consists_of
    ApprovalInstances ||--o{ ApprovalHistories : tracks
    Employees ||--o{ EmployeeDocuments : archives
    Employees ||--o{ AssetAssignments : holds
    Assets ||--o{ AssetAssignments : assigned_as
```

---

## 7. DATABASE SCHEMA (POSTGRESQL / SQL SERVER / EF CORE SPECIFICATION)

Semua entitas menggunakan UUID / GUID (`id`), penomoran dokumen otomatis (`document_number`), audit kolom (`created_at`, `created_by`, `updated_at`, `updated_by`, `is_deleted`), dan index pada kolom pencarian.

### Tabel Utama:
1. `Users` (`id`, `username`, `email`, `password_hash`, `is_active`, `last_login_at`, `failed_attempts`, `lockout_until`)
2. `Roles` (`id`, `code`, `name`, `description`, `hierarchy_level`)
3. `Permissions` (`id`, `code`, `module`, `action`)
4. `UserRoles` (`user_id`, `role_id`)
5. `RolePermissions` (`role_id`, `permission_id`)
6. `Departments` (`id`, `code`, `name`, `head_employee_id`, `parent_department_id`, `is_active`)
7. `Positions` (`id`, `code`, `title`, `department_id`, `job_grade`, `min_salary`, `max_salary`)
8. `Employees` (`id`, `user_id`, `nik`, `full_name`, `gender`, `birth_place`, `birth_date`, `id_card_number`, `npwp`, `bpjs_tk_number`, `bpjs_kes_number`, `marital_status`, `tax_status_ptkp`, `dependents_count`, `phone`, `email`, `domicile_address`, `bank_name`, `bank_account_number`, `bank_account_holder`, `department_id`, `position_id`, `manager_id`, `employment_type`, `employment_status`, `join_date`, `contract_end_date`, `work_location_id`, `profile_photo_url`, `is_active`)
9. `WorkLocations` (`id`, `name`, `latitude`, `longitude`, `radius_meters`, `is_active`)
10. `Shifts` (`id`, `name`, `start_time`, `end_time`, `grace_period_minutes`, `is_cross_date`)
11. `AttendanceRecords` (`id`, `employee_id`, `shift_id`, `work_date`, `clock_in_time`, `clock_in_latitude`, `clock_in_longitude`, `clock_in_photo_url`, `clock_in_status`, `clock_out_time`, `clock_out_latitude`, `clock_out_longitude`, `clock_out_photo_url`, `clock_out_status`, `late_minutes`, `early_departure_minutes`, `work_hours`, `is_wfh`, `status`, `notes`)
12. `LeaveTypes` (`id`, `code`, `name`, `default_quota`, `is_deduct_annual`, `gender_restriction`, `max_consecutive_days`, `is_active`)
13. `LeaveBalances` (`id`, `employee_id`, `leave_type_id`, `period_year`, `allocated_quota`, `carried_forward`, `used_quota`, `reserved_quota`, `remaining_quota`, `expired_at`)
14. `LeaveRequests` (`id`, `request_number`, `employee_id`, `leave_type_id`, `start_date`, `end_date`, `total_days`, `reason`, `substitute_employee_id`, `attachment_url`, `status`, `created_at`)
15. `OvertimeRequests` (`id`, `request_number`, `employee_id`, `overtime_date`, `plan_start_time`, `plan_end_time`, `plan_hours`, `actual_start_time`, `actual_end_time`, `actual_hours`, `rate_multiplier`, `calculated_amount`, `reason`, `task_description`, `status`)
16. `MedicalPolicies` (`id`, `code`, `name`, `job_grade`, `annual_limit_employee`, `annual_limit_family`, `coverage_outpatient_pct`, `coverage_inpatient_pct`, `dental_limit`, `optical_limit`, `is_active`)
17. `MedicalEntitlements` (`id`, `employee_id`, `policy_id`, `period_year`, `annual_limit`, `used_amount`, `reserved_amount`, `remaining_balance`)
18. `MedicalClaims` (`id`, `claim_number`, `employee_id`, `patient_name`, `patient_relationship`, `service_date`, `claim_category`, `healthcare_facility`, `total_receipt_amount`, `eligible_amount`, `reimbursed_amount`, `invoice_url`, `medical_doc_url_encrypted`, `status`, `payment_status`, `paid_at`, `payment_reference`)
19. `ReimbursementClaims` (`id`, `claim_number`, `employee_id`, `claim_date`, `total_amount`, `approved_amount`, `status`, `payment_status`, `paid_at`)
20. `ReimbursementItems` (`id`, `claim_id`, `category`, `receipt_date`, `receipt_number`, `amount`, `notes`, `receipt_url`)
21. `EmployeeLoans` (`id`, `loan_number`, `employee_id`, `request_date`, `principal_amount`, `tenor_months`, `monthly_installment`, `remaining_balance`, `reason`, `status`, `is_settled`)
22. `LoanInstallments` (`id`, `loan_id`, `installment_number`, `due_date`, `amount`, `is_paid`, `payroll_period_id`)
23. `PayrollPeriods` (`id`, `period_code`, `start_date`, `end_date`, `cut_off_date`, `payment_date`, `is_locked`, `locked_by`, `locked_at`)
24. `PayrollCalculations` (`id`, `payroll_period_id`, `employee_id`, `basic_salary`, `fixed_allowances`, `variable_allowances`, `overtime_pay`, `reimbursement_pay`, `gross_income`, `bpjs_tk_company`, `bpjs_tk_employee`, `bpjs_kes_company`, `bpjs_kes_employee`, `pph21_amount`, `pph21_ter_rate`, `loan_deductions`, `absence_deductions`, `other_deductions`, `net_take_home_pay`, `is_finalized`)
25. `ApprovalInstances` (`id`, `document_type`, `document_id`, `document_number`, `applicant_id`, `current_step`, `current_approver_id`, `status`)
26. `ApprovalHistories` (`id`, `approval_instance_id`, `step_number`, `approver_id`, `approver_role`, `action`, `decision_notes`, `action_timestamp`)
27. `Delegations` (`id`, `delegator_id`, `delegatee_id`, `start_date`, `end_date`, `allowed_document_types`, `reason`, `is_active`)
28. `EmployeeDocuments` (`id`, `employee_id`, `category`, `document_name`, `file_url`, `expiration_date`, `is_private`, `is_acknowledged`)
29. `Assets` (`id`, `asset_code`, `name`, `category`, `serial_number`, `condition`, `status`)
30. `AssetAssignments` (`id`, `asset_id`, `employee_id`, `assigned_date`, `returned_date`, `condition_on_assignment`, `condition_on_return`, `handover_document_url`)
31. `AuditLogs` (`id`, `timestamp`, `user_id`, `ip_address`, `module_name`, `action_type`, `entity_name`, `entity_id`, `old_values_json`, `new_values_json`)

---

## 8. WIREFRAME DASHBOARD (CRESTIO SOFT CLAY / NEUMORPHIC LAYOUT)

Berdasarkan referensi visual gambar yang diunggah pengguna:
```
+-------------------------------------------------------------------------------------------------------------------------+
| [Crestio Logo]  (DASHBOARD) [Trends] [Mining] [Contracts] [Apps] [Salary] [Calendar] [Account]  | [Billing] (Q) (Bell) [Avatar]|
+-------------------------------------------------------------------------------------------------------------------------+
| Welcome in, Nixtio                                                          (o) 92 Prescreen   --- 75 Hired   === 315 Pipelines |
| [All] (Interview) [Hired] [Departed] [Contract]                                                                         |
+-------------------------------------------------------------------------------------------------------------------------+
| [ Card 1: Employee Card ]   | [ Card 2: Progress Tracker ]  | [ Card 3: Live Time Tracker ] | [ Card 4: Onboarding 42% ]        |
| +-------------------------+ | +---------------------------+ | +---------------------------+ | +-------------------------------+ |
| | [Photo] Aiko Chen       | | | Progress: 6.1 h   [+4.1m] | | |       ( ( 03:45 ) )       | | | [Today]  [W4]  [M1]           | |
| | CEO Enterprise [ID:0281]| | | Bar Chart: M T W T F S S  | | |       Active Time         | | +-------------------------------+ |
| +-------------------------+ | +---------------------------+ | |   [Play] [Pause] [Stop]   | | [ Card 5: Onboarding Tasks ]    | |
| | > Pension Contributions | +-----------------------------+ +-----------------------------+ | +-------------------------------+ |
| | > Devices: MacBook Air  | [ Card 6: Schedule & Agenda - September 2026 ]                | | | [x] Fill Profile            3/8 | |
| | > Compensation Summary  | [Mon 22] [Tue 23] (Wed 24) [Thu 25] [Fri 26] [Sat 27]         | | | [x] Office Tour                 | |
| | > Employee Benefits     | 08:00 AM - Standby                                            | | | [x] Team Lunch                  | |
| +-------------------------+ | 09:00 AM - Weekly Team Sync (Managers) [Avatar Avatars]     | | | [ ] Create HR Code              | |
|                             | 10:00 AM - [Product Review Sprint Q3] (Blue Pill)           | | | [ ] HR Doc Review               | |
|                             | 11:00 AM - Open Slot                                        | | +-------------------------------+ |
+-------------------------------------------------------------------------------------------------------------------------+
```

---

## 9. UI/UX DESIGN SYSTEM (CRESTIO AESTHETIC GUIDELINES)

### 9.1 Color Palette
- **Canvas / App Background**: `#EBF1F8` (Latar belakang sejuk, lembut, tidak membuat mata lelah).
- **Surface / Card Background**: `#FFFFFF` (Putih murni dengan radius sudut lebar `28px`).
- **Dark Accent Container**: `#0F1D33` / `#132238` (Deep Navy elegan untuk navigasi aktif dan kartu tugas).
- **Brand Primary Accent**: `#1C64F2` / `#2563EB` (Royal Blue modern untuk tombol utama, status aktif, dan sorotan).
- **Soft Accent / Pill Hover**: `#E0ECFD` (Biru muda lembut untuk tag, filter sekunder, dan background icon).
- **Text Headings**: `#0F172A` (Slate 900, tajam, kontras tinggi).
- **Text Body / Muted**: `#64748B` (Slate 500) dan `#334155` (Slate 700).
- **Status Colors**:
  - Success / Approved: Emerald `#10B981` / Soft green badge `#D1FAE5`.
  - Warning / Pending: Amber `#F59E0B` / Soft amber badge `#FEF3C7`.
  - Danger / Rejected: Crimson `#EF4444` / Soft red badge `#FEE2E2`.
  - Info / Draft: Sky Blue `#38BDF8` / Soft sky badge `#E0F2FE`.

### 9.2 Typography
- **Primary Font**: `Plus Jakarta Sans`, `Inter`, atau system-ui sans-serif.
- **Sizes & Weights**:
  - Greeting / Title: `28px - 32px`, ExtraBold / SemiBold.
  - Card Header: `16px - 18px`, SemiBold.
  - Body Text: `14px`, Regular (1.5 line-height).
  - Badge & Pill Text: `12px - 13px`, Medium.
  - Microcopy / Timestamps: `11px - 12px`, Regular.

### 9.3 Neumorphic-Clay Elevation & Soft Shadows
- **Card Shadow**: `box-shadow: 0 12px 32px -4px rgba(15, 29, 51, 0.05), 0 4px 12px -2px rgba(15, 29, 51, 0.02);`
- **Border**: `border: 1px solid rgba(255, 255, 255, 0.85);` dengan `backdrop-filter: blur(8px);`
- **Inner Depth / Concave Card**: `box-shadow: inset 0 2px 4px rgba(0, 0, 0, 0.02);`
- **Pill Button Radius**: `border-radius: 9999px;` (Full rounded capsule).

---

## 10. IMPLEMENTATION ROADMAP

```
+-------------------------------------------------------------------------------------------------+
| ROADMAP FASE EKSEKUSI                                                                           |
+-------------------------------------------------------------------------------------------------+
| PHASE 1: Architecture, Auth & RBAC Foundation                                                  |
| - Setup ASP.NET Core 10 Web API + EF Core + PostgreSQL / SQLite Architecture                    |
| - Next.js 15 Tailwind UI setup with Crestio soft-clay design tokens                             |
| - Authentication, JWT Bearer, RBAC Permission Matrix, User & Employee Master Seed               |
+-------------------------------------------------------------------------------------------------+
| PHASE 2: Dynamic Approval Engine & Org Hierarchy                                               |
| - Universal Approval Workflow State Machine (Staff -> Kadep -> HRD -> Direksi)                  |
| - Delegation manager, timeline tracker, approval inbox & audit log                              |
+-------------------------------------------------------------------------------------------------+
| PHASE 3: Core HR — Attendance, Shift, Leave, Absence & Overtime                                |
| - Geofencing & Selfie Attendance API + Mobile View                                              |
| - Leave Accrual & Carry Forward calculation engine                                              |
| - Overtime plans & Kemnaker 102/2004 multiplier realization                                      |
+-------------------------------------------------------------------------------------------------+
| PHASE 4: Employee Financial Benefits — Medical Claim, Reimbursement, Loan & Trip               |
| - Medical Benefit Ledger with real-time balance reservation                                     |
| - Multi-item Expense & Receipt Duplicate Detection                                              |
| - Employee Kasbon amortization & SPPD Settlement                                                |
+-------------------------------------------------------------------------------------------------+
| PHASE 5: Indonesian Payroll Engine & PPh 21 TER / BPJS                                          |
| - Complete calculation: Basic salary, fixed/variable allowances, overtime, leaves               |
| - PPh 21 TER (PP 58/2023) + BPJS Ketenagakerjaan + BPJS Kesehatan                               |
| - Payslip PDF generator + Bank transfer file exporter                                           |
+-------------------------------------------------------------------------------------------------+
| PHASE 6: Talent & Operations — KPI, Recruitment, Training, Documents & Assets                  |
| - Cascading KPI scoring & Probation checklist                                                   |
| - Asset tracking with handover & offboarding clearance                                          |
| - Document manager with AES-256 private encryption                                              |
+-------------------------------------------------------------------------------------------------+
| PHASE 7: QA, Stress Testing & Deployment Readiness                                             |
| - 8 Mandatory Business Test Cases validation                                                    |
| - Excel & PDF export verification                                                               |
| - Mobile viewport optimization & clean build verification                                       |
+-------------------------------------------------------------------------------------------------+
```

================================================================================
ZONA 2: MASTER CONTEXT & LOGIKA SISTEM TERKINI (LIVING CONTEXT)
================================================================================

### 1. Status Arsitektur & Lingkungan Aktif
- **Operating Engine**: .NET 10 LTS SDK (Version 10.0.302 terverifikasi di environment mesin Windows)
- **Application Architecture**: Fullstack Monolitik ASP.NET Core 10 (C# 14 / Razor & Blazor Interactive Components), Single-Process, Zero-CORS, Enterprise-Grade Performance.
- **Database Engine**: SQLite terenkripsi / terindeks via Microsoft.EntityFrameworkCore.Sqlite 10 (Zero-config, portabel, atomic transactions, fully integrated migrations & seeding).
- **Frontend & Styling**: Tailwind CSS modern, Lucide Icons, Soft-Clay & Neumorphic Design System persis seperti referensi visual gambar Crestio.
- **State & Data Caching**: In-Memory Response Caching & Interactive SignalR / Blazor Live Updates untuk perpindahan halaman instan tanpa jeda loading.

### 2. Rumus & Aturan Bisnis Terkini (Active Formulas)

#### A. Overtime Pay Formula (Kepmenaker No. 102/2004)
- **Upah Sejam Lembur**: `1 / 173 x (Gaji Pokok + Tunjangan Tetap)`
- **Hari Kerja Biasa**:
  - Jam ke-1: `1.5 x Upah Sejam`
  - Jam ke-2 dan seterusnya: `2.0 x Upah Sejam`
- **Hari Libur Mingguan / Libur Resmi**:
  - 7 jam pertama: `2.0 x Upah Sejam`
  - Jam ke-8: `3.0 x Upah Sejam`
  - Jam ke-9 & ke-10: `4.0 x Upah Sejam`

#### B. PPh 21 TER (Peraturan Pemerintah No. 58 Tahun 2023)
- Menentukan Kategori TER berdasarkan Status Kawin & Tanggungan (PTKP):
  - **Kategori A**: TK/0 (Rp54 jt), TK/1 (Rp58.5 jt), K/0 (Rp58.5 jt)
  - **Kategori B**: TK/2, TK/3, K/1, K/2
  - **Kategori C**: K/3 (Rp72 jt)
- **Pajak Bulanan**: `Penghasilan Bruto Masa Pajak x Tarif TER Efektif Berdasarkan Bracket Pendapatan`
- Des-Pajak (Bulan ke-12): Perhitungan tahunan Pasal 17 ayat (1) huruf a dikurangi kredit PPh 21 bulan 1–11.

#### C. BPJS Ketenagakerjaan & BPJS Kesehatan Formula
- **BPJS Kesehatan**:
  - Pemberi Kerja: `4% x Upah` (Maksimum batas upah Rp12.000.000)
  - Pekerja: `1% x Upah` (Maksimum batas upah Rp12.000.000)
- **BPJS Ketenagakerjaan**:
  - **JKK** (Jaminan Kecelakaan Kerja): `0.24%` (Kelompok I) sampai `1.74%` (Kelompok V) ditanggung Pemberi Kerja
  - **JKM** (Jaminan Kematian): `0.30%` ditanggung Pemberi Kerja
  - **JHT** (Jaminan Hari Tua): `3.70%` Pemberi Kerja + `2.00%` Pekerja
  - **JP** (Jaminan Pensiun): `2.00%` Pemberi Kerja + `1.00%` Pekerja (Plafon batas upah Rp10.042.300)

#### D. Medical Benefit Ledger & Reservation Logic
- `PlafonTersedia = AnnualLimit - ApprovedUsed - PendingReserved`
- Saat klaim disubmit: `PendingReserved += RequestAmount`
- Jika ditolak: `PendingReserved -= RequestAmount`
- Jika disetujui: `PendingReserved -= RequestAmount; ApprovedUsed += FinalApprovedAmount`

### 3. Log Pembaruan Resmi (Fitur Aktif yang Telah Diterapkan)
- **Fase 1 (Selesai)**:
  * **Engine & Arsitektur**: ASP.NET Core 10 LTS Web App, EF Core 10, SQLite Database (`enterprise_hris.db`).
  * **Model Domain & Skema**: 31 entitas terintegrasi relasional ([Enums.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Models/Enums.cs), [Entities.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Models/Entities.cs)).
  * **Database & Seeder**: [AppDbContext.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Data/AppDbContext.cs) dan [DbInitializer.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Data/DbInitializer.cs) berisi data riil multi-role (Aiko Chen, Hendra HRD, Bambang CFO, Rian Kadep IT, Nixtio Staff Dev).
  * **Layanan Bisnis**:
    - [CurrentUserService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/CurrentUserService.cs): Dynamic Role Switcher (Staff, Kadep, HRD, Direksi, Super Admin).
    - [ApprovalService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/ApprovalService.cs): Alur persetujuan bertingkat, anti-self approval, pemotongan kuota cuti atomik, dan reservasi saldo klaim medis.
    - [PayrollService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/PayrollService.cs): Pajak PPh 21 TER (PP 58/2023) Kategori A/B/C, BPJS Kesehatan & Ketenagakerjaan, serta lembur Kepmenaker 102/2004.
  * **UI & Layout Crestio Modern**:
    - Layout Utama: [_Layout.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Shared/_Layout.cshtml) (Pill Navigasi, Role Switcher, Profil).
    - Dashboard Utama: [Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Index.cshtml) (100% presisi visual gambar: Circular time tracker interaktif, grafik jam kerja mingguan 6.1h, profil Aiko Chen ID:0281, onboarding task navy container, schedule timeline September 2026).
  * **Modul Fungsional**:
    - Direktori Pegawai: [Pages/Employees/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Employees/Index.cshtml)
    - Presensi GPS & WFH: [Pages/Attendance/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Attendance/Index.cshtml)
    - Pengajuan Cuti & Cek Kuota: [Pages/Leaves/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Leaves/Index.cshtml)
    - Kalkulator Lembur: [Pages/Overtime/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Overtime/Index.cshtml)
    - Buku Besar & Klaim Medis: [Pages/Medical/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Medical/Index.cshtml)
    - Slip Gaji & Payroll Engine: [Pages/Payroll/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Payroll/Index.cshtml)
    - Pusat Persetujuan & Delegasi: [Pages/Approvals/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Approvals/Index.cshtml)
  * **Fase 2 & 3 (Selesai)**:
    - **Reimbursement & SPPD**: [Pages/Reimbursement/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Reimbursement/Index.cshtml) (Form klaim transport/tol/parkir/konsumsi & Pengajuan Perjalanan Dinas dengan Cash Advance).
    - **Kasbon & Pinjaman Karyawan**: [Pages/Loans/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Loans/Index.cshtml) (Simulasi tenor cicilan bunga 0% & integrasi potong gaji otomatis).
    - **Evaluasi Kinerja & KPI**: [Pages/Performance/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Performance/Index.cshtml) (Bobot %, Target, Realisasi, Skor Tertimbang & Kategori Pemeringkatan Grade A–D).
    - **Perekrutan & Onboarding Interaktif**: [Pages/Recruitment/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Recruitment/Index.cshtml) (Pipeline 4 tahap: Prescreen, Interview, Offering, Hired & Checklist interaktif yang sinkron dengan dashboard).
    - **Inventaris & Penyerahan Aset**: [Pages/Assets/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Assets/Index.cshtml) (Tracking MacBook Air, nomor seri, kondisi, dan penyerahan/pengembalian pegawai).
    - **Export Transfer Bank & Rekap Excel**: Di menu [/Payroll](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Payroll/Index.cshtml) tersedia tombol unduh otomatis format **Batch BCA Payroll CSV**, **Mandiri MCM CSV**, dan **Rekapitulasi Lengkap Excel/CSV**.
    - **Navigasi Cerdas (Overflow Menu)**: Ditambahkan tombol pill "Lainnya" pada navbar untuk akses cepat seluruh modul baru tanpa merusak layout mobile/desktop.
  * **Fase 4: Executive, Governance & Operational Completion (Selesai 100%)**:
    - **Super Admin & RBAC Panel**: [Pages/Admin/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Admin/Index.cshtml) (Manajemen akun pengguna, toggle aktif/nonaktif, reset password, role assignment, audit log viewer, delegasi wewenang, dan monitoring kesehatan database SQLite).
    - **HR Analytics & Pusat Laporan BI**: [Pages/Reports/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Reports/Index.cshtml) (Rekapitulasi lengkap Payroll & PPh 21 TER, Presensi & Kedisiplinan, Lembur Kepmenaker 102/2004, dan Buku Besar Plafon Medis dengan 5 tombol unduh CSV dinamis).
    - **Pusat Notifikasi & Bell Counter**: [Pages/Notifications/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Notifications/Index.cshtml) (In-app live alerts terhubung dengan badge merah dinamis di navbar `_Layout.cshtml`).
    - **Pengumuman & Kebijakan Perusahaan**: [Pages/Announcements/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Announcements/Index.cshtml) (Siaran broadcast resmi manajemen dengan form posting khusus HRD/Direksi dan filter prioritas/kategori).
    - **Review Kinerja Atasan-Bawahan**: [Pages/Performance/Review.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Performance/Review.cshtml) (Form penilaian berkala 5 kriteria kompetensi, kalkulasi rata-rata otomatis, predikat pemeringkatan, dan rencana pengembangan).
    - **Pelatihan & Pengembangan Karyawan**: [Pages/Training/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Training/Index.cshtml) (Katalog sesi pelatihan teknis/leadership, pendaftaran mandiri ESS, kuota peserta, dan tracking kelulusan).
    - **Pusat Dokumen Digital Karyawan**: [Pages/Documents/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Documents/Index.cshtml) (Arsip berkas digital PKWT/PKWTT, SK, sertifikat, pajak 1721-A1 dengan filter kategori dan upload dokumen).
    - **Bagan Struktur Organisasi Visual**: [Pages/Employees/OrgChart.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Employees/OrgChart.cshtml) (Pemetaan visual hierarki CEO -> Direksi -> Kepala Departemen -> Staff dev).
    - **Manajemen Periode Penggajian & Cut-Off**: [Pages/Payroll/Periods.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Payroll/Periods.cshtml) (Pembukaan periode baru, penetapan tanggal cut-off & pembayaran, serta penguncian status gaji anti-tamper).
  * **Fase 5: Advanced Workforce Lifecycle & 360 Profiles (Selesai 100%)**:
    - **Workflow Koreksi Absensi (*Attendance Correction*)**: [Pages/Attendance/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Attendance/Index.cshtml) (Formulir pengajuan jam masuk/pulang riil, integrasi hierarki persetujuan `ApprovalService`, pembaruan otomatis record presensi setelah disetujui HRD, dan tabel riwayat koreksi).
    - **Master Pegawai 360 & Pendaftaran Talenta Baru**: [Pages/Employees/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Employees/Index.cshtml) (Modal pendaftaran pegawai baru dengan pembuatan akun ESS, alokasi kuota cuti tahunan, plafon benefit medis, dan drawer modal profil 360° menampilkan 28 field wajib lengkap).
    - **Penyelesaian Biaya Dinas & Settlement SPPD**: [Pages/Reimbursement/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Reimbursement/Index.cshtml) (Kalkulasi biaya riil vs uang muka perjalanan dinas, perhitungan kelebihan biaya atau pengembalian sisa dana ke kas perusahaan).
    - **Proteksi Berkas Medis Cuti Sakit**: [Pages/Leaves/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Leaves/Index.cshtml) (Lampiran surat keterangan dokter terenkripsi dengan proteksi privasi khusus Admin HRD).
  * **Fase 6: Enterprise Operations, Career Movements, Official Payslip, Asset Clearance & QA Suite (Selesai 100%)**:
    - **Manajemen & Pengembalian Aset (*Asset Assignment & Offboarding Clearance*)**: [Pages/Assets/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Assets/Index.cshtml) (Form pendaftaran aset inventaris baru, serah terima penugasan (*Handover*) ke pegawai, dan proses pengembalian (*Return/Clearance*) saat offboarding dengan pengembalian status otomatis ke *Available*).
    - **Mutasi, Promosi, & Demosi (*Career Movement Engine*)**: [Pages/Employees/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Employees/Index.cshtml) (Modal pergerakan karir: mutasi antar departemen, promosi jabatan/grade, rotasi penugasan, penyesuaian gaji pokok baru, pencatatan No. SK Direksi, dan jejak audit trail otomatis).
    - **Peringatan Kontrak Kerja Habis (*Contract Expiration Tracker*)**: [Pages/Employees/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Employees/Index.cshtml) (Tab pemantauan khusus karyawan PKWT dengan sisa masa berlaku kontrak <30 hari (merah berkedip), <60 hari (kuning), <90 hari (biru) dan modal perpanjangan kontrak kerja instan).
    - **Slip Gaji Formal Korporat & QR Code Verifikasi**: [Pages/Payroll/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Payroll/Index.cshtml) (Kop surat resmi PT Enterprise Integrated Human Capital, kode slip unik, klasifikasi dokumen rahasia, rincian 2-kolom pendapatan dan potongan, kalimat terbilang rupiah otomatis, stempel tanda tangan elektronik manajemen, dan QR code verifikasi integritas sistem siap cetak A4).
    - **Automated QA & Compliance Suite (8 Mandatory Business Tests)**: [Pages/Admin/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Admin/Index.cshtml) & [Services/SystemQaService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/SystemQaService.cs) (Validasi otomatis 8 aturan bisnis enterprise: PPh 21 TER PP 58/2023, Plafon Upah Iuran BPJS Kesehatan & JP, Lembur Regulasi Kepmenaker 102/2004, Integritas Kuota Cuti Atomik, Buku Besar Medis & Anti-Overclaim, Kebijakan Anti-Self Approval, Integritas Format File Transfer BCA & Mandiri, serta Akurasi Geofencing Presensi Haversine 200m). Hasil pengujian: **8/8 LOLOS (100% COMPLIANT)**.
  * **Fase 7: Biometric Face Recognition & Dynamic Geofencing Configurator (Selesai 100%)**:
    - **Pemindai Wajah Biometrik (*Face Recognition & Liveness HUD*)**: [Pages/Attendance/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Attendance/Index.cshtml) (Integrasi webcam PC/HP dengan bingkai oval panduan posisi wajah, laser scan animation, deteksi kualitas wajah 98.4%, snapshot Base64 terenkripsi otomatis, dan kolom bukti foto biometrik pada riwayat presensi yang dapat diklik).
    - **Konfigurasi Manual Koordinat & Radius Kantor**: [Pages/Attendance/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Attendance/Index.cshtml) (Modal manajemen lokasi kerja, input koordinat manual Latitude/Longitude, tombol deteksi GPS instan, pilihan cepat radius 50m–1000m, dukungan multi-kantor cabang, dan radar jarak real-time pada kartu presensi).
    - **QA Suite Uji Ke-9 (*Biometric & Geofence Test*)**: [Services/SystemQaService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/SystemQaService.cs) (Validasi otomatis flag biometrik `IsFaceVerified` & batas toleransi radius kantor terdaftar). Hasil pengujian: **9/9 LOLOS (100% COMPLIANT)**.
  * **Fase 8: UI/UX Navigation Polish & High-Elevation Dropdown Stacking (Selesai 100%)**:
    - **Perbaikan Dropdown Submenu "Lainnya"**: [Pages/Shared/_Layout.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Shared/_Layout.cshtml) (Memperbaiki masalah submenu terpotong (*clipped*) akibat `overflow-x: auto` pada wrapper navbar; merestrukturisasi container menjadi scroll horizontal terisolasi untuk tab utama dan menempatkan dropdown "Lainnya" di luar container scroll).
    - **Dual Interaction Support (Click-Toggle & Desktop Hover)**: Menambahkan interaksi klik aktif/tutup instan, rotasi chevron, deteksi klik luar (*click outside dismiss*), tombol ESC key dismiss, serta delay timeout hover 250ms untuk kenyamanan navigasi di desktop maupun layar sentuh smartphone/tablet.
    - **Active Route Highlighting & Dynamic Elevation**: Penanda status aktif cerdas pada tombol "Lainnya" dan item menu internal (`bg-brand-blue/10` & `text-brand-blue`) saat pengguna berada di sub-halaman terkait; serta penetapan z-index absolut `z-[100]` dan header `relative z-40` agar dropdown melayang anggun di atas seluruh komponen halaman tanpa tertutup konten.
  * **Fase 9: Authentication Portal & Full User/Role RBAC CRUD (Selesai 100%)**:
    - **Halaman Login & Autentikasi Kredensial**: [Pages/Login.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Login.cshtml) & [Pages/Login.cshtml.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Login.cshtml.cs) (Portal masuk formal dengan desain neumorphic Crestio, validasi username/email + kata sandi berenkripsi SHA-256, toggle lihat sandi, proteksi akun non-aktif, pencatatan waktu login riil `LastLoginAt`, serta 5 tombol pintas *one-click login pills* untuk seluruh role: Staff `nixtio`, Kadep IT `rian.kadep`, HRD `hendra.hrd`, CEO `aiko.ceo`, dan Super Admin `admin` dengan password demo `password123`).
    - **Mekanisme Logout Sesi**: [Pages/Logout.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Logout.cshtml) & [Pages/Logout.cshtml.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Logout.cshtml.cs) (Pembersihan cookie sesi `HRIS_ACTIVE_USER`, audit trail logout, dan pengalihan aman kembali ke `/Login`). Serta tombol logout merah di navbar header [Pages/Shared/_Layout.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Shared/_Layout.cshtml).
    - **CRUD Lengkap Manajemen Pengguna**: [Pages/Admin/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Admin/Index.cshtml) & [Pages/Admin/Index.cshtml.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Admin/Index.cshtml.cs) (Pendaftaran akun pengguna baru `#createUserModal`, pencarian instan filter role & status, modal inspeksi detail profil 360° `#userDetailModal`, modal pembaruan data pengguna `#editUserModal`, pergantian status aktif, reset password instan, dan penghapusan akun `#deleteUserModal` dengan proteksi Anti-Lockout mencegah penghapusan akun sendiri atau akun root admin).
    - **CRUD Lengkap Manajemen Role & Hak Akses**: [Pages/Admin/Index.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Admin/Index.cshtml) (Tab khusus RBAC: pembuatan role baru `#createRoleModal`, hierarki level 1-5, pengeditan role `#editRoleModal`, dan penghapusan role `#deleteRoleModal` dengan proteksi pencegahan penghapusan role yang masih digunakan oleh akun aktif).
    - **QA Automated Suite Uji Ke-10**: [Services/SystemQaService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/SystemQaService.cs) (Validasi otomatis enkripsi SHA-256, integritas proteksi akun root admin, dan relasi User-Role). Hasil pengujian: **10/10 LOLOS (100% COMPLIANT)**.
  * **Fase 10: Authentication Gatekeeper & Default Login Entry Point (Selesai 100%)**:
    - **Authentication Gatekeeper Middleware**: [Program.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Program.cs) (Middleware pipa utama ASP.NET Core yang mengunci seluruh rute internal aplikasi; setiap akses ke root URL `/` atau modul internal tanpa cookie sesi `HRIS_ACTIVE_USER` otomatis dialihkan ke `/Login`, dengan pelestarian parameter `returnUrl` untuk modul internal).
    - **Deteksi Sesi Real-Time**: [Services/CurrentUserService.cs](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Services/CurrentUserService.cs) (Properti `IsAuthenticated` presisi membaca cookie browser; membedakan akses publik tanpa sesi dengan pemanggilan background service CLI).
    - **Status Sesi Interaktif di Portal Login**: [Pages/Login.cshtml](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Pages/Login.cshtml) (Banner notifikasi jika pengguna yang telah login membuka `/Login`, menyediakan tombol instan melanjutkan ke Dashboard atau keluar sesi).
    - **Visual Studio IDE Solution Integration**: [EnterpriseHRIS.sln](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/EnterpriseHRIS.sln) & [EnterpriseHRIS.slnx](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/EnterpriseHRIS.slnx) (Penyediaan berkas Solution standar Visual Studio Format 12.00 dan format modern XML SLNX dengan profil eksekusi F5 terkonfigurasi di [Properties/launchSettings.json](file:///c:/Users/Haff%20Old/Documents/PROJECT/WEB%20APPS/HRIS/Properties/launchSettings.json)).
  * **Status Verifikasi Pengujian**: Seluruh rute teruji sukses di server aktif `http://localhost:5279`: akses tanpa cookie mengembalikan HTTP 302 Redirect ke `/Login`, akses ber-cookie mengembalikan HTTP 200 OK ke Dashboard, dan 10/10 uji kepatuhan aturan bisnis lulus 100%.

---
*(c) 2026 Enterprise HRIS — Integrated Human Capital Management System. All Rights Reserved. Engineered by ZettBOT.*
