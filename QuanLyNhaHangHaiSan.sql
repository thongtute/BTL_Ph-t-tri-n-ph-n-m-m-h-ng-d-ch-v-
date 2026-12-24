-- CSDL quản lý nhà hàng hải sản (SQL Server)
CREATE DATABASE QuanLyNhaHangHaiSan;
GO
USE QuanLyNhaHangHaiSan;
GO

-- ===== NGƯỜI DÙNG & HỆ THỐNG =====

CREATE TABLE VaiTro (
    MaVaiTro    INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro   NVARCHAR(50) NOT NULL UNIQUE,
    MaVaiTroCha INT NULL,
    DSQuyen     NVARCHAR(MAX) NULL,
    FOREIGN KEY (MaVaiTroCha) REFERENCES VaiTro(MaVaiTro)
);

CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    SDT         VARCHAR(15) NOT NULL,
    Email       VARCHAR(100) NULL,
    MaVaiTro    INT NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau     VARCHAR(255) NOT NULL,
    MaPIN       VARCHAR(255) NULL,
    TrangThai   NVARCHAR(30) NOT NULL DEFAULT N'Đang làm',
    CHECK (TrangThai IN (N'Đang làm', N'Nghỉ việc', N'Khoá')),
    FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro)
);

CREATE TABLE NhatKy (
    MaNK        INT IDENTITY(1,1) PRIMARY KEY,
    MaNV        INT NOT NULL,
    ThoiGian    DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    HanhDong    NVARCHAR(100) NOT NULL,
    DoiTuong    NVARCHAR(100) NOT NULL,
    GiaTriTruoc NVARCHAR(MAX) NULL,
    GiaTriSau   NVARCHAR(MAX) NULL,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE CauHinh (
    MaCauHinh         INT IDENTITY(1,1) PRIMARY KEY,
    TenQuan           NVARCHAR(150) NOT NULL,
    Logo              NVARCHAR(255) NULL,
    MauHoaDon         NVARCHAR(MAX) NULL,
    PhanTramPhiPhucVu DECIMAL(5,2) NOT NULL DEFAULT 0,
    PhanTramVAT       DECIMAL(5,2) NOT NULL DEFAULT 0,
    ThoiGianGiuBan    INT NOT NULL DEFAULT 30,
    NguongNoShow      INT NOT NULL DEFAULT 30,
    ThoiLuongDungBua  INT NOT NULL DEFAULT 120,
    NguongMonChoLau   INT NOT NULL DEFAULT 20,
    NguongChenhLechCa DECIMAL(18,0) NOT NULL DEFAULT 0,
    LamTronTien       BIT NOT NULL DEFAULT 0
);

-- ===== BÀN, CA THU NGÂN & ĐẶT BÀN =====

CREATE TABLE KhuVuc (
    MaKV      INT IDENTITY(1,1) PRIMARY KEY,
    TenKV     NVARCHAR(100) NOT NULL UNIQUE,
    MoTa      NVARCHAR(500) NULL,
    ThuTu     INT NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Đang dùng',
    CHECK (TrangThai IN (N'Đang dùng', N'Ngưng dùng'))
);

CREATE TABLE Ban (
    MaBan     INT IDENTITY(1,1) PRIMARY KEY,
    MaKV      INT NOT NULL,
    TenBan    NVARCHAR(50) NOT NULL UNIQUE,
    SoCho     INT NOT NULL,
    ViTriX    INT NULL,
    ViTriY    INT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trống',
    CHECK (SoCho > 0),
    CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang phục vụ', N'Chờ thanh toán', N'Cần dọn', N'Ngưng dùng')),
    FOREIGN KEY (MaKV) REFERENCES KhuVuc(MaKV)
);

CREATE TABLE CaThuNgan (
    MaCa          INT IDENTITY(1,1) PRIMARY KEY,
    MaNV          INT NOT NULL,
    GioMo         DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    GioChot       DATETIME2 NULL,
    TienDauCa     DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienMatThucTe DECIMAL(18,0) NULL,
    ChenhLech     DECIMAL(18,0) NULL,
    GhiChu        NVARCHAR(500) NULL,
    TrangThai     NVARCHAR(30) NOT NULL DEFAULT N'Đang mở',
    CHECK (TrangThai IN (N'Đang mở', N'Đã chốt')),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE PhieuThuChi (
    MaPhieu  INT IDENTITY(1,1) PRIMARY KEY,
    MaCa     INT NOT NULL,
    Loai     NVARCHAR(10) NOT NULL,
    SoTien   DECIMAL(18,0) NOT NULL,
    LyDo     NVARCHAR(500) NOT NULL,
    ThoiGian DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    MaNV     INT NOT NULL,
    CHECK (Loai IN (N'Thu', N'Chi')),
    CHECK (SoTien > 0),
    FOREIGN KEY (MaCa) REFERENCES CaThuNgan(MaCa) ON DELETE CASCADE,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE PhieuDatBan (
    MaPDB          INT IDENTITY(1,1) PRIMARY KEY,
    TenKhach       NVARCHAR(100) NOT NULL,
    SDT            VARCHAR(15) NOT NULL,
    SoKhach        INT NOT NULL,
    ThoiGianDen    DATETIME2 NOT NULL,
    KhuVucMongMuon NVARCHAR(100) NULL,
    GhiChu         NVARCHAR(500) NULL,
    TienCoc        DECIMAL(18,0) NOT NULL DEFAULT 0,
    HinhThucCoc    NVARCHAR(30) NULL,
    MaCa           INT NULL,
    MaNV           INT NOT NULL,
    LyDoHuy        NVARCHAR(500) NULL,
    TrangThai      NVARCHAR(30) NOT NULL DEFAULT N'Đã đặt',
    CHECK (SoKhach > 0),
    CHECK (TienCoc >= 0),
    CHECK (HinhThucCoc IS NULL OR HinhThucCoc IN (N'Tiền mặt', N'Chuyển khoản')),
    CHECK (TrangThai IN (N'Đã đặt', N'Đã đến', N'Đã hủy', N'No-show')),
    FOREIGN KEY (MaCa) REFERENCES CaThuNgan(MaCa),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE PhieuDatBan_Ban (
    MaPDB INT NOT NULL,
    MaBan INT NOT NULL,
    PRIMARY KEY (MaPDB, MaBan),
    FOREIGN KEY (MaPDB) REFERENCES PhieuDatBan(MaPDB) ON DELETE CASCADE,
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan)
);

-- ===== MENU =====

CREATE TABLE NhomMon (
    MaNhom  INT IDENTITY(1,1) PRIMARY KEY,
    TenNhom NVARCHAR(100) NOT NULL UNIQUE,
    ThuTu   INT NOT NULL DEFAULT 0,
    An      BIT NOT NULL DEFAULT 0
);

CREATE TABLE MatHang (
    MaMatHang   INT IDENTITY(1,1) PRIMARY KEY,
    TenMatHang  NVARCHAR(150) NOT NULL UNIQUE,
    LoaiMatHang NVARCHAR(30) NOT NULL,
    DonViKho    NVARCHAR(20) NOT NULL,
    DonViNhap   NVARCHAR(20) NULL,
    HeSoQuyDoi  DECIMAL(18,3) NOT NULL DEFAULT 1,
    DemTheoCon  BIT NOT NULL DEFAULT 0,
    TonSo       DECIMAL(18,3) NOT NULL DEFAULT 0,
    TonSoCon    INT NOT NULL DEFAULT 0,
    TonToiThieu DECIMAL(18,3) NOT NULL DEFAULT 0,
    NguongHut   DECIMAL(5,2) NULL,
    GiaVonBQ    DECIMAL(18,0) NOT NULL DEFAULT 0,
    CHECK (LoaiMatHang IN (N'Hải sản sống', N'NVL phụ', N'Đồ uống')),
    CHECK (HeSoQuyDoi > 0)
);

CREATE TABLE Mon (
    MaMon       INT IDENTITY(1,1) PRIMARY KEY,
    MaNhom      INT NOT NULL,
    TenMon      NVARCHAR(150) NOT NULL,
    KieuGia     NVARCHAR(20) NOT NULL,
    Size        NVARCHAR(20) NULL,
    CachCheBien NVARCHAR(100) NULL,
    Gia         DECIMAL(18,0) NOT NULL DEFAULT 0,
    PhiCheBien  DECIMAL(18,0) NOT NULL DEFAULT 0,
    MaMatHang   INT NULL,
    MaNhomTC    INT NULL,
    KhongQuaBep BIT NOT NULL DEFAULT 0,
    HinhAnh     NVARCHAR(255) NULL,
    TrangThai   NVARCHAR(30) NOT NULL DEFAULT N'Đang bán',
    UNIQUE (TenMon, Size, CachCheBien),
    CHECK (KieuGia IN (N'Cố định', N'Theo cân', N'Combo')),
    CHECK (Gia >= 0 AND PhiCheBien >= 0),
    CHECK (KieuGia <> N'Theo cân' OR MaMatHang IS NOT NULL),
    CHECK (TrangThai IN (N'Đang bán', N'Tạm ngưng', N'Hết', N'Đã xoá')),
    FOREIGN KEY (MaNhom) REFERENCES NhomMon(MaNhom),
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang)
);

CREATE TABLE NhomTuyChon (
    MaNhomTC       INT IDENTITY(1,1) PRIMARY KEY,
    MaMon          INT NOT NULL,
    TenNhom        NVARCHAR(100) NOT NULL,
    SoChonToiThieu INT NOT NULL DEFAULT 0,
    SoChonToiDa    INT NOT NULL DEFAULT 1,
    CHECK (SoChonToiThieu >= 0 AND SoChonToiDa >= SoChonToiThieu),
    FOREIGN KEY (MaMon) REFERENCES Mon(MaMon)
);

CREATE TABLE ChiTietCombo (
    MaCombo  INT NOT NULL,
    MaMon    INT NOT NULL,
    SoLuong  INT NOT NULL DEFAULT 1,
    NhomChon NVARCHAR(50) NULL,
    PRIMARY KEY (MaCombo, MaMon),
    CHECK (SoLuong > 0),
    CHECK (MaCombo <> MaMon),
    FOREIGN KEY (MaCombo) REFERENCES Mon(MaMon),
    FOREIGN KEY (MaMon) REFERENCES Mon(MaMon)
);

CREATE TABLE GiaThoiGia (
    MaGia INT IDENTITY(1,1) PRIMARY KEY,
    MaMon INT NOT NULL,
    Ngay  DATE NOT NULL,
    GiaKg DECIMAL(18,0) NOT NULL,
    MaNV  INT NOT NULL,
    CHECK (GiaKg > 0),
    FOREIGN KEY (MaMon) REFERENCES Mon(MaMon),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE CongThucMon (
    MaMon            INT NOT NULL,
    MaMatHang        INT NOT NULL,
    LuongDungMotPhan DECIMAL(18,3) NOT NULL,
    PRIMARY KEY (MaMon, MaMatHang),
    CHECK (LuongDungMotPhan > 0),
    FOREIGN KEY (MaMon) REFERENCES Mon(MaMon) ON DELETE CASCADE,
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang)
);

-- ===== ĐƠN, BẾP & HOÁ ĐƠN =====

CREATE TABLE Don (
    MaDon      INT IDENTITY(1,1) PRIMARY KEY,
    LoaiDon    NVARCHAR(20) NOT NULL,
    MaBan      INT NULL,
    MaPDB      INT NULL,
    MaDonGop   INT NULL,
    SoKhach    INT NULL,
    GioVao     DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    MaNVPhucVu INT NOT NULL,
    TienCoc    DECIMAL(18,0) NOT NULL DEFAULT 0,
    TenKhach   NVARCHAR(100) NULL,
    SDT        VARCHAR(15) NULL,
    DiaChiGiao NVARCHAR(255) NULL,
    DonViGiao  NVARCHAR(100) NULL,
    PhiShip    DECIMAL(18,0) NOT NULL DEFAULT 0,
    LyDoHuy    NVARCHAR(500) NULL,
    TrangThai  NVARCHAR(30) NOT NULL DEFAULT N'Đang ăn',
    CHECK (LoaiDon IN (N'Tại quán', N'Mang đi', N'Giao hàng')),
    CHECK (LoaiDon <> N'Tại quán' OR MaBan IS NOT NULL),
    CHECK (TrangThai IN (N'Đang ăn', N'Chờ thanh toán', N'Đã chốt', N'Đã hủy', N'Đã gộp', N'Đang làm', N'Chờ shipper', N'Shipper đã lấy', N'Hoàn thành')),
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    FOREIGN KEY (MaPDB) REFERENCES PhieuDatBan(MaPDB),
    FOREIGN KEY (MaDonGop) REFERENCES Don(MaDon),
    FOREIGN KEY (MaNVPhucVu) REFERENCES NhanVien(MaNV)
);

CREATE TABLE PhieuBep (
    MaPhieuBep  INT IDENTITY(1,1) PRIMARY KEY,
    MaDon       INT NOT NULL,
    SoPhieu     INT NOT NULL,
    ThoiGianGui DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    MaNV        INT NOT NULL,
    UNIQUE (MaDon, SoPhieu),
    FOREIGN KEY (MaDon) REFERENCES Don(MaDon) ON DELETE CASCADE,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietDon (
    MaCTDon    INT IDENTITY(1,1) PRIMARY KEY,
    MaDon      INT NOT NULL,
    MaMon      INT NOT NULL,
    MaCTDonCha INT NULL,
    MaPhieuBep INT NULL,
    SoLuong    INT NOT NULL DEFAULT 1,
    SoGram     INT NULL,
    SoCon      INT NULL,
    DonGia     DECIMAL(18,0) NOT NULL,
    ThanhTien  DECIMAL(18,0) NOT NULL,
    GhiChu     NVARCHAR(500) NULL,
    LyDoHuy    NVARCHAR(500) NULL,
    TrangThai  NVARCHAR(30) NOT NULL DEFAULT N'Chưa gửi',
    CHECK (SoLuong > 0),
    CHECK (SoGram IS NULL OR SoGram > 0),
    CHECK (TrangThai IN (N'Chờ cân', N'Chưa gửi', N'Chờ', N'Đang làm', N'Xong', N'Đã ra món', N'Đã hủy')),
    FOREIGN KEY (MaDon) REFERENCES Don(MaDon) ON DELETE CASCADE,
    FOREIGN KEY (MaMon) REFERENCES Mon(MaMon),
    FOREIGN KEY (MaCTDonCha) REFERENCES ChiTietDon(MaCTDon),
    FOREIGN KEY (MaPhieuBep) REFERENCES PhieuBep(MaPhieuBep)
);

CREATE TABLE Voucher (
    MaVoucher   INT IDENTITY(1,1) PRIMARY KEY,
    CodeVoucher VARCHAR(30) NOT NULL UNIQUE,
    TenVoucher  NVARCHAR(150) NOT NULL,
    LoaiGiam    NVARCHAR(20) NOT NULL,
    GiaTri      DECIMAL(18,0) NOT NULL,
    GiamToiDa   DECIMAL(18,0) NULL,
    DonToiThieu DECIMAL(18,0) NOT NULL DEFAULT 0,
    NgayBD      DATE NOT NULL,
    NgayKT      DATE NOT NULL,
    SoLuot      INT NOT NULL,
    DaDung      INT NOT NULL DEFAULT 0,
    PhamVi      NVARCHAR(500) NULL,
    ApHaiSan    BIT NOT NULL DEFAULT 0,
    DungChung   BIT NOT NULL DEFAULT 1,
    TrangThai   NVARCHAR(30) NOT NULL DEFAULT N'Hoạt động',
    CHECK (LoaiGiam IN (N'Phần trăm', N'Số tiền')),
    CHECK (GiaTri > 0 AND (LoaiGiam <> N'Phần trăm' OR GiaTri <= 100)),
    CHECK (NgayKT >= NgayBD),
    CHECK (SoLuot > 0 AND DaDung >= 0 AND DaDung <= SoLuot),
    CHECK (TrangThai IN (N'Hoạt động', N'Hết hạn', N'Hết lượt', N'Ngưng'))
);

CREATE TABLE HoaDon (
    MaHD          INT IDENTITY(1,1) PRIMARY KEY,
    MaDon         INT NOT NULL,
    MaHDGoc       INT NULL,
    MaCa          INT NOT NULL,
    MaNVThu       INT NOT NULL,
    TamTinh       DECIMAL(18,0) NOT NULL,
    TongGiam      DECIMAL(18,0) NOT NULL DEFAULT 0,
    PhiPhucVu     DECIMAL(18,0) NOT NULL DEFAULT 0,
    VAT           DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienCoc       DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL,
    ThoiGian      DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    LyDoHuy       NVARCHAR(500) NULL,
    TrangThai     NVARCHAR(30) NOT NULL DEFAULT N'Đã thanh toán',
    CHECK (TamTinh >= 0 AND TongGiam >= 0 AND TongGiam <= TamTinh),
    CHECK (MaHDGoc IS NULL OR TienCoc = 0),
    CHECK (TrangThai IN (N'Đã thanh toán', N'Đã hủy')),
    FOREIGN KEY (MaDon) REFERENCES Don(MaDon),
    FOREIGN KEY (MaHDGoc) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaCa) REFERENCES CaThuNgan(MaCa),
    FOREIGN KEY (MaNVThu) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ThanhToan (
    MaTT       INT IDENTITY(1,1) PRIMARY KEY,
    MaHD       INT NOT NULL,
    PhuongThuc NVARCHAR(30) NOT NULL,
    SoTien     DECIMAL(18,0) NOT NULL,
    ThoiGian   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CHECK (PhuongThuc IN (N'Tiền mặt', N'Chuyển khoản', N'QR')),
    CHECK (SoTien > 0),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD) ON DELETE CASCADE
);

CREATE TABLE HoaDon_Voucher (
    MaHD       INT NOT NULL,
    MaVoucher  INT NOT NULL,
    SoTienGiam DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaHD, MaVoucher),
    CHECK (SoTienGiam >= 0),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    FOREIGN KEY (MaVoucher) REFERENCES Voucher(MaVoucher)
);

-- ===== KHO =====

CREATE TABLE GiuHaiSan (
    MaGiu     INT IDENTITY(1,1) PRIMARY KEY,
    MaPDB     INT NOT NULL,
    MaMatHang INT NOT NULL,
    SoCon     INT NULL,
    SoGram    INT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Đang giữ',
    CHECK (ISNULL(SoCon, 0) > 0 OR ISNULL(SoGram, 0) > 0),
    CHECK (TrangThai IN (N'Đang giữ', N'Đã dùng', N'Đã nhả')),
    FOREIGN KEY (MaPDB) REFERENCES PhieuDatBan(MaPDB) ON DELETE CASCADE,
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang)
);

CREATE TABLE NhaCungCap (
    MaNCC          INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC         NVARCHAR(150) NOT NULL,
    SDT            VARCHAR(15) NOT NULL,
    DiaChi         NVARCHAR(255) NULL,
    MatHangCungCap NVARCHAR(500) NULL,
    GhiChu         NVARCHAR(500) NULL
);

CREATE TABLE PhieuNhap (
    MaPN     INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC    INT NOT NULL,
    MaNV     INT NOT NULL,
    NgayNhap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TongTien DECIMAL(18,0) NOT NULL DEFAULT 0,
    GhiChu   NVARCHAR(500) NULL,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN            INT NOT NULL,
    MaMatHang       INT NOT NULL,
    SoLuongBao      DECIMAL(18,3) NULL,
    SoLuongThucNhan DECIMAL(18,3) NOT NULL,
    SoCon           INT NULL,
    DonGia          DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaPN, MaMatHang),
    CHECK (SoLuongThucNhan > 0 AND DonGia >= 0),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang)
);

CREATE TABLE PhieuHaoHut (
    MaPHH     INT IDENTITY(1,1) PRIMARY KEY,
    MaMatHang INT NOT NULL,
    SoLuong   DECIMAL(18,3) NOT NULL,
    SoCon     INT NULL,
    LyDo      NVARCHAR(30) NOT NULL,
    CachXuLy  NVARCHAR(30) NOT NULL,
    MaNVLap   INT NOT NULL,
    MaNVDuyet INT NULL,
    ThoiGian  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Chờ duyệt',
    CHECK (SoLuong > 0),
    CHECK (LyDo IN (N'Chết', N'Yếu', N'Hụt cân', N'Khác')),
    CHECK (CachXuLy IN (N'Tận dụng', N'Hủy bỏ')),
    CHECK (TrangThai IN (N'Đã ghi', N'Chờ duyệt', N'Đã duyệt', N'Từ chối')),
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang),
    FOREIGN KEY (MaNVLap) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaNVDuyet) REFERENCES NhanVien(MaNV)
);

CREATE TABLE BienDongKho (
    MaBD      INT IDENTITY(1,1) PRIMARY KEY,
    MaMatHang INT NOT NULL,
    Loai      VARCHAR(10) NOT NULL,
    SoLuong   DECIMAL(18,3) NOT NULL,
    SoCon     INT NULL,
    MaCTDon   INT NULL,
    MaPHH     INT NULL,
    ThoiGian  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    MaNV      INT NULL,
    CHECK (Loai IN ('SALE', 'RETURN', 'WASTE', 'SALVAGE', 'DISCARD', 'ADJUST')),
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang),
    FOREIGN KEY (MaCTDon) REFERENCES ChiTietDon(MaCTDon),
    FOREIGN KEY (MaPHH) REFERENCES PhieuHaoHut(MaPHH),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE PhieuKiemKe (
    MaPKK      INT IDENTITY(1,1) PRIMARY KEY,
    LoaiKiemKe NVARCHAR(20) NOT NULL,
    Ngay       DATE NOT NULL,
    MaNV       INT NOT NULL,
    TrangThai  NVARCHAR(20) NOT NULL DEFAULT N'Nháp',
    UNIQUE (LoaiKiemKe, Ngay),
    CHECK (LoaiKiemKe IN (N'Bể hải sản', N'NVL')),
    CHECK (TrangThai IN (N'Nháp', N'Đã chốt')),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietKiemKe (
    MaPKK       INT NOT NULL,
    MaMatHang   INT NOT NULL,
    TonSo       DECIMAL(18,3) NOT NULL,
    TonThucTe   DECIMAL(18,3) NOT NULL,
    ChenhLech   AS (TonThucTe - TonSo),
    SoConSo     INT NULL,
    SoConThucTe INT NULL,
    GiaiTrinh   NVARCHAR(500) NULL,
    PRIMARY KEY (MaPKK, MaMatHang),
    FOREIGN KEY (MaPKK) REFERENCES PhieuKiemKe(MaPKK) ON DELETE CASCADE,
    FOREIGN KEY (MaMatHang) REFERENCES MatHang(MaMatHang)
);

-- Mon và NhomTuyChon tham chiếu lẫn nhau nên thêm khoá ngoại này sau cùng
ALTER TABLE Mon ADD FOREIGN KEY (MaNhomTC) REFERENCES NhomTuyChon(MaNhomTC);
GO
