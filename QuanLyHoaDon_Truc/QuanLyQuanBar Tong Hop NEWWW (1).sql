-- =============================================
--				QUẢN LÝ QUÁN BAR 
-- =============================================
--SELECT @@VERSION --Nếu dưới 16 thì chạy 
--IF DB_ID('QuanLyQuanBar') IS NOT NULL
--BEGIN
--    ALTER DATABASE QuanLyQuanBar SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--    DROP DATABASE QuanLyQuanBar;
--END
-- trên 16 thì chạy 
use master
ALTER DATABASE QuanLyQuanBar SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE QuanLyQuanBar;

select @@VERSION
create database QuanLyQuanBar
go
use QuanLyQuanBar
go
-- Xóa các bảng theo thứ tự khóa ngoại
--DROP TABLE IF EXISTS ChiTietPN;
--DROP TABLE IF EXISTS PhieuNhap;
--DROP TABLE IF EXISTS CapNhatGia;
--DROP TABLE IF EXISTS ChiTietHD;
--DROP TABLE IF EXISTS DatBan;
--DROP TABLE IF EXISTS Ban;
--DROP TABLE IF EXISTS Kho;
--DROP TABLE IF EXISTS KhachHang;
--DROP TABLE IF EXISTS ChamCong;
--DROP TABLE IF EXISTS LichLamViec;
--DROP TABLE IF EXISTS NhanVien;
--DROP TABLE IF EXISTS Quyen;
--DROP TABLE IF EXISTS BangLuong;
--GO

GO

-- =============================================
-- BẢNG QUYỀN
-- =============================================
CREATE TABLE Quyen (
    MaQuyen CHAR(3) PRIMARY KEY,
    TenQuyen NVARCHAR(100)
);
-- =============================================
-- BẢNG LỊCH LÀM VIỆC
-- =============================================
CREATE TABLE LichLamViec (
    MaCa CHAR(4) PRIMARY KEY,
    GioBD TIME,
    GioKT TIME
);
-- =============================================
-- BẢNG BANG LUONG
-- =============================================
CREATE TABLE BangLuong (
    MaLuong CHAR(15) PRIMARY KEY,
    MaNV CHAR(10) NOT NULL,
    Thang TINYINT NOT NULL,
    Nam INT NOT NULL,
    TongNgayLamMotThang TINYINT DEFAULT 0,
    ThuongPhat NUMERIC(20,2) DEFAULT 0,
    TongLuong NUMERIC(20,2) DEFAULT 0,
    NgayTinhLuong DATETIME DEFAULT GETDATE(),
    
    -- Ràng buộc
    CONSTRAINT UQ_BANGLUONG_THANG UNIQUE (MaNV, Thang, Nam),
    CONSTRAINT CK_BANGLUONG_THANG CHECK (Thang BETWEEN 1 AND 12),
    CONSTRAINT CK_BANGLUONG_NAM CHECK (Nam >= 2020)
);

-- =============================================
-- BẢNG NHÂN VIÊN
-- =============================================
CREATE TABLE NhanVien (
    MaNV CHAR(10) PRIMARY KEY,
    
    MaCa CHAR(4),
    MaQuyen CHAR(3),
    TenNV NVARCHAR(256),
    ChucVu NVARCHAR(50),
    NgaySinh DATE,
    GioiTinh NCHAR(5),
    LuongMoiGio NUMERIC(20,2),
    MatKhau NVARCHAR(256),
	TrangThai NVARCHAR(20) DEFAULT N'Đang làm',
    CONSTRAINT FK_NHANVIEN_LICHLAMVIEC FOREIGN KEY (MaCa) REFERENCES LichLamViec(MaCa),
    CONSTRAINT FK_NHANVIEN_QUYEN FOREIGN KEY (MaQuyen) REFERENCES Quyen(MaQuyen)
);

ALTER TABLE BangLuong
ADD CONSTRAINT FK_BANGLUONG_NHANVIEN
FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV);



-- =============================================
-- BẢNG CHẤM CÔNG
-- =============================================
CREATE TABLE ChamCong (
    NgayDiLam DATE,
    MaNV CHAR(10),
    PRIMARY KEY (NgayDiLam, MaNV),
    CONSTRAINT FK_CHAMCONG_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- =============================================
-- BẢNG KHÁCH HÀNG
-- =============================================
CREATE TABLE KhachHang (
    MaKH CHAR(10) PRIMARY KEY,
    TenKH NVARCHAR(256),
    SDT CHAR(15)
);

-- =============================================
-- BẢNG ĐẶT BÀN
-- =============================================
CREATE TABLE DatBan (
    MaDatBan CHAR(10) PRIMARY KEY,
    MaKH CHAR(10),
    NgayDat DATE,
    TrangThaiDatBan NVARCHAR(50),
    CONSTRAINT FK_DATBAN_KHACHHANG FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);


-- =============================================
-- BẢNG BÀN
-- =============================================
CREATE TABLE Ban (
	
    MaBan CHAR(10) PRIMARY KEY,
    MaNV CHAR(10),
    MaDatBan CHAR(10),
    TrangThaiBan NVARCHAR(50),
    NgayThanhToan DATE,
    HinhThucTT NVARCHAR(50),
    TongTien decimal(20,2),
    CONSTRAINT FK_BAN_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_BAN_DATBAN FOREIGN KEY (MaDatBan) REFERENCES DatBan(MaDatBan)
);

-- =============================================
-- BẢNG CHI TIẾT HÓA ĐƠN
-- =============================================
CREATE TABLE ChiTietHD (
    MaMon CHAR(10),
    MaBan CHAR(10),
    SoLuong TINYINT,
    PRIMARY KEY (MaMon, MaBan),
    CONSTRAINT FK_CHITIETHD_BAN FOREIGN KEY (MaBan) REFERENCES Ban(MaBan)
);

Create table LichSuBan
(
	MaBan char(10),
	ThoiDiemTT time,
	NgayThanhToan DATE,
	primary key(MaBan, ThoiDiemTT, NgayThanhToan),
	foreign key(MaBan) references Ban(MaBan)
)


-- =============================================
-- BẢNG KHO
-- =============================================
CREATE TABLE Kho (
    MaMon CHAR(10) PRIMARY KEY,
    TenMon NVARCHAR(256),
    SoLuongTon SMALLINT,
	Gia NUMERIC(20,2)
);

ALTER TABLE ChiTietHD
ADD CONSTRAINT FK_CHITIETHD_KHO FOREIGN KEY (MaMon) REFERENCES Kho(MaMon);

-- =============================================
-- BẢNG CẬP NHẬT GIÁ
-- =============================================
CREATE TABLE CapNhatGia (
    MaCapNhat CHAR(10) PRIMARY KEY,
    MaMon CHAR(10),
    NgayCapNhat DATE,
    SoLanCapNhatTrongNgay TINYINT,
    GiaMoi NUMERIC(20,2),
    CONSTRAINT FK_CAPNHATGIA_KHO FOREIGN KEY (MaMon) REFERENCES Kho(MaMon)
);

-- =============================================
-- BẢNG PHIẾU NHẬP
-- =============================================
CREATE TABLE PhieuNhap (
    MaPhieuNhap CHAR(10) PRIMARY KEY,
    MaMon CHAR(10),
    NgayNhap DATE,
    TongTien NUMERIC(20,2),
    CONSTRAINT FK_PHIEUNHAP_KHO FOREIGN KEY (MaMon) REFERENCES Kho(MaMon)
);

-- =============================================
-- BẢNG CHI TIẾT PHIẾU NHẬP
-- =============================================
CREATE TABLE ChiTietPN (
    MaPhieuNhap CHAR(10),
    SoLuongNhap SMALLINT,
    TenMonNhap NVARCHAR(256),
    DonGia NUMERIC(20,2),
    PRIMARY KEY (MaPhieuNhap, TenMonNhap),
    CONSTRAINT FK_CHITIETPN_PHIEUNHAP FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap)
);
GO
---------------------------------------------------
-- 2. Quyen
---------------------------------------------------
INSERT INTO Quyen (MaQuyen, TenQuyen) VALUES
('Q01', N'Quản lý'),
('Q02', N'Nhân viên phục vụ'),
('Q03', N'Thu ngân'),
('Q04', N'Bếp'),
('Q05', N'Bảo vệ');

---------------------------------------------------
-- 3. LichLamViec (Các ca trong ngày)
---------------------------------------------------
INSERT INTO LichLamViec (MaCa, GioBD, GioKT) VALUES
('CA01', '13:00:00', '21:00:00'), -- Ca chiều
('CA02', '21:00:00', '05:00:00'), -- Ca tối
('CA03', '05:00:00', '13:00:00'); -- Ca khuya

---------------------------------------------------
-- 4. NhanVien
---------------------------------------------------
INSERT INTO NhanVien 
(MaNV, MaCa, MaQuyen, TenNV, ChucVu, NgaySinh, GioiTinh, LuongMoiGio, MatKhau, TrangThai)
VALUES
('NV01', 'CA01', 'Q01', N'Nguyễn Văn An', N'Quản lý', '1985-02-15', N'Nam', 93750, 'nva123', N'Đang làm'),
('NV02', 'CA01', 'Q02', N'Trần Thị Bình', N'Phục vụ', '1990-05-20', N'Nữ', 43750, 'ttb123', N'Đang làm'),
('NV03', 'CA02', 'Q02', N'Lê Văn Cường', N'Phục vụ', '1993-07-10', N'Nam', 43750, 'lvc123', N'Đang làm'),
('NV04', 'CA01', 'Q03', N'Phạm Thị Dung', N'Thu ngân', '1995-08-25', N'Nữ', 50000, 'ptd123', N'Đang làm'),
('NV05', 'CA02', 'Q02', N'Hoàng Văn Em', N'Phục vụ', '1992-01-11', N'Nam', 43750, 'hve123', N'Đang làm'),
('NV06', 'CA03', 'Q02', N'Đặng Thị Hương', N'Phục vụ', '1994-03-17', N'Nữ', 43750, 'dth123', N'Đang làm'),
('NV07', 'CA01', 'Q04', N'Ngô Văn Hòa', N'Bếp chính', '1988-06-06', N'Nam', 75000, 'nvh123', N'Đang làm'),
('NV08', 'CA02', 'Q04', N'Lý Thị Hoa', N'Phụ bếp', '1996-09-09', N'Nữ', 37500, 'lth123', N'Đang làm'),
('NV09', 'CA03', 'Q05', N'Vũ Văn Hải', N'Bảo vệ', '1987-12-12', N'Nam', 37500, 'vvh123', N'Đang làm'),
('NV10', 'CA01', 'Q02', N'Đỗ Thị Lan', N'Phục vụ', '1997-11-01', N'Nữ', 43750, 'dtl123', N'Đang làm'),
('NV11', 'CA02', 'Q02', N'Bùi Văn Long', N'Phục vụ', '1991-02-02', N'Nam', 43750, 'bvl123', N'Đang làm'),
('NV12', 'CA03', 'Q02', N'Mai Thị Lý', N'Phục vụ', '1993-04-04', N'Nữ', 43750, 'mtl123', N'Đang làm'),
('NV13', 'CA01', 'Q04', N'Đinh Văn Minh', N'Phụ bếp', '1995-05-05', N'Nam', 37500, 'dvm123', N'Đang làm'),
('NV14', 'CA02', 'Q03', N'Cao Thị Mai', N'Thu ngân', '1992-06-06', N'Nữ', 50000, 'ctm123', N'Đang làm'),
('NV15', 'CA03', 'Q02', N'Phan Văn Nam', N'Phục vụ', '1994-07-07', N'Nam', 43750, 'pvn123', N'Đang làm'),
('NV16', 'CA01', 'Q02', N'Chu Thị Ngọc', N'Phục vụ', '1996-08-08', N'Nữ', 43750, 'ctn123', N'Đang làm'),
('NV17', 'CA02', 'Q02', N'Hà Văn Phú', N'Phục vụ', '1990-09-09', N'Nam', 43750, 'hvp123', N'Đang làm'),
('NV18', 'CA03', 'Q02', N'Tạ Thị Quỳnh', N'Phục vụ', '1995-10-10', N'Nữ', 43750, 'ttq123', N'Đang làm'),
('NV19', 'CA01', 'Q04', N'Lương Văn Sơn', N'Bếp chính', '1989-11-11', N'Nam', 75000, 'lvs123', N'Đang làm'),
('NV20', 'CA02', 'Q04', N'Trịnh Thị Sen', N'Phụ bếp', '1997-12-12', N'Nữ', 37500, 'tts123', N'Đang làm'),
('NV21', 'CA03', 'Q02', N'Nguyễn Văn Tâm', N'Phục vụ', '1992-01-13', N'Nam', 43750, 'nvt123', N'Đang làm'),
('NV22', 'CA01', 'Q02', N'Lê Thị Trang', N'Phục vụ', '1996-02-14', N'Nữ', 43750, 'ltt123', N'Đang làm'),
('NV23', 'CA02', 'Q05', N'Phạm Văn Việt', N'Bảo vệ', '1988-03-15', N'Nam', 37500, 'pvv123', N'Nghỉ việc'),
('NV24', 'CA03', 'Q02', N'Hoàng Thị Vân', N'Phục vụ', '1994-04-16', N'Nữ', 43750, 'htv123', N'Tạm nghỉ'),
('NV25', 'CA01', 'Q02', N'Đỗ Văn Yên', N'Phục vụ', '1995-05-17', N'Nam', 43750, 'dvy123', N'Tạm nghỉ');
---------------------------------------------------
-- 5. ChamCong (5 nhân viên test trong tháng 9/2025)
---------------------------------------------------
-- NV01 - Quản lý (làm 22 ngày)
INSERT INTO ChamCong (NgayDiLam, MaNV) VALUES
('2025-09-01', 'NV01'), ('2025-09-02', 'NV01'), ('2025-09-03', 'NV01'), ('2025-09-04', 'NV01'), ('2025-09-05', 'NV01'),
('2025-09-08', 'NV01'), ('2025-09-09', 'NV01'), ('2025-09-10', 'NV01'), ('2025-09-11', 'NV01'), ('2025-09-12', 'NV01'),
('2025-09-15', 'NV01'), ('2025-09-16', 'NV01'), ('2025-09-17', 'NV01'), ('2025-09-18', 'NV01'), ('2025-09-19', 'NV01'),
('2025-09-22', 'NV01'), ('2025-09-23', 'NV01'), ('2025-09-24', 'NV01'), ('2025-09-25', 'NV01'), ('2025-09-26', 'NV01'),
('2025-09-29', 'NV01'), ('2025-09-30', 'NV01');

-- NV02 - Phục vụ (làm 24 ngày)
INSERT INTO ChamCong (NgayDiLam, MaNV) VALUES
('2025-09-01', 'NV02'), ('2025-09-02', 'NV02'), ('2025-09-03', 'NV02'), ('2025-09-04', 'NV02'), ('2025-09-05', 'NV02'),
('2025-09-06', 'NV02'), ('2025-09-08', 'NV02'), ('2025-09-09', 'NV02'), ('2025-09-10', 'NV02'), ('2025-09-11', 'NV02'),
('2025-09-12', 'NV02'), ('2025-09-13', 'NV02'), ('2025-09-15', 'NV02'), ('2025-09-16', 'NV02'), ('2025-09-17', 'NV02'),
('2025-09-18', 'NV02'), ('2025-09-19', 'NV02'), ('2025-09-20', 'NV02'), ('2025-09-22', 'NV02'), ('2025-09-23', 'NV02'),
('2025-09-24', 'NV02'), ('2025-09-25', 'NV02'), ('2025-09-26', 'NV02'), ('2025-09-27', 'NV02');

-- NV04 - Thu ngân (làm 20 ngày)
INSERT INTO ChamCong (NgayDiLam, MaNV) VALUES
('2025-09-02', 'NV04'), ('2025-09-03', 'NV04'), ('2025-09-04', 'NV04'), ('2025-09-05', 'NV04'), ('2025-09-06', 'NV04'),
('2025-09-09', 'NV04'), ('2025-09-10', 'NV04'), ('2025-09-11', 'NV04'), ('2025-09-12', 'NV04'), ('2025-09-13', 'NV04'),
('2025-09-16', 'NV04'), ('2025-09-17', 'NV04'), ('2025-09-18', 'NV04'), ('2025-09-19', 'NV04'), ('2025-09-20', 'NV04'),
('2025-09-23', 'NV04'), ('2025-09-24', 'NV04'), ('2025-09-25', 'NV04'), ('2025-09-26', 'NV04'), ('2025-09-27', 'NV04');

-- NV07 - Bếp chính (làm 26 ngày)
INSERT INTO ChamCong (NgayDiLam, MaNV) VALUES
('2025-09-01', 'NV07'), ('2025-09-02', 'NV07'), ('2025-09-03', 'NV07'), ('2025-09-04', 'NV07'), ('2025-09-05', 'NV07'),
('2025-09-06', 'NV07'), ('2025-09-08', 'NV07'), ('2025-09-09', 'NV07'), ('2025-09-10', 'NV07'), ('2025-09-11', 'NV07'),
('2025-09-12', 'NV07'), ('2025-09-13', 'NV07'), ('2025-09-15', 'NV07'), ('2025-09-16', 'NV07'), ('2025-09-17', 'NV07'),
('2025-09-18', 'NV07'), ('2025-09-19', 'NV07'), ('2025-09-20', 'NV07'), ('2025-09-22', 'NV07'), ('2025-09-23', 'NV07'),
('2025-09-24', 'NV07'), ('2025-09-25', 'NV07'), ('2025-09-26', 'NV07'), ('2025-09-27', 'NV07'), ('2025-09-29', 'NV07'),
('2025-09-30', 'NV07');

-- NV09 - Bảo vệ (làm 18 ngày)
INSERT INTO ChamCong (NgayDiLam, MaNV) VALUES
('2025-09-01', 'NV09'), ('2025-09-03', 'NV09'), ('2025-09-05', 'NV09'), ('2025-09-06', 'NV09'), ('2025-09-08', 'NV09'),
('2025-09-10', 'NV09'), ('2025-09-12', 'NV09'), ('2025-09-13', 'NV09'), ('2025-09-15', 'NV09'), ('2025-09-17', 'NV09'),
('2025-09-19', 'NV09'), ('2025-09-20', 'NV09'), ('2025-09-22', 'NV09'), ('2025-09-24', 'NV09'), ('2025-09-26', 'NV09'),
('2025-09-27', 'NV09'), ('2025-09-29', 'NV09'), ('2025-09-30', 'NV09');

---------------------------------------------------
-- 6. KhachHang
---------------------------------------------------
INSERT INTO KhachHang (MaKH, TenKH, SDT) VALUES
('KH01', N'Nguyễn Văn Khải', '0911111111'),
('KH02', N'Lê Thị Hồng', '0911111112'),
('KH03', N'Trần Văn Sơn', '0911111113'),
('KH04', N'Phạm Thị Mai', '0911111114'),
('KH05', N'Hoàng Văn Tùng', '0911111115'),
('KH06', N'Đỗ Thị Hạnh', '0911111116'),
('KH07', N'Bùi Văn Quang', '0911111117'),
('KH08', N'Cao Thị Lan', '0911111118'),
('KH09', N'Hà Văn Bình', '0911111119'),
('KH10', N'Nguyễn Thị Hoa', '0911111120'),
('KH11', N'Lý Văn Phong', '0911111121'),
('KH12', N'Vũ Thị Xuân', '0911111122'),
('KH13', N'Tạ Văn Minh', '0911111123'),
('KH14', N'Phan Thị Vân', '0911111124'),
('KH15', N'Chu Văn Long', '0911111125'),
('KH16', N'Đinh Thị Hà', '0911111126'),
('KH17', N'Mai Văn Dũng', '0911111127'),
('KH18', N'Trịnh Thị Quỳnh', '0911111128'),
('KH19', N'Ngô Văn Huy', '0911111129'),
('KH20', N'Đặng Thị Liên', '0911111130'),
('KH21', N'Hoàng Văn An', '0911111131'),
('KH22', N'Phạm Thị Thu', '0911111132'),
('KH23', N'Lê Văn Thắng', '0911111133'),
('KH24', N'Võ Thị Ngọc', '0911111134'),
('KH25', N'Nguyễn Văn Thành', '0911111135');

---------------------------------------------------
-- 7. DatBan
---------------------------------------------------
INSERT INTO DatBan (MaDatBan, MaKH, NgayDat, TrangThaiDatBan) VALUES
('DB01', 'KH01', '2025-09-01', N'Đã đặt'),
('DB02', 'KH02', '2025-09-01', N'Đã đặt'),
('DB03', 'KH03', '2025-09-01', N'Đã đặt'),
('DB04', 'KH04', '2025-09-01', N'Hủy'),
('DB05', 'KH05', '2025-09-01', N'Đã đặt'),
('DB06', 'KH06', '2025-09-02', N'Đã đặt'),
('DB07', 'KH07', '2025-09-02', N'Đã đặt'),
('DB08', 'KH08', '2025-09-02', N'Đã đặt'),
('DB09', 'KH09', '2025-09-02', N'Hủy'),
('DB10', 'KH10', '2025-09-02', N'Đã đặt'),
('DB11', 'KH11', '2025-09-03', N'Đã đặt'),
('DB12', 'KH12', '2025-09-03', N'Đã đặt'),
('DB13', 'KH13', '2025-09-03', N'Đã đặt'),
('DB14', 'KH14', '2025-09-03', N'Hủy'),
('DB15', 'KH15', '2025-09-03', N'Đã đặt'),
('DB16', 'KH16', '2025-09-04', N'Đã đặt'),
('DB17', 'KH17', '2025-09-04', N'Đã đặt'),
('DB18', 'KH18', '2025-09-04', N'Đã đặt'),
('DB19', 'KH19', '2025-09-04', N'Hủy'),
('DB20', 'KH20', '2025-09-04', N'Đã đặt'),
('DB21', 'KH21', '2025-09-05', N'Đã đặt'),
('DB22', 'KH22', '2025-09-05', N'Đã đặt'),
('DB23', 'KH23', '2025-09-05', N'Đã đặt'),
('DB24', 'KH24', '2025-09-05', N'Hủy'),
('DB25', 'KH25', '2025-09-05', N'Đã đặt');

---------------------------------------------------
-- 8. Ban
---------------------------------------------------
INSERT INTO Ban (MaBan, MaNV, MaDatBan, TrangThaiBan, NgayThanhToan, HinhThucTT,TongTien) VALUES
('BAN01', 'NV01', 'DB01', N'Đã thanh toán', '2025-09-01', N'Tiền mặt',NULL),
('BAN02', 'NV02', 'DB02', N'Có khách', NULL, NULL,NULL),
('BAN03', 'NV03', 'DB03', N'Trống', NULL, NULL,NULL),
('BAN04', 'NV04', 'DB04', N'Đang dọn', NULL, NULL,NULL),
('BAN05', 'NV05', 'DB05', N'Đã thanh toán', '2025-09-02', N'Chuyển khoản',NULL),
('BAN06', 'NV06', 'DB06', N'Có khách', NULL, NULL,NULL),
('BAN07', 'NV07', 'DB07', N'Trống', NULL, NULL,NULL),
('BAN08', 'NV08', 'DB08', N'Đã thanh toán', '2025-09-02', N'Tiền mặt',NULL),
('BAN09', 'NV09', 'DB09', N'Có khách', NULL, NULL,NULL),
('BAN10', 'NV10', 'DB10', N'Đang dọn', NULL, NULL,NULL),
('BAN11', 'NV11', 'DB11', N'Đã thanh toán', '2025-09-03', N'Chuyển khoản',NULL),
('BAN12', 'NV12', 'DB12', N'Có khách', NULL, NULL,NULL),
('BAN13', 'NV13', 'DB13', N'Đã thanh toán', '2025-09-03', N'Tiền mặt',NULL),
('BAN14', 'NV14', 'DB14', N'Trống', NULL, NULL,NULL),
('BAN15', 'NV15', 'DB15', N'Có khách', NULL, NULL,NULL),
('BAN16', 'NV16', 'DB16', N'Đã thanh toán', '2025-09-04', N'Chuyển khoản',NULL),
('BAN17', 'NV17', 'DB17', N'Có khách', NULL, NULL,NULL),
('BAN18', 'NV18', 'DB18', N'Trống', NULL, NULL,NULL),
('BAN19', 'NV19', 'DB19', N'Đã thanh toán', '2025-09-04', N'Tiền mặt',NULL),
('BAN20', 'NV20', 'DB20', N'Có khách', NULL, NULL,NULL),
('BAN21', 'NV21', 'DB21', N'Đã thanh toán', '2025-09-05', N'Chuyển khoản',NULL),
('BAN22', 'NV22', 'DB22', N'Trống', NULL, NULL,NULL),
('BAN23', 'NV23', 'DB23', N'Có khách', NULL, NULL,NULL),
('BAN24', 'NV24', 'DB24', N'Đã thanh toán', '2025-09-06', N'Tiền mặt',NULL),
('BAN25', 'NV25', 'DB25', N'Trống', NULL, NULL,NULL);

---------------------------------------------------
-- 9. Kho
---------------------------------------------------
INSERT INTO Kho (MaMon, TenMon, SoLuongTon) VALUES
('B01', N'Bia Sài Gòn Lager (chai)', 120),
('B02', N'Bia Sài Gòn Special (chai)', 150),
('B03', N'Bia 333 Export (lon)', 130),
('B04', N'Tiger Beer (chai)', 140),
('B05', N'Tiger Crystal (chai)', 110),
('B06', N'Tiger Platinum (chai)', 125),
('B07', N'Heineken (chai)', 160),
('B08', N'Heineken Silver (chai)', 140),
('B09', N'Budweiser (chai)', 150),
('B10', N'Bud Light (chai)', 130),
('B11', N'Corona Extra (chai)', 120),
('B12', N'Corona Light (chai)', 110),
('B13', N'Stella Artois (chai)', 125),
('B14', N'Hoegaarden White (chai)', 130),
('B15', N'Hoegaarden Rosée (chai)', 140),
('B16', N'Leffe Blonde (chai)', 135),
('B17', N'Leffe Brune (chai)', 120),
('B18', N'Beck''s (chai)', 140),
('B19', N'Paulaner Weissbier (chai)', 150),
('B20', N'Erdinger Weissbier (chai)', 130),
('B21', N'Saigon Craft IPA (chai)', 120),
('B22', N'Pasteur Street Jasmine IPA (chai)', 140),
('B23', N'East West Pale Ale (chai)', 150),
('B24', N'Heart of Darkness Dream Alone Pale Ale (chai)', 160),
('B25', N'Heart of Darkness Kurtz''s Insane IPA (chai)', 170);

---------------------------------------------------
-- 10. CapNhatGia
---------------------------------------------------
INSERT INTO CapNhatGia (MaCapNhat, MaMon, NgayCapNhat, SoLanCapNhatTrongNgay, GiaMoi) VALUES
('CNG01', 'B01', '2025-09-01', 1, 90000),
('CNG02', 'B02', '2025-09-01', 1, 100000),
('CNG03', 'B03', '2025-09-01', 1, 80000),
('CNG04', 'B04', '2025-09-01', 1, 100000),
('CNG05', 'B05', '2025-09-01', 1, 110000),
('CNG06', 'B06', '2025-09-01', 1, 120000),
('CNG07', 'B07', '2025-09-01', 1, 110000),
('CNG08', 'B08', '2025-09-01', 1, 120000),
('CNG09', 'B09', '2025-09-01', 1, 120000),
('CNG10', 'B10', '2025-09-01', 1, 110000),
('CNG11', 'B11', '2025-09-01', 1, 150000),
('CNG12', 'B12', '2025-09-01', 1, 140000),
('CNG13', 'B13', '2025-09-01', 1, 140000),
('CNG14', 'B14', '2025-09-01', 1, 120000),
('CNG15', 'B15', '2025-09-01', 1, 130000),
('CNG16', 'B16', '2025-09-01', 1, 150000),
('CNG17', 'B17', '2025-09-01', 1, 160000),
('CNG18', 'B18', '2025-09-01', 1, 130000),
('CNG19', 'B19', '2025-09-01', 1, 180000),
('CNG20', 'B20', '2025-09-01', 1, 190000),
('CNG21', 'B21', '2025-09-01', 1, 150000),
('CNG22', 'B22', '2025-09-01', 1, 160000),
('CNG23', 'B23', '2025-09-01', 1, 170000),
('CNG24', 'B24', '2025-09-01', 1, 180000),
('CNG25', 'B25', '2025-09-01', 1, 190000);

--------------------------------------------------- 
-- 11. PhieuNhap 
--------------------------------------------------- 
INSERT INTO PhieuNhap (MaPhieuNhap, MaMon, NgayNhap, TongTien) VALUES 
('PN01', 'B01', '2025-09-01', 7200000), 
('PN02', 'B02', '2025-09-01', 9750000), 
('PN03', 'B03', '2025-09-01', 6500000), 
('PN04', 'B04', '2025-09-01', 9800000), 
('PN05', 'B05', '2025-09-01', 8250000), 
('PN06', 'B06', '2025-09-01', 10000000), 
('PN07', 'B07', '2025-09-01', 12000000), 
('PN08', 'B08', '2025-09-01', 10920000), 
('PN09', 'B09', '2025-09-01', 12000000), 
('PN10', 'B10', '2025-09-01', 9100000), 
('PN11', 'B11', '2025-09-01', 12000000), 
('PN12', 'B12', '2025-09-01', 10450000), 
('PN13', 'B13', '2025-09-01', 12500000), 
('PN14', 'B14', '2025-09-01', 11700000), 
('PN15', 'B15', '2025-09-01', 13300000), 
('PN16', 'B16', '2025-09-01', 14850000), 
('PN17', 'B17', '2025-09-01', 13800000), 
('PN18', 'B18', '2025-09-01', 13300000), 
('PN19', 'B19', '2025-09-01', 21000000), 
('PN20', 'B20', '2025-09-01', 19500000), 
('PN21', 'B21', '2025-09-01', 13200000), 
('PN22', 'B22', '2025-09-01', 16800000), 
('PN23', 'B23', '2025-09-01', 19500000), 
('PN24', 'B24', '2025-09-01', 22400000), 
('PN25', 'B25', '2025-09-01', 25500000);
---------------------------------------------------
-- 12. ChiTietPN
---------------------------------------------------
INSERT INTO ChiTietPN (MaPhieuNhap, SoLuongNhap, TenMonNhap, DonGia) VALUES
('PN01', 120, N'Bia Sài Gòn Lager (chai)', 60000),
('PN02', 150, N'Bia Sài Gòn Special (chai)', 65000),
('PN03', 130, N'Bia 333 Export (lon)', 50000),
('PN04', 140, N'Tiger Beer (chai)', 70000),
('PN05', 110, N'Tiger Crystal (chai)', 75000),
('PN06', 125, N'Tiger Platinum (chai)', 80000),
('PN07', 160, N'Heineken (chai)', 75000),
('PN08', 140, N'Heineken Silver (chai)', 78000),
('PN09', 150, N'Budweiser (chai)', 80000),
('PN10', 130, N'Bud Light (chai)', 70000),
('PN11', 120, N'Corona Extra (chai)', 100000),
('PN12', 110, N'Corona Light (chai)', 95000),
('PN13', 125, N'Stella Artois (chai)', 100000),
('PN14', 130, N'Hoegaarden White (chai)', 90000),
('PN15', 140, N'Hoegaarden Rosée (chai)', 95000),
('PN16', 135, N'Leffe Blonde (chai)', 110000),
('PN17', 120, N'Leffe Brune (chai)', 115000),
('PN18', 140, N'Beck''s (chai)', 95000),
('PN19', 150, N'Paulaner Weissbier (chai)', 140000),
('PN20', 130, N'Erdinger Weissbier (chai)', 150000),
('PN21', 120, N'Saigon Craft IPA (chai)', 110000),
('PN22', 140, N'Pasteur Street Jasmine IPA (chai)', 120000),
('PN23', 150, N'East West Pale Ale (chai)', 130000),
('PN24', 160, N'Heart of Darkness Dream Alone Pale Ale (chai)', 140000),
('PN25', 170, N'Heart of Darkness Kurtz''s Insane IPA (chai)', 150000);

---------------------------------------------------
-- 13. ChiTietHD
---------------------------------------------------
INSERT INTO ChiTietHD (MaMon, MaBan, SoLuong) VALUES
('B01', 'BAN01', 3),
('B05', 'BAN02', 2),
('B03', 'BAN03', 4),
('B07', 'BAN04', 1),
('B10', 'BAN05', 2),
('B04', 'BAN06', 3),
('B11', 'BAN07', 1),
('B02', 'BAN08', 5),
('B06', 'BAN09', 2),
('B12', 'BAN10', 1),
('B09', 'BAN11', 3),
('B08', 'BAN12', 4),
('B15', 'BAN13', 2),
('B13', 'BAN14', 1),
('B14', 'BAN15', 2),
('B20', 'BAN16', 1),
('B16', 'BAN17', 2),
('B17', 'BAN18', 3),
('B19', 'BAN19', 1),
('B18', 'BAN20', 2),
('B21', 'BAN21', 2),
('B23', 'BAN22', 1),
('B22', 'BAN23', 3),
('B24', 'BAN24', 2),
('B25', 'BAN25', 1);

GO
SELECT * FROM BangLuong;
SELECT * FROM Quyen;
SELECT * FROM LichLamViec;
SELECT * FROM NhanVien;
SELECT * FROM ChamCong;
SELECT * FROM KhachHang;
SELECT * FROM DatBan;
SELECT * FROM Ban;
SELECT * FROM ChiTietHD;
SELECT * FROM Kho;
SELECT * FROM CapNhatGia;
SELECT * FROM PhieuNhap;
SELECT * FROM ChiTietPN;
GO


-- =============================================
--					Au Gia Quoc
-- Chức năng: Quản lý Nhân viên và Lịch làm việc
-- =============================================


--					PROCEDURE

-- Procedure: Nhân viên chấm công
IF OBJECT_ID('sp_NhanVienChamCong', 'P') IS NOT NULL
    DROP PROCEDURE sp_NhanVienChamCong;
GO
CREATE OR ALTER PROCEDURE sp_NhanVienChamCong
    @NgayDiLam DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaNV CHAR(10);
    DECLARE @TenNV NVARCHAR(256);
    DECLARE @TrangThai NVARCHAR(20);
    
    SET @MaNV = USER_NAME();
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra mã nhân viên tồn tại
        SELECT @TenNV = TenNV, @TrangThai = TrangThai
        FROM NhanVien 
        WHERE MaNV = @MaNV;
        
        IF @TenNV IS NULL
        BEGIN
            RAISERROR(N'Mã nhân viên không tồn tại!', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra ngày chấm công hợp lệ (không được là tương lai)
        IF @NgayDiLam > CAST(GETDATE() AS DATE)
        BEGIN
            RAISERROR(N'Không thể chấm công cho ngày trong tương lai!', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra ngày không quá xa trong quá khứ (tùy chọn, ví dụ: không quá 7 ngày)
        IF DATEDIFF(DAY, @NgayDiLam, GETDATE()) > 7
        BEGIN
            RAISERROR(N'Không thể chấm công cho ngày quá 7 ngày trước!', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra trạng thái nhân viên
        IF @TrangThai = N'Nghỉ việc'
        BEGIN
            RAISERROR(N'Bạn đã nghỉ việc, không thể chấm công!', 16, 1);
            RETURN;
        END
        
        IF @TrangThai = N'Tạm nghỉ'
        BEGIN
            RAISERROR(N'Bạn đang ở trạng thái tạm nghỉ. Vui lòng liên hệ quản lý để cập nhật trạng thái!', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra đã chấm công chưa
        IF EXISTS (SELECT 1 FROM ChamCong WHERE MaNV = @MaNV AND NgayDiLam = @NgayDiLam)
        BEGIN
            RAISERROR(N'Bạn đã chấm công ngày này rồi!', 16, 1);
            RETURN;
        END
        
        -- Thêm bản ghi chấm công
        INSERT INTO ChamCong (NgayDiLam, MaNV)
        VALUES (@NgayDiLam, @MaNV);
        
        COMMIT TRANSACTION;
        
        PRINT N'Chấm công thành công cho ngày ' + CONVERT(VARCHAR(10), @NgayDiLam, 103);
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

IF OBJECT_ID('dbo.fn_TongNgayLamMotThang', 'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_TongNgayLamMotThang;
GO
--Function: Tính tổng ngày làm 1 tháng
CREATE FUNCTION fn_TongNgayLamMotThang
(
    @MaNV CHAR(10),
    @Thang INT,
    @Nam INT
)
RETURNS INT
AS
BEGIN
    DECLARE @TongNgay INT;

    SELECT @TongNgay = COUNT(DISTINCT NgayDiLam)
    FROM ChamCong
    WHERE MaNV = @MaNV
      AND MONTH(NgayDiLam) = @Thang
      AND YEAR(NgayDiLam) = @Nam;

    RETURN ISNULL(@TongNgay, 0);
END;
GO



-- Procedure: Tính lương tháng (Chỉ quản lý)
IF OBJECT_ID('sp_TinhLuongThang', 'P') IS NOT NULL
    DROP PROCEDURE sp_TinhLuongThang;
GO

CREATE PROCEDURE sp_TinhLuongThang
    @MaNV CHAR(10),
    @Thang INT,
    @Nam INT,
    @ThuongPhat NUMERIC(20,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @SoNgayLam INT;
    DECLARE @LuongMoiGio NUMERIC(20,2);
    DECLARE @TongLuong NUMERIC(20,2);
    DECLARE @MaLuong CHAR(15);
    DECLARE @SoGioMotNgay INT = 8;
    
    -- Kiểm tra quyền quản lý
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Bạn không có quyền thực hiện chức năng này!', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra nhân viên tồn tại
    IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = @MaNV)
    BEGIN
        RAISERROR(N'Mã nhân viên không tồn tại!', 16, 1);
        RETURN;
    END

    -- Validate tháng/năm
    IF @Thang < 1 OR @Thang > 12
    BEGIN
        RAISERROR(N'Tháng không hợp lệ! (1-12)', 16, 1);
        RETURN;
    END

    IF @Nam > YEAR(GETDATE())
    BEGIN
        RAISERROR(N'Năm không hợp lệ!', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Lấy lương/giờ của nhân viên
        SELECT @LuongMoiGio = LuongMoiGio
        FROM NhanVien
        WHERE MaNV = @MaNV;
        
        -- Tính số ngày làm
        SET @SoNgayLam = dbo.fn_TongNgayLamMotThang(@MaNV, @Thang, @Nam);
        
        -- Tính tổng lương
        SET @TongLuong = (@SoNgayLam * @SoGioMotNgay * @LuongMoiGio) + @ThuongPhat;
        
        -- Tạo mã lương: LNVXX_MMYYYY
        SET @MaLuong = 'L' + RTRIM(@MaNV) + '_' + 
                       RIGHT('00' + CAST(@Thang AS VARCHAR(2)), 2) + 
                       CAST(@Nam AS VARCHAR(4));
        
        -- Kiểm tra đã tính lương tháng này chưa
        IF EXISTS (SELECT 1 FROM BangLuong WHERE MaNV = @MaNV AND Thang = @Thang AND Nam = @Nam)
        BEGIN
            -- CẬP NHẬT lương đã tồn tại
            UPDATE BangLuong
            SET TongNgayLamMotThang = @SoNgayLam,
                ThuongPhat = @ThuongPhat,
                TongLuong = @TongLuong,
                NgayTinhLuong = GETDATE()
            WHERE MaNV = @MaNV AND Thang = @Thang AND Nam = @Nam;
            
            PRINT N'Đã cập nhật lương tháng ' + CAST(@Thang AS VARCHAR(2)) + '/' + CAST(@Nam AS VARCHAR(4));
        END
        ELSE
        BEGIN
            -- THÊM MỚI bản ghi lương
            INSERT INTO BangLuong (MaLuong, MaNV, Thang, Nam, TongNgayLamMotThang, ThuongPhat, TongLuong)
            VALUES (@MaLuong, @MaNV, @Thang, @Nam, @SoNgayLam, @ThuongPhat, @TongLuong);
            
            PRINT N'Đã tạo bảng lương tháng ' + CAST(@Thang AS VARCHAR(2)) + '/' + CAST(@Nam AS VARCHAR(4));
        END
        
        COMMIT TRANSACTION;
        
        -- Trả về kết quả
        SELECT 
            @MaNV AS MaNV,
            (SELECT TenNV FROM NhanVien WHERE MaNV = @MaNV) AS TenNV,
            @Thang AS Thang,
            @Nam AS Nam,
            @SoNgayLam AS SoNgayLam,
            @SoGioMotNgay AS SoGioMotNgay,
            @LuongMoiGio AS LuongMoiGio,
            @ThuongPhat AS ThuongPhat,
            @TongLuong AS TongLuong,
            @MaLuong AS MaLuong;
            
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO



-- Quay lại quyền gốc
REVERT;
GO-- Procedure: Thêm mới nhân viên (Chỉ quản lý)
IF OBJECT_ID('sp_ThemNhanVienMoi', 'P') IS NOT NULL
    DROP PROCEDURE sp_ThemNhanVienMoi;
GO
CREATE PROCEDURE sp_ThemNhanVienMoi
    @MaNV CHAR(10),
    @TenNV NVARCHAR(256),
    @ChucVu NVARCHAR(50),
    @NgaySinh DATE,
    @GioiTinh NCHAR(5),
    @LuongMoiGio NUMERIC(20,2),
    @MatKhau NVARCHAR(256),
    @MaQuyen CHAR(10),
	@TrangThai NVARCHAR(20) = N'Đang làm'
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0 
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được thêm nhân viên!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = @MaNV)
        BEGIN
            RAISERROR(N'Mã nhân viên %s đã tồn tại!', 16, 1, @MaNV);
            RETURN;
        END
        
        
        IF NOT EXISTS (SELECT 1 FROM Quyen WHERE MaQuyen = @MaQuyen)
        BEGIN
            RAISERROR(N'Mã quyền %s không tồn tại!', 16, 1, @MaQuyen);
            RETURN;
        END
        
        INSERT INTO NhanVien (
            MaNV, MaQuyen, 
            TenNV, ChucVu, NgaySinh, GioiTinh, 
            LuongMoiGio, MatKhau, TrangThai
        )
        VALUES (
            @MaNV, @MaQuyen,
            @TenNV, @ChucVu, @NgaySinh, @GioiTinh,
            @LuongMoiGio, @MatKhau, @TrangThai
        );
        
        COMMIT TRANSACTION;   
    END TRY
    BEGIN CATCH--
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

--Procedure: Xóa nhân viên cùng với tài khoản (Chỉ quản lý)
IF OBJECT_ID('sp_XoaNhanVien', 'P') IS NOT NULL
    DROP PROCEDURE sp_XoaNhanVien;
GO
CREATE OR ALTER PROCEDURE sp_XoaNhanVien
    @MaNV CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0 
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được xóa nhân viên!', 16, 1);
        RETURN;
    END

    DECLARE @SQL NVARCHAR(MAX);
    DECLARE @TenNV NVARCHAR(256);
    DECLARE @SoChamCong INT;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Lấy thông tin nhân viên
        SELECT @TenNV = TenNV
        FROM NhanVien
        WHERE MaNV = @MaNV;
        
        IF @TenNV IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy nhân viên với mã: %s', 16, 1, @MaNV);
            RETURN;
        END
        
        -- Đếm số lần chấm công
        SELECT @SoChamCong = COUNT(*) 
        FROM ChamCong 
        WHERE MaNV = @MaNV;
        
        IF @SoChamCong > 0
        BEGIN
            -- Đã có chấm công: Chuyển sang "Nghỉ việc"
            UPDATE NhanVien
            SET TrangThai = N'Nghỉ việc'
            WHERE MaNV = @MaNV;
            
            PRINT N'THÔNG BÁO: CHUYỂN TRẠNG THÁI NHÂN VIÊN';
            PRINT N'Mã NV: ' + @MaNV;
            PRINT N'Tên NV: ' + @TenNV;
            PRINT N'Số lần chấm công: ' + CAST(@SoChamCong AS NVARCHAR);
            PRINT N'';
            PRINT N'Nhân viên đã có dữ liệu chấm công.';
            PRINT N'Đã chuyển trạng thái sang "Nghỉ việc"';
            PRINT N'';
        END
        ELSE
        BEGIN
            DELETE FROM Ban WHERE MaNV = @MaNV;
            
            -- Xóa nhân viên
            DELETE FROM NhanVien WHERE MaNV = @MaNV;
            
            -- Xóa USER
            IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = @MaNV)
            BEGIN
                SET @SQL = N'DROP USER ' + QUOTENAME(@MaNV);
                EXEC sp_executesql @SQL;
            END
            
            -- Xóa LOGIN
            IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = @MaNV)
            BEGIN
                SET @SQL = N'DROP LOGIN ' + QUOTENAME(@MaNV);
                EXEC sp_executesql @SQL;
            END
            
            PRINT N'ĐÃ XÓA NHÂN VIÊN HOÀN TOÀN';
            PRINT N'Mã NV: ' + @MaNV;
            PRINT N'Tên NV: ' + @TenNV;
            PRINT N'';
            PRINT N' Đã xóa thông tin nhân viên';
            PRINT N' Đã xóa USER và LOGIN';
            PRINT N'';
        END
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

--Procedure: Tạo Login/User cho nhân viên
IF OBJECT_ID('sp_TaoTaiKhoanNhanVien', 'P') IS NOT NULL
    DROP PROCEDURE sp_TaoTaiKhoanNhanVien;
GO
CREATE OR ALTER PROCEDURE sp_TaoTaiKhoanNhanVien
    @MaNV CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được phép tạo tài khoản nhân viên!', 16, 1);

        RETURN;
    END;

    DECLARE 
        @MatKhau NVARCHAR(256),
        @MaQuyen CHAR(10),
        @RoleName NVARCHAR(50),
        @SQL NVARCHAR(MAX);

    SELECT 
        @MatKhau = MatKhau,
        @MaQuyen = MaQuyen
    FROM NhanVien
    WHERE MaNV = @MaNV;

    IF @MatKhau IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy nhân viên có mã: %s', 16, 1, @MaNV);
        RETURN;
    END;

    BEGIN TRY
        PRINT N'Bắt đầu tạo tài khoản cho ' + @MaNV;

        IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = @MaNV)
        BEGIN
            SET @SQL = N'DROP LOGIN ' + QUOTENAME(@MaNV);
            EXEC sp_executesql @SQL;
            PRINT N'Đã xóa login cũ: ' + @MaNV;
        END;

        SET @SQL = N'CREATE LOGIN ' + QUOTENAME(@MaNV) +
                   N' WITH PASSWORD = ''' + @MatKhau + ''', CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF';
        EXEC sp_executesql @SQL;
        PRINT N'Đã tạo LOGIN: ' + @MaNV;

        IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = @MaNV)
        BEGIN
            SET @SQL = N'DROP USER ' + QUOTENAME(@MaNV);
            EXEC sp_executesql @SQL;
            PRINT N'Đã xóa USER cũ: ' + @MaNV;
        END;

        SET @SQL = N'CREATE USER ' + QUOTENAME(@MaNV) +
                   N' FOR LOGIN ' + QUOTENAME(@MaNV);
        EXEC sp_executesql @SQL;
        PRINT N'Đã tạo USER: ' + @MaNV;

        -- Xác định Role tương ứng với MaQuyen
        SET @RoleName = CASE @MaQuyen
            WHEN 'Q01' THEN 'Role_QuanLy'
            WHEN 'Q02' THEN 'Role_PhucVu'
            WHEN 'Q03' THEN 'Role_ThuNgan'
            WHEN 'Q04' THEN 'Role_Bep'
            WHEN 'Q05' THEN 'Role_BaoVe'
            ELSE NULL
        END;

        IF @RoleName IS NOT NULL
        BEGIN
            SET @SQL = N'ALTER ROLE ' + QUOTENAME(@RoleName) +
                       N' ADD MEMBER ' + QUOTENAME(@MaNV);
            EXEC sp_executesql @SQL;
            PRINT N'Đã gán quyền ' + @RoleName + N' cho ' + @MaNV;
        END
        ELSE
        BEGIN
            PRINT N'Không xác định được quyền cho ' + @MaNV;
        END;

        PRINT N'HOÀN TẤT TẠO TÀI KHOẢN NHÂN VIÊN ' + @MaNV;
    END TRY
    BEGIN CATCH
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        PRINT N'LỖI: ' + @Err;
        RAISERROR(@Err, 16, 1);
    END CATCH
END;
GO
-- Procedure: Báo cáo lương chi tiết theo tháng
IF OBJECT_ID('sp_BaoCaoLuongThang', 'P') IS NOT NULL
    DROP PROCEDURE sp_BaoCaoLuongThang;
GO
CREATE PROCEDURE sp_BaoCaoLuongThang
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Nếu không truyền tháng/năm thì lấy tháng hiện tại
    IF @Thang IS NULL
        SET @Thang = MONTH(GETDATE());
    
    IF @Nam IS NULL
        SET @Nam = YEAR(GETDATE());
    
    SELECT 
        nv.MaNV,
        nv.TenNV,
        nv.ChucVu,
        nv.LuongMoiGio,
        dbo.fn_TongNgayLamMotThang(nv.MaNV, @Thang, @Nam) AS SoNgayLam,
        (dbo.fn_TongNgayLamMotThang(nv.MaNV, @Thang, @Nam) * 8) AS TongGioLam,
        (dbo.fn_TongNgayLamMotThang(nv.MaNV, @Thang, @Nam) * 8 * nv.LuongMoiGio) AS LuongCoBan,
        ISNULL(bl.ThuongPhat, 0) AS ThuongPhat,
        ISNULL(bl.TongLuong, 0) AS TongLuong,
        CASE 
            WHEN bl.MaLuong IS NULL THEN N'Chưa tính'
            ELSE N'Đã tính'
        END AS TrangThaiTinhLuong
    FROM NhanVien nv
    LEFT JOIN BangLuong bl ON nv.MaNV = bl.MaNV
        AND bl.MaLuong LIKE 'L' + nv.MaNV + '_' + 
            RIGHT('0' + CAST(@Thang AS VARCHAR(2)), 2) + 
            CAST(@Nam AS VARCHAR(4))
    WHERE nv.TrangThai = N'Đang làm'
    ORDER BY nv.MaNV;
END;
GO

-- =============================================
-- PROCEDURE: ĐỔI MẬT KHẨU NHÂN VIÊN (Chỉ quản lý)
-- Cho phép quản lý đổi mật khẩu của nhân viên
-- =============================================
IF OBJECT_ID('sp_DoiMatKhau', 'P') IS NOT NULL
    DROP PROCEDURE sp_DoiMatKhau;
GO

CREATE PROCEDURE sp_DoiMatKhau
    @MaNV CHAR(10),
    @MatKhauMoi NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra quyền: Chỉ quản lý mới được đổi mật khẩu
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền đổi mật khẩu!', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra nhân viên tồn tại
        IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = @MaNV)
        BEGIN
            RAISERROR(N'Không tìm thấy nhân viên với mã: %s', 16, 1, @MaNV);
            RETURN;
        END
        
        -- Validate mật khẩu mới
        IF LEN(@MatKhauMoi) < 3
        BEGIN
            RAISERROR(N'Mật khẩu mới phải có ít nhất 6 ký tự!', 16, 1);
            RETURN;
        END
        
        -- Cập nhật mật khẩu mới trong bảng NhanVien
        UPDATE NhanVien 
        SET MatKhau = @MatKhauMoi 
        WHERE MaNV = @MaNV;
        
        -- Cập nhật mật khẩu cho Login (nếu có)
        DECLARE @SQL NVARCHAR(MAX);
        IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = @MaNV)
        BEGIN
            SET @SQL = N'ALTER LOGIN ' + QUOTENAME(@MaNV) + 
                       N' WITH PASSWORD = ''' + @MatKhauMoi + ''', CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF';
            EXEC sp_executesql @SQL;
        END
        
        COMMIT TRANSACTION;
        
        PRINT N'Đổi mật khẩu thành công!';
        PRINT N'Mã NV: ' + @MaNV;
        PRINT N'Thời gian: ' + CONVERT(NVARCHAR, GETDATE(), 120);
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO


IF OBJECT_ID('trg_KiemTraChamCongTrung', 'TR') IS NOT NULL
    DROP TRIGGER trg_KiemTraChamCongTrung;
GO
--Trigger: Kiểm tra chấm công > 1 lần/ngày
CREATE TRIGGER trg_KiemTraChamCongTrung
ON ChamCong
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaNV CHAR(10);
    DECLARE @NgayDiLam DATE;
    DECLARE @SoLanChamCong INT;
    
    SELECT @MaNV = MaNV, @NgayDiLam = NgayDiLam FROM inserted;
    
    -- Kiểm tra đã chấm công ngày này chưa
    SELECT @SoLanChamCong = COUNT(*)
    FROM ChamCong
    WHERE MaNV = @MaNV AND NgayDiLam = @NgayDiLam;
    
    IF @SoLanChamCong > 0
    BEGIN
        RAISERROR(N'Nhân viên đã chấm công ngày này rồi! Một ngày chỉ được chấm công 1 lần (8 giờ).', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    INSERT INTO ChamCong (NgayDiLam, MaNV)
    SELECT NgayDiLam, MaNV FROM inserted;
    
    PRINT N'Chấm công thành công - Tính 8 giờ làm việc';
END;
GO

-- VIEW CHO NHÂN VIÊN XEM DỮ LIỆU CỦA MÌNH

-- View: Thông tin cá nhân nhân viên
IF OBJECT_ID('vw_ThongTinCaNhan', 'V') IS NOT NULL
    DROP VIEW vw_ThongTinCaNhan;
GO
CREATE VIEW vw_ThongTinCaNhan AS
SELECT 
    nv.MaNV,
    nv.TenNV,
    nv.ChucVu,
    nv.NgaySinh,
    nv.GioiTinh,
    nv.LuongMoiGio,
    nv.MaCa,
    llv.GioBD,
    llv.GioKT,
    nv.MaQuyen,
    q.TenQuyen,
	nv.MatKhau,
	nv.TrangThai
FROM NhanVien nv
LEFT JOIN LichLamViec llv ON nv.MaCa = llv.MaCa
INNER JOIN Quyen q ON nv.MaQuyen = q.MaQuyen
WHERE nv.MaNV = USER_NAME();  -- Chỉ xem thông tin của chính mình
GO

-- View: Chấm công cá nhân
IF OBJECT_ID('vw_ChamCongCaNhan', 'V') IS NOT NULL
    DROP VIEW vw_ChamCongCaNhan;
GO
CREATE VIEW vw_ChamCongCaNhan AS
SELECT 
    cc.NgayDiLam,
    cc.MaNV,
    nv.TenNV,
    nv.ChucVu,
    8 AS SoGioLam
FROM ChamCong cc
INNER JOIN NhanVien nv ON cc.MaNV = nv.MaNV
WHERE cc.MaNV = USER_NAME();
GO


-- View: Bảng lương cá nhân 
IF OBJECT_ID('vw_BangLuongCaNhan', 'V') IS NOT NULL
    DROP VIEW vw_BangLuongCaNhan;
GO

CREATE VIEW vw_BangLuongCaNhan AS
SELECT 
    bl.MaLuong,
    bl.MaNV,
    nv.TenNV,
    nv.ChucVu,
    bl.Thang,
    bl.Nam,
    bl.TongNgayLamMotThang,
    bl.ThuongPhat,
    bl.TongLuong,
    nv.LuongMoiGio,
    bl.NgayTinhLuong
FROM BangLuong bl
INNER JOIN NhanVien nv ON bl.MaNV = nv.MaNV
WHERE bl.MaNV = USER_NAME()  -- Chỉ xem lương của mình
GO

-- View: Thông tin lương theo tháng
IF OBJECT_ID('vw_ThongTinLuongTheoThang', 'V') IS NOT NULL
    DROP VIEW vw_ThongTinLuongTheoThang;
GO
CREATE VIEW vw_ThongTinLuongTheoThang
AS
SELECT 
    nv.MaNV,
    nv.TenNV,
    nv.ChucVu,
    nv.LuongMoiGio,
    MONTH(cc.NgayDiLam) AS Thang,
    YEAR(cc.NgayDiLam) AS Nam,
    dbo.fn_TongNgayLamMotThang(nv.MaNV, MONTH(cc.NgayDiLam), YEAR(cc.NgayDiLam)) AS SoNgayLam,
    (dbo.fn_TongNgayLamMotThang(nv.MaNV, MONTH(cc.NgayDiLam), YEAR(cc.NgayDiLam)) * 8 * nv.LuongMoiGio) AS LuongCoBan
FROM NhanVien nv
INNER JOIN ChamCong cc ON nv.MaNV = cc.MaNV
WHERE nv.TrangThai = N'Đang làm'
GROUP BY nv.MaNV, nv.TenNV, nv.ChucVu, nv.LuongMoiGio, MONTH(cc.NgayDiLam), YEAR(cc.NgayDiLam);
GO


-- =============================================
--						END
--					Au Gia Quoc
-- Chức năng: Quản lý Nhân viên và Lịch làm việc
-- =============================================



-- =============================================
--						Thiện
-- Chức năng: Quản Lý Bnaf & Đặt Bàn
-- =============================================

USE QuanLyQuanBar;
GO


--VIEW: DANH SÁCH BÀN ĐẦY ĐỦ 

IF OBJECT_ID('vw_DanhSachBan', 'V') IS NOT NULL
    DROP VIEW vw_DanhSachBan;
GO

CREATE VIEW vw_DanhSachBan AS
SELECT 
    b.MaBan,
    b.TrangThaiBan,
    b.NgayThanhToan,
    b.HinhThucTT,
    b.TongTien,
    b.MaNV,
    nv.TenNV,  -- Đổi từ TenNhanVien thành TenNV cho đúng code C#
    b.MaDatBan,
    db.MaKH,
    kh.TenKH,
    kh.SDT,
    db.NgayDat,
    db.TrangThaiDatBan
FROM Ban b
LEFT JOIN NhanVien nv ON b.MaNV = nv.MaNV
LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH;
GO

--  PROCEDURE: LẤY DANH SÁCH BÀN THEO TRẠNG THÁI


IF OBJECT_ID('sp_LayDanhSachBan', 'P') IS NOT NULL
    DROP PROCEDURE sp_LayDanhSachBan;
GO

CREATE PROCEDURE sp_LayDanhSachBan
    @TrangThai NVARCHAR(50) = NULL  -- NULL = Tất cả
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT * FROM vw_DanhSachBan
    WHERE @TrangThai IS NULL OR TrangThaiBan = @TrangThai
    ORDER BY MaBan;
END;
GO


--  PROCEDURE: Thêm bàn mới  (Chỉ có Quản lý (NV01)mới được quyền)

IF OBJECT_ID('sp_ThemBan', 'P') IS NOT NULL
    DROP PROCEDURE sp_ThemBan;
GO

CREATE PROCEDURE sp_ThemBan
    @MaBan CHAR(10),
    @MaNV CHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền thêm bàn!', 16, 1);
        RETURN;
    END
    
    IF EXISTS (SELECT 1 FROM Ban WHERE MaBan = @MaBan)
    BEGIN
        RAISERROR(N'Mã bàn đã tồn tại!', 16, 1);
        RETURN;
    END
    
    IF @MaNV IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM NhanVien WHERE MaNV = @MaNV AND MaQuyen = 'Q02'
    )
    BEGIN
        RAISERROR(N'Nhân viên không hợp lệ!', 16, 1);
        RETURN;
    END
    
    INSERT INTO Ban (MaBan, MaNV, MaDatBan, TrangThaiBan, NgayThanhToan, HinhThucTT)
    VALUES (@MaBan, @MaNV, NULL, N'Trống', NULL, NULL);
    
    PRINT N'Đã thêm bàn ' + @MaBan;
END;
GO


--  PROCEDURE: cập nhật trạng thái bàn 

IF OBJECT_ID('sp_CapNhatTrangThaiBan', 'P') IS NOT NULL
    DROP PROCEDURE sp_CapNhatTrangThaiBan;
GO

CREATE PROCEDURE sp_CapNhatTrangThaiBan
    @MaBan CHAR(10),
    @TrangThaiBan NVARCHAR(50),
    @NgayThanhToan DATE = NULL,
    @HinhThucTT NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF NOT EXISTS (SELECT 1 FROM Ban WHERE MaBan = @MaBan)
        BEGIN
            RAISERROR(N'Bàn không tồn tại!', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra quyền
        DECLARE @MaNV_PhuTrach CHAR(10);
        SELECT @MaNV_PhuTrach = MaNV FROM Ban WHERE MaBan = @MaBan;
        
        IF IS_MEMBER('Role_QuanLy') = 0 
           AND USER_NAME() <> @MaNV_PhuTrach
        BEGIN
            RAISERROR(N'Bạn không có quyền cập nhật bàn này!', 16, 1);
            RETURN;
        END
        
        -- Cập nhật
        UPDATE Ban
        SET TrangThaiBan = @TrangThaiBan,
            NgayThanhToan = @NgayThanhToan,
            HinhThucTT = @HinhThucTT
        WHERE MaBan = @MaBan;
        
        -- Nếu thanh toán xong, xóa đặt bàn
        IF @TrangThaiBan = N'Đã thanh toán'
        BEGIN
            UPDATE Ban SET MaDatBan = NULL WHERE MaBan = @MaBan;
        END
        
        COMMIT TRANSACTION;
        PRINT N'Đã cập nhật bàn ' + @MaBan;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


--  PROCEDURE: xóa bàn  (Quản lý)

CREATE OR ALTER PROCEDURE sp_XoaBan
    @MaBan CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền xóa bàn!', 16, 1);
        RETURN;
    END
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @TrangThai NVARCHAR(50);
        SELECT @TrangThai = TrangThaiBan FROM Ban WHERE MaBan = @MaBan;
        
        IF @TrangThai IS NULL
        BEGIN
            RAISERROR(N'Bàn không tồn tại!', 16, 1);
            RETURN;
        END
        
        -- KIỂM TRA KỸ HƠN: Không cho xóa nếu bàn đang có khách hoặc có dữ liệu
        IF @TrangThai IN (N'Có khách', N'Đã đặt', N'Đang dọn')
        BEGIN
            RAISERROR(N'Không thể xóa bàn đang sử dụng (Trạng thái: %s)!', 16, 1, @TrangThai);
            RETURN;
        END
        
        -- KIỂM TRA CÓ DỮ LIỆU TRONG ChiTietHD KHÔNG
        IF EXISTS (SELECT 1 FROM ChiTietHD WHERE MaBan = @MaBan)
        BEGIN
            RAISERROR(N'Bàn có dữ liệu hóa đơn. Vui lòng xóa hóa đơn trước!', 16, 1);
            RETURN;
        END
        
        -- KIỂM TRA CÓ DỮ LIỆU TRONG LichSuBan KHÔNG
        IF EXISTS (SELECT 1 FROM LichSuBan WHERE MaBan = @MaBan)
        BEGIN
            RAISERROR(N'Bàn có dữ liệu lịch sử. Vui lòng xóa lịch sử trước!', 16, 1);
            RETURN;
        END
        
        -- XÓA THEO THỨ TỰ ĐÚNG (quan trọng)
        
        -- 1. First, remove any DatBan reference by setting MaDatBan to NULL
        UPDATE Ban SET MaDatBan = NULL WHERE MaBan = @MaBan;
        
        -- 2. Then delete from ChiTietHD (should be empty based on check above, but just in case)
        DELETE FROM ChiTietHD WHERE MaBan = @MaBan;
        
        -- 3. Delete from LichSuBan (should be empty based on check above, but just in case)
        DELETE FROM LichSuBan WHERE MaBan = @MaBan;
        
        -- 4. Finally delete the Ban record
        DELETE FROM Ban WHERE MaBan = @MaBan;
        
        COMMIT TRANSACTION;
        
        PRINT N'Đã xóa bàn ' + @MaBan + N' thành công!';
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMsg, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO
--  PROCEDURE: THÊM/CẬP NHẬT KHÁCH HÀNG

IF OBJECT_ID('sp_LuuKhachHang', 'P') IS NOT NULL
    DROP PROCEDURE sp_LuuKhachHang;
GO

CREATE PROCEDURE sp_LuuKhachHang
    @MaKH CHAR(10) OUTPUT,
    @TenKH NVARCHAR(256),
    @SDT CHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra SĐT đã tồn tại
        IF EXISTS (SELECT 1 FROM KhachHang WHERE SDT = @SDT)
        BEGIN
            SELECT @MaKH = MaKH FROM KhachHang WHERE SDT = @SDT;
            
            -- Cập nhật tên nếu khác
            UPDATE KhachHang 
            SET TenKH = @TenKH 
            WHERE MaKH = @MaKH AND TenKH <> @TenKH;
            
            PRINT N'Khách hàng đã có: ' + @MaKH;
        END
        ELSE
        BEGIN
            -- Tạo mã mới
            DECLARE @CountKH INT;
            SELECT @CountKH = ISNULL(MAX(CAST(SUBSTRING(MaKH, 3, 8) AS INT)), 0) 
            FROM KhachHang;
            SET @MaKH = 'KH' + RIGHT('00' + CAST(@CountKH + 1 AS VARCHAR(3)), 2);
            
            INSERT INTO KhachHang (MaKH, TenKH, SDT)
            VALUES (@MaKH, @TenKH, @SDT);
            
            PRINT N'Đã thêm khách hàng: ' + @MaKH;
        END
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


--  PROCEDURE: ĐẶT BÀN TRƯỚC

IF OBJECT_ID('sp_DatBan', 'P') IS NOT NULL
    DROP PROCEDURE sp_DatBan;
GO

CREATE PROCEDURE sp_DatBan
    @MaBan CHAR(10),
    @TenKH NVARCHAR(256),
    @SDT CHAR(15),
    @NgayDat DATE,
    @MaNV CHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra bàn trống
        DECLARE @TrangThai NVARCHAR(50);
        SELECT @TrangThai = TrangThaiBan FROM Ban WHERE MaBan = @MaBan;
        
        IF @TrangThai IS NULL
        BEGIN
            RAISERROR(N'Bàn không tồn tại!', 16, 1);
            RETURN;
        END
        
        IF @TrangThai <> N'Trống'
        BEGIN
            RAISERROR(N'Bàn đã có người đặt hoặc đang sử dụng!', 16, 1);
            RETURN;
        END
        
        -- Lưu khách hàng
        DECLARE @MaKH CHAR(10);
        EXEC sp_LuuKhachHang @MaKH OUTPUT, @TenKH, @SDT;
        
        -- Tạo mã đặt bàn
        DECLARE @MaDatBan CHAR(10);
        DECLARE @CountDB INT;
        SELECT @CountDB = ISNULL(MAX(CAST(SUBSTRING(MaDatBan, 3, 8) AS INT)), 0) 
        FROM DatBan;
        SET @MaDatBan = 'DB' + RIGHT('00' + CAST(@CountDB + 1 AS VARCHAR(3)), 2);
        
        -- Thêm đặt bàn
        INSERT INTO DatBan (MaDatBan, MaKH, NgayDat, TrangThaiDatBan)
        VALUES (@MaDatBan, @MaKH, @NgayDat, N'Đã đặt');
        
        -- Cập nhật bàn
        UPDATE Ban
        SET MaDatBan = @MaDatBan,
            TrangThaiBan = N'Đã đặt',
            MaNV = ISNULL(@MaNV, MaNV)
        WHERE MaBan = @MaBan;
        
        COMMIT TRANSACTION;
        
        PRINT N'Đã đặt bàn ' + @MaBan + N' cho ' + @TenKH;
        SELECT @MaDatBan AS MaDatBan, @MaKH AS MaKH;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


--  PROCEDURE: PHÂN CÔNG NHÂN VIÊN (Quản lý)

IF OBJECT_ID('sp_PhanCongNhanVien', 'P') IS NOT NULL
    DROP PROCEDURE sp_PhanCongNhanVien;
GO

CREATE PROCEDURE sp_PhanCongNhanVien
    @MaBan CHAR(10),
    @MaNV CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền phân công!', 16, 1);
        RETURN;
    END
    
    IF NOT EXISTS (
        SELECT 1 FROM NhanVien WHERE MaNV = @MaNV AND MaQuyen = 'Q02'
    )
    BEGIN
        RAISERROR(N'Chỉ có thể phân công nhân viên phục vụ!', 16, 1);
        RETURN;
    END
    
    UPDATE Ban SET MaNV = @MaNV WHERE MaBan = @MaBan;
    PRINT N'Đã phân công ' + @MaNV + N' cho bàn ' + @MaBan;
END;
GO


-- xóa khách hàng

IF OBJECT_ID('sp_XoaKhachHang', 'P') IS NOT NULL
    DROP PROCEDURE sp_XoaKhachHang;
GO

CREATE OR ALTER PROCEDURE sp_XoaKhachHang
    @MaKH CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- ⭐⭐ KIỂM TRA XEM KHÁCH HÀNG CÓ TRONG DATBAN KHÔNG ⭐⭐
        DECLARE @SoDatBan INT;
        SELECT @SoDatBan = COUNT(*)
        FROM DatBan
        WHERE MaKH = @MaKH;
        
        IF @SoDatBan > 0
        BEGIN
            -- ⭐⭐ NẾU CÓ ĐẶT BÀN, HỎI NGƯỜI DÙNG CÓ MUỐN XÓA LUÔN KHÔNG ⭐⭐
            DECLARE @TenKH NVARCHAR(256);
            SELECT @TenKH = TenKH FROM KhachHang WHERE MaKH = @MaKH;
            
            DECLARE @Msg NVARCHAR(500) = N'⚠️ KHÁCH HÀNG "' + @TenKH + N'" CÓ ' + 
                                       CAST(@SoDatBan AS NVARCHAR) + 
                                       N' ĐƠN ĐẶT BÀN.\n\n' +
                                       N'Bạn có muốn:\n' +
                                       N'1. XÓA LUÔN khách hàng và đơn đặt bàn?\n' +
                                       N'2. Giữ lại khách hàng?\n\n' +
                                       N'Chọn YES để xóa hoàn toàn, NO để hủy.';
            
            -- ⭐⭐ HIỂN THỊ THÔNG BÁO TRONG C# SẼ KHÁC, NHƯNG TẠM THỜI RAISE LỖI ⭐⭐
            RAISERROR(@Msg, 16, 1);
            RETURN;
        END
        
        -- ⭐⭐ NẾU KHÔNG CÓ ĐẶT BÀN, XÓA BÌNH THƯỜNG ⭐⭐
        DELETE FROM KhachHang WHERE MaKH = @MaKH;
        
        COMMIT TRANSACTION;
        
        PRINT N'✓ Đã xóa khách hàng ' + @MaKH;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMsg, 1;
    END CATCH
END;
GO



-- =============================================
--						END
--						Thiện
-- Chức năng: Quản Lý Bnaf & Đặt Bàn
-- =============================================




-- =============================================
--						Trực
-- Chức năng: Quản lý hóa đơn 
-- =============================================

--1. function tính tổng tiền của bàn 
CREATE OR ALTER FUNCTION fn_TinhTongTien(@MaBan CHAR(10))
RETURNS DECIMAL(18,2)
AS
BEGIN
    RETURN ISNULL((
        SELECT SUM(ct.SoLuong * cng.GiaMoi)
        FROM ChiTietHD ct
        JOIN (
            SELECT MaMon, GiaMoi,
                   ROW_NUMBER() OVER (PARTITION BY MaMon ORDER BY NgayCapNhat DESC, SoLanCapNhatTrongNgay DESC) as rn
            FROM CapNhatGia
        ) cng ON ct.MaMon = cng.MaMon AND cng.rn = 1
        WHERE ct.MaBan = @MaBan
    ), 0);
END;
GO

--2.proc thêm món vào bàn 
CREATE OR ALTER PROCEDURE sp_ThemMonVaoHoaDon
    @MaBan CHAR(10),
    @MaMon CHAR(10),
    @SoLuong INT = 1
AS
BEGIN
    IF EXISTS(SELECT 1 FROM ChiTietHD WHERE MaBan=@MaBan AND MaMon=@MaMon)
        UPDATE ChiTietHD SET SoLuong = SoLuong + @SoLuong 
        WHERE MaBan=@MaBan AND MaMon=@MaMon;
    ELSE
        INSERT INTO ChiTietHD VALUES (@MaMon, @MaBan, @SoLuong);
        
    UPDATE Ban SET TrangThaiBan = N'Có khách' WHERE MaBan=@MaBan;
END;
GO

--3. proc xóa món khỏi bàn
CREATE OR ALTER PROCEDURE sp_XoaMonKhoiHoaDon
    @MaBan CHAR(10),
    @MaMon CHAR(10)
AS
BEGIN
    DELETE FROM ChiTietHD WHERE MaBan=@MaBan AND MaMon=@MaMon;
END;
GO

--4. thanh toán hóa đơn 
CREATE OR ALTER PROCEDURE sp_ThanhToanHoaDon
    @MaBan CHAR(10),
    @HinhThucTT NVARCHAR(50) = N'Tiền mặt'
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;
    
    -- KIỂM TRA BÀN ĐÃ THANH TOÁN CHƯA
    IF EXISTS (SELECT 1 FROM Ban WHERE MaBan = @MaBan AND TrangThaiBan = N'Đã thanh toán')
    BEGIN
        ROLLBACK TRANSACTION;
        RETURN -1; -- Trả về -1 nếu đã thanh toán
    END
    
    -- Lấy tổng tiền
    DECLARE @TongTien DECIMAL(18,2);
    SELECT @TongTien = dbo.fn_TinhTongTien(@MaBan);
    
    -- Cập nhật trạng thái bàn và tổng tiền (THANH TOÁN)
    UPDATE Ban 
    SET TrangThaiBan = N'Đã thanh toán',
        NgayThanhToan = GETDATE(),
        HinhThucTT = @HinhThucTT,
        TongTien = @TongTien
    WHERE MaBan = @MaBan;
    
    -- KIỂM TRA VÀ LƯU LỊCH SỬ (CHỈ KHI CHƯA CÓ)
    IF NOT EXISTS (
        SELECT 1 FROM LichSuBan 
        WHERE MaBan = @MaBan 
        AND NgayThanhToan = CAST(GETDATE() AS DATE)
        AND ThoiDiemTT = CONVERT(TIME, GETDATE())
    )
    BEGIN
        INSERT INTO LichSuBan (MaBan, ThoiDiemTT, NgayThanhToan)
        VALUES (@MaBan, CONVERT(TIME, GETDATE()), CAST(GETDATE() AS DATE));
    END
    
    -- Xóa chi tiết hóa đơn sau thanh toán
    DELETE FROM ChiTietHD WHERE MaBan = @MaBan;
    
    COMMIT TRANSACTION;
    
    -- Trả về tổng tiền (>0 nếu thành công)
    SELECT @TongTien AS TongTien;
END;
GO
--5. lấy chi tiết hóa đơn
CREATE OR ALTER PROCEDURE sp_GetChiTietHoaDon
    @MaBan CHAR(10)
AS
BEGIN
    SELECT 
        k.MaMon,
        k.TenMon,
        ct.SoLuong,
        cng.GiaMoi AS DonGia,
        (ct.SoLuong * cng.GiaMoi) AS ThanhTien
    FROM ChiTietHD ct
    JOIN Kho k ON ct.MaMon = k.MaMon
    JOIN (
        SELECT MaMon, GiaMoi,
               ROW_NUMBER() OVER (PARTITION BY MaMon ORDER BY NgayCapNhat DESC, SoLanCapNhatTrongNgay DESC) as rn
        FROM CapNhatGia
    ) cng ON ct.MaMon = cng.MaMon AND cng.rn = 1
    WHERE ct.MaBan = @MaBan;
END;
GO

--6. proc thống kê doanh thu 
CREATE OR ALTER PROCEDURE sp_ThongKeDoanhThu
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL
AS
BEGIN
    IF @TuNgay IS NULL SET @TuNgay = DATEADD(DAY, -30, GETDATE());
    IF @DenNgay IS NULL SET @DenNgay = GETDATE();
    
    SELECT 
        NgayThanhToan AS Ngay,
        COUNT(*) AS SoHoaDon,
        SUM(TongTien) AS TongDoanhThu  -- Lấy từ cột TongTien
    FROM Ban 
    WHERE NgayThanhToan BETWEEN @TuNgay AND @DenNgay
    AND TrangThaiBan = N'Đã thanh toán'
    AND TongTien IS NOT NULL
    GROUP BY NgayThanhToan
    ORDER BY NgayThanhToan;
END;
GO


--7. trigger tự động trừ tồn kho 
CREATE OR ALTER TRIGGER trg_TruTonKho
ON ChiTietHD
AFTER INSERT
AS
BEGIN
    UPDATE k
    SET k.SoLuongTon = k.SoLuongTon - i.SoLuong
    FROM Kho k
    INNER JOIN inserted i ON k.MaMon = i.MaMon;
END;
GO
--8. lưu lịch sử hóa đơn
-- Sửa trigger để cập nhật tổng tiền
CREATE OR ALTER TRIGGER trg_LuuLichSuBan
ON Ban
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Chỉ xử lý khi chuyển sang trạng thái "Đã thanh toán"
    IF UPDATE(TrangThaiBan)
    BEGIN
        -- Cập nhật tổng tiền vào bảng Ban
        UPDATE b
        SET TongTien = dbo.fn_TinhTongTien(i.MaBan)
        FROM Ban b
        INNER JOIN inserted i ON b.MaBan = i.MaBan
        WHERE i.TrangThaiBan = N'Đã thanh toán';
        
        -- Lưu lịch sử
        INSERT INTO LichSuBan (MaBan, ThoiDiemTT, NgayThanhToan)
        SELECT 
            i.MaBan,
            CONVERT(TIME, GETDATE()) AS ThoiDiemTT,
            i.NgayThanhToan
        FROM inserted i
        INNER JOIN deleted d ON i.MaBan = d.MaBan
        WHERE i.TrangThaiBan = N'Đã thanh toán'
          AND d.TrangThaiBan <> N'Đã thanh toán'
          AND i.NgayThanhToan IS NOT NULL;
    END
END;
GO

-- View để xem lịch sử hóa đơn chi tiết

CREATE OR ALTER VIEW vw_LichSuHoaDon AS
SELECT 
    ls.MaBan,
    ls.NgayThanhToan,
    ls.ThoiDiemTT,
    b.HinhThucTT,
    b.TongTien,  -- Lấy từ bảng Ban thay vì tính lại
    nv.TenNV AS TenNhanVien,
    kh.TenKH AS TenKhachHang,
    kh.SDT
FROM LichSuBan ls
INNER JOIN Ban b ON ls.MaBan = b.MaBan
LEFT JOIN NhanVien nv ON b.MaNV = nv.MaNV
LEFT JOIN DatBan db ON b.MaDatBan = db.MaDatBan
LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH;
GO


-- =============================================
--				End
--            Phạm Thành Trực
-- Chức năng: Quản lý hóa đơn 
-- =============================================



-- =============================================
--				Đặng Gia Hào
-- Chức năng: Quản lý nhập hàng 
-- =============================================

-- =============================================
-- 1. STORED PROCEDURE: Lập phiếu nhập hàng mới
-- =============================================
IF OBJECT_ID('sp_LapPhieuNhapHang', 'P') IS NOT NULL
    DROP PROCEDURE sp_LapPhieuNhapHang;
GO

CREATE PROCEDURE sp_LapPhieuNhapHang
    @MaPhieuNhap CHAR(10),
    @MaMon CHAR(10),
    @NgayNhap DATE,
    @SoLuongNhap SMALLINT,
    @TenMonNhap NVARCHAR(256),
    @DonGia NUMERIC(20,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TongTien NUMERIC(20,2);
    
    -- Kiểm tra quyền (chỉ Quản lý)
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được lập phiếu nhập!', 16, 1);
        RETURN;
    END
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra mã phiếu nhập đã tồn tại
        IF EXISTS (SELECT 1 FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
        BEGIN
            RAISERROR(N'Mã phiếu nhập %s đã tồn tại!', 16, 1, @MaPhieuNhap);
            RETURN;
        END
        
        -- Kiểm tra mã món tồn tại trong kho
        IF NOT EXISTS (SELECT 1 FROM Kho WHERE MaMon = @MaMon)
        BEGIN
            RAISERROR(N'Mã món %s không tồn tại trong kho!', 16, 1, @MaMon);
            RETURN;
        END
        
        -- Validate số lượng và đơn giá
        IF @SoLuongNhap <= 0
        BEGIN
            RAISERROR(N'Số lượng nhập phải lớn hơn 0!', 16, 1);
            RETURN;
        END
        
        IF @DonGia <= 0
        BEGIN
            RAISERROR(N'Đơn giá phải lớn hơn 0!', 16, 1);
            RETURN;
        END
        
        -- Tính tổng tiền
        SET @TongTien = @SoLuongNhap * @DonGia;
        
        -- Thêm phiếu nhập
        INSERT INTO PhieuNhap (MaPhieuNhap, MaMon, NgayNhap, TongTien)
        VALUES (@MaPhieuNhap, @MaMon, @NgayNhap, @TongTien);
        
        -- Thêm chi tiết phiếu nhập
        INSERT INTO ChiTietPN (MaPhieuNhap, SoLuongNhap, TenMonNhap, DonGia)
        VALUES (@MaPhieuNhap, @SoLuongNhap, @TenMonNhap, @DonGia);
        
        COMMIT TRANSACTION;
        
        PRINT N'═══════════════════════════════════════════';
        PRINT N'   ✓ ĐÃ TẠO PHIẾU NHẬP THÀNH CÔNG';
        PRINT N'═══════════════════════════════════════════';
        PRINT N'Mã phiếu: ' + @MaPhieuNhap;
        PRINT N'Ngày nhập: ' + CONVERT(NVARCHAR, @NgayNhap, 103);
        PRINT N'Món: ' + @TenMonNhap;
        PRINT N'Số lượng: ' + CAST(@SoLuongNhap AS NVARCHAR);
        PRINT N'Đơn giá: ' + FORMAT(@DonGia, 'N0') + N' VNĐ';
        PRINT N'Tổng tiền: ' + FORMAT(@TongTien, 'N0') + N' VNĐ';
        PRINT N'═══════════════════════════════════════════';
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

-- =============================================
-- 2. STORED PROCEDURE: Thêm chi tiết phiếu nhập (Nhiều món)
-- =============================================
IF OBJECT_ID('sp_ThemChiTietPhieuNhap', 'P') IS NOT NULL
    DROP PROCEDURE sp_ThemChiTietPhieuNhap;
GO

CREATE PROCEDURE sp_ThemChiTietPhieuNhap
    @MaPhieuNhap CHAR(10),
    @SoLuongNhap SMALLINT,
    @TenMonNhap NVARCHAR(256),
    @DonGia NUMERIC(20,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra quyền
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được thêm chi tiết phiếu nhập!', 16, 1);
        RETURN;
    END
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra phiếu nhập tồn tại
        IF NOT EXISTS (SELECT 1 FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
        BEGIN
            RAISERROR(N'Phiếu nhập %s không tồn tại!', 16, 1, @MaPhieuNhap);
            RETURN;
        END
        
        -- Kiểm tra món đã có trong phiếu nhập chưa
        IF EXISTS (SELECT 1 FROM ChiTietPN WHERE MaPhieuNhap = @MaPhieuNhap AND TenMonNhap = @TenMonNhap)
        BEGIN
            RAISERROR(N'Món "%s" đã có trong phiếu nhập này!', 16, 1, @TenMonNhap);
            RETURN;
        END
        
        -- Validate
        IF @SoLuongNhap <= 0 OR @DonGia <= 0
        BEGIN
            RAISERROR(N'Số lượng và đơn giá phải lớn hơn 0!', 16, 1);
            RETURN;
        END
        
        -- Thêm chi tiết
        INSERT INTO ChiTietPN (MaPhieuNhap, SoLuongNhap, TenMonNhap, DonGia)
        VALUES (@MaPhieuNhap, @SoLuongNhap, @TenMonNhap, @DonGia);
        
        -- Cập nhật tổng tiền phiếu nhập
        UPDATE PhieuNhap
        SET TongTien = TongTien + (@SoLuongNhap * @DonGia)
        WHERE MaPhieuNhap = @MaPhieuNhap;
        
        COMMIT TRANSACTION;
        
        PRINT N'✓ Đã thêm chi tiết: ' + @TenMonNhap + N' (SL: ' + CAST(@SoLuongNhap AS NVARCHAR) + N')';
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

-- =============================================
-- 3. TRIGGER: Tự động cập nhật kho sau khi nhập hàng
-- =============================================
IF OBJECT_ID('trg_CapNhatKhoSauKhiNhap', 'TR') IS NOT NULL
    DROP TRIGGER trg_CapNhatKhoSauKhiNhap;
GO

CREATE TRIGGER trg_CapNhatKhoSauKhiNhap
ON ChiTietPN
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaPhieuNhap CHAR(10);
    DECLARE @MaMon CHAR(10);
    DECLARE @SoLuongNhap SMALLINT;
    DECLARE @TenMonNhap NVARCHAR(256);
    
    SELECT @MaPhieuNhap = MaPhieuNhap, 
           @SoLuongNhap = SoLuongNhap,
           @TenMonNhap = TenMonNhap
    FROM inserted;
    
    -- Lấy MaMon từ PhieuNhap
    SELECT @MaMon = MaMon
    FROM PhieuNhap
    WHERE MaPhieuNhap = @MaPhieuNhap;
    
    -- Cập nhật số lượng tồn kho
    UPDATE Kho
    SET SoLuongTon = SoLuongTon + @SoLuongNhap
    WHERE MaMon = @MaMon;
    
    PRINT N'→ Đã cập nhật kho: ' + @TenMonNhap + N' (+' + CAST(@SoLuongNhap AS NVARCHAR) + N')';
END;
GO

-- =============================================
-- 4. FUNCTION: Tính tổng giá trị nhập theo tháng
-- =============================================
IF OBJECT_ID('fn_TongGiaTriNhapTheoThang', 'FN') IS NOT NULL
    DROP FUNCTION fn_TongGiaTriNhapTheoThang;
GO

CREATE FUNCTION fn_TongGiaTriNhapTheoThang
(
    @Thang INT,
    @Nam INT
)
RETURNS NUMERIC(20,2)
AS
BEGIN
    DECLARE @TongGiaTri NUMERIC(20,2);
    
    SELECT @TongGiaTri = ISNULL(SUM(TongTien), 0)
    FROM PhieuNhap
    WHERE MONTH(NgayNhap) = @Thang
      AND YEAR(NgayNhap) = @Nam;
    
    RETURN @TongGiaTri;
END;
GO

-- =============================================
-- 5. FUNCTION: Kiểm tra hàng tồn kho thấp (dưới ngưỡng)
-- =============================================
IF OBJECT_ID('fn_KiemTraHangTonThap', 'IF') IS NOT NULL
    DROP FUNCTION fn_KiemTraHangTonThap;
GO

CREATE FUNCTION fn_KiemTraHangTonThap
(
    @NguongCanhBao SMALLINT
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        MaMon,
        TenMon,
        SoLuongTon,
        CASE 
            WHEN SoLuongTon = 0 THEN N'HẾT HÀNG'
            WHEN SoLuongTon <= @NguongCanhBao / 2 THEN N'NGUY HIỂM'
            ELSE N'CẢNH BÁO'
        END AS MucDoCanBao
    FROM Kho
    WHERE SoLuongTon <= @NguongCanhBao
);
GO
-- =============================================
-- 6. STORED PROCEDURE: Xóa phiếu nhập (Hoàn trả kho)
-- =============================================
IF OBJECT_ID('sp_XoaPhieuNhap', 'P') IS NOT NULL
    DROP PROCEDURE sp_XoaPhieuNhap;
GO

CREATE PROCEDURE sp_XoaPhieuNhap
    @MaPhieuNhap CHAR(10),
    @LyDo NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra quyền
    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ Quản lý mới được xóa phiếu nhập!', 16, 1);
        RETURN;
    END
    
    DECLARE @MaMon CHAR(10);
    DECLARE @SoLuongNhap SMALLINT;
    DECLARE @SoLuongTonHienTai SMALLINT;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra phiếu nhập tồn tại
        IF NOT EXISTS (SELECT 1 FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
        BEGIN
            RAISERROR(N'Phiếu nhập %s không tồn tại!', 16, 1, @MaPhieuNhap);
            RETURN;
        END
        
        -- Lấy thông tin phiếu nhập
        SELECT @MaMon = MaMon FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap;
        
        SELECT @SoLuongNhap = SUM(SoLuongNhap) 
        FROM ChiTietPN 
        WHERE MaPhieuNhap = @MaPhieuNhap;
        
        SELECT @SoLuongTonHienTai = SoLuongTon 
        FROM Kho 
        WHERE MaMon = @MaMon;
        
        -- Kiểm tra có đủ hàng để hoàn trả không
        IF @SoLuongTonHienTai < @SoLuongNhap
        BEGIN
            RAISERROR(N'Không thể xóa! Số lượng tồn kho hiện tại (%d) nhỏ hơn số lượng đã nhập (%d)', 
                      16, 1, @SoLuongTonHienTai, @SoLuongNhap);
            RETURN;
        END
        
        -- Hoàn trả kho (trừ số lượng)
        UPDATE Kho
        SET SoLuongTon = SoLuongTon - @SoLuongNhap
        WHERE MaMon = @MaMon;
        
        -- Xóa chi tiết phiếu nhập
        DELETE FROM ChiTietPN WHERE MaPhieuNhap = @MaPhieuNhap;
        
        -- Xóa phiếu nhập
        DELETE FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap;
        
        COMMIT TRANSACTION;
        
        PRINT N'✓ Đã xóa phiếu nhập ' + @MaPhieuNhap;
        PRINT N'✓ Đã hoàn trả kho: -' + CAST(@SoLuongNhap AS NVARCHAR) + N' sản phẩm';
        PRINT N'Lý do: ' + @LyDo;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END;
GO

-- =============================================
--						END
--					Đặng Gia Hào 
-- Chức năng: Quản lý nhập hàng
-- =============================================


-- =============================================
--						
--					Thi Lý Hữu Toàn
-- Chức năng: Quản lý kho
-- =============================================
-------------------------
-- 1. LOAD DANH SÁCH KHO
IF OBJECT_ID('sp_LoadKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_LoadKho;
GO

CREATE PROCEDURE sp_LoadKho
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MaMon, TenMon, SoLuongTon
    FROM Kho
    ORDER BY MaMon;
END;
GO

-------------------------
-- 2. THÊM MÓN (Chỉ quản lý)
IF OBJECT_ID('sp_ThemMonKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_ThemMonKho;
GO

CREATE PROCEDURE sp_ThemMonKho
    @MaMon CHAR(10),
    @TenMon NVARCHAR(256),
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền thêm món!', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Kho WHERE MaMon = @MaMon)
    BEGIN
        RAISERROR(N'Mã món đã tồn tại!', 16, 1);
        RETURN;
    END

    INSERT INTO Kho (MaMon, TenMon, SoLuongTon)
    VALUES (@MaMon, @TenMon, @SoLuong);

    PRINT N'Đã thêm món ' + @TenMon + N' vào kho';
END;
GO

-------------------------
-- 3. SỬA MÓN (Chỉ quản lý)
IF OBJECT_ID('sp_SuaMonKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_SuaMonKho;
GO

CREATE PROCEDURE sp_SuaMonKho
    @MaMon CHAR(10),
    @TenMon NVARCHAR(256),
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền sửa món!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Kho WHERE MaMon = @MaMon)
    BEGIN
        RAISERROR(N'Món không tồn tại!', 16, 1);
        RETURN;
    END

    UPDATE Kho
    SET TenMon = @TenMon,
        SoLuongTon = @SoLuong
    WHERE MaMon = @MaMon;

    PRINT N'Đã sửa món ' + @MaMon;
END;
GO

-------------------------
-- 4. XÓA MÓN (Chỉ quản lý)
IF OBJECT_ID('sp_XoaMonKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_XoaMonKho;
GO

CREATE PROCEDURE sp_XoaMonKho
    @MaMon CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền xóa món!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Kho WHERE MaMon = @MaMon)
    BEGIN
        RAISERROR(N'Món không tồn tại!', 16, 1);
        RETURN;
    END

    -- Xóa dữ liệu liên quan trước nếu cần (ví dụ CapNhatGia, ChiTietHD)
    DELETE FROM CapNhatGia WHERE MaMon = @MaMon;
    DELETE FROM ChiTietHD WHERE MaMon = @MaMon;
    DELETE FROM Kho WHERE MaMon = @MaMon;

    PRINT N'Đã xóa món ' + @MaMon;
END;
GO

-------------------------
-- 5. CẬP NHẬT SỐ LƯỢNG (Chỉ quản lý)
IF OBJECT_ID('sp_CapNhatSoLuongKho', 'P') IS NOT NULL
    DROP PROCEDURE sp_CapNhatSoLuongKho;
GO

CREATE PROCEDURE sp_CapNhatSoLuongKho
    @MaMon CHAR(10),
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;

    IF IS_MEMBER('Role_QuanLy') = 0
    BEGIN
        RAISERROR(N'Chỉ quản lý mới có quyền cập nhật số lượng!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Kho WHERE MaMon = @MaMon)
    BEGIN
        RAISERROR(N'Món không tồn tại!', 16, 1);
        RETURN;
    END

    UPDATE Kho
    SET SoLuongTon = @SoLuong
    WHERE MaMon = @MaMon;

    PRINT N'Đã cập nhật số lượng món ' + @MaMon;
END;
GO



UPDATE Kho
SET Gia = (
SELECT TOP 1 GiaMoi
FROM CapNhatGia
WHERE CapNhatGia.MaMon = Kho.MaMon
ORDER BY NgayCapNhat DESC, SoLanCapNhatTrongNgay DESC
)
WHERE EXISTS (
SELECT 1
FROM CapNhatGia
WHERE CapNhatGia.MaMon = Kho.MaMon
);

PRINT N'Đã cập nhật cột [Gia] trong bảng [Kho] từ dữ liệu [CapNhatGia].';
GO
--
IF OBJECT_ID('trg_AutoUpdateKhoGiaFromLatest', 'TR') IS NOT NULL
DROP TRIGGER trg_AutoUpdateKhoGiaFromLatest;
GO

CREATE TRIGGER trg_AutoUpdateKhoGiaFromLatest
ON CapNhatGia
AFTER INSERT
AS
BEGIN
SET NOCOUNT ON;

-- Cập nhật giá trong Kho bằng giá MỚI NHẤT từ CapNhatGia
UPDATE Kho
SET Gia = cng.GiaMoi
FROM Kho k
INNER JOIN (
-- Lấy giá mới nhất cho mỗi món
SELECT
MaMon,
GiaMoi,
ROW_NUMBER() OVER (PARTITION BY MaMon ORDER BY NgayCapNhat DESC, SoLanCapNhatTrongNgay DESC) as rn
FROM CapNhatGia
) cng ON k.MaMon = cng.MaMon AND cng.rn = 1
WHERE EXISTS (
-- Chỉ cập nhật các món vừa có thay đổi trong inserted
SELECT 1 FROM inserted i WHERE i.MaMon = k.MaMon
);

-- Thông báo
DECLARE @Count INT = @@ROWCOUNT;
PRINT N'Đã cập nhật giá mới nhất cho ' + CAST(@Count AS NVARCHAR(10)) + N' món';
END;
-- =============================================
--						END
--					Thi Lý Hữu Toàn
-- Chức năng: Quản lý kho
-- =============================================

-- =============================================
-- PHÂN QUYỀN
-- Q01 - QUẢN LÝ (FULL ACCESS)
-- =============================================

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Role_QuanLy')
    CREATE ROLE Role_QuanLy;
GO

-- Cấp quyền FULL ACCESS tự động
ALTER ROLE db_owner ADD MEMBER Role_QuanLy;
-- Cấp quyền FULL ACCESS thủ công
--GRANT SELECT, INSERT, UPDATE, DELETE ON NhanVien TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON NhanVien TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON ChamCong TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON BangLuong TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON LichLamViec TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON Quyen TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON KhachHang TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON DatBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON Ban TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietHD TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON Kho TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON CapNhatGia TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON PhieuNhap TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietPN TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT ON fn_KiemTraHangTonThap TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT ON vw_ThongTinCaNhan TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT ON vw_ChamCongCaNhan TO Role_QuanLy WITH GRANT OPTION;
--GRANT SELECT ON vw_BangLuongCaNhan TO Role_QuanLy  WITH GRANT OPTION;
--GRANT SELECT ON vw_DanhSachBan TO Role_QuanLy  WITH GRANT OPTION;

--GRANT ALTER ANY USER TO Role_QuanLy WITH GRANT OPTION;
--GRANT ALTER ANY ROLE TO Role_QuanLy WITH GRANT OPTION;
--GRANT CREATE USER TO Role_QuanLy WITH GRANT OPTION;
---- Cấp quyền thực thi tất cả stored procedures
--GRANT EXECUTE ON sp_NhanVienChamCong TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_ThemNhanVienMoi TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_TinhLuongThang TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_XoaNhanVien TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_TaoTaiKhoanNhanVien TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_BaoCaoLuongThang TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_LayDanhSachBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_ThemBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_CapNhatTrangThaiBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_XoaBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_LuuKhachHang TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_DatBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_PhanCongNhanVien TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_LoadDanhSachMon TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_ThemChiTietPhieuNhap TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_LapPhieuNhapHang TO Role_QuanLy WITH GRANT OPTION;

---- Cấp quyền thực thi tất cả function
--GRANT EXECUTE ON fn_TinhTongTienBan TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON fn_TongGiaTriNhapTheoThang TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON fn_TongNgayLamMotThang TO Role_QuanLy WITH GRANT OPTION;
--GRANT EXECUTE ON sp_LapPhieuNhapHang TO Role_QuanLy WITH GRANT OPTION;
-------------@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@----------------------------------------------------------

GO

-- =============================================
-- CẤP TOÀN BỘ QUYỀN CHO ROLE_QUANLY
-- =============================================

-- CÁCH 1: Thêm vào db_owner (ĐƠN GIẢN NHẤT - QUYỀN CAO NHẤT)
ALTER ROLE db_owner ADD MEMBER Role_QuanLy;
GO

-- CÁCH 2: Cấp quyền chi tiết (NẾU MUỐN KIỂM SOÁT CỤ THỂ)
-- Bỏ comment dòng dưới nếu muốn dùng cách 2 thay vì db_owner


-- ===== QUYỀN TRÊN TẤT CẢ BẢNG =====
GRANT SELECT, INSERT, UPDATE, DELETE ON NhanVien TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON ChamCong TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON BangLuong TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON LichLamViec TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON Quyen TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON KhachHang TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON DatBan TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON Ban TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietHD TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON Kho TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON CapNhatGia TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON PhieuNhap TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietPN TO Role_QuanLy;
GRANT SELECT, INSERT, UPDATE, DELETE ON LichSuBan TO Role_QuanLy;
GO

-- ===== QUYỀN TRÊN TẤT CẢ VIEW =====
GRANT SELECT ON vw_ThongTinCaNhan TO Role_QuanLy;
GRANT SELECT ON vw_ChamCongCaNhan TO Role_QuanLy;
GRANT SELECT ON vw_BangLuongCaNhan TO Role_QuanLy;
GRANT SELECT ON vw_DanhSachBan TO Role_QuanLy;
GRANT SELECT ON vw_ThongTinLuongTheoThang TO Role_QuanLy;
GRANT SELECT ON vw_LichSuHoaDon TO Role_QuanLy;
GO

-- ===== QUYỀN THỰC THI TẤT CẢ STORED PROCEDURES =====
GRANT EXECUTE ON sp_NhanVienChamCong TO Role_QuanLy;
GRANT EXECUTE ON sp_TinhLuongThang TO Role_QuanLy;
GRANT EXECUTE ON sp_ThemNhanVienMoi TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaNhanVien TO Role_QuanLy;
GRANT EXECUTE ON sp_TaoTaiKhoanNhanVien TO Role_QuanLy;
GRANT EXECUTE ON sp_BaoCaoLuongThang TO Role_QuanLy;
GRANT EXECUTE ON sp_DoiMatKhau TO Role_QuanLy;
GRANT EXECUTE ON sp_LayDanhSachBan TO Role_QuanLy;
GRANT EXECUTE ON sp_ThemBan TO Role_QuanLy;
GRANT EXECUTE ON sp_CapNhatTrangThaiBan TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaBan TO Role_QuanLy;
GRANT EXECUTE ON sp_LuuKhachHang TO Role_QuanLy;
GRANT EXECUTE ON sp_DatBan TO Role_QuanLy;
GRANT EXECUTE ON sp_PhanCongNhanVien TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaKhachHang TO Role_QuanLy;
GRANT EXECUTE ON sp_ThemMonVaoHoaDon TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaMonKhoiHoaDon TO Role_QuanLy;
GRANT EXECUTE ON sp_ThanhToanHoaDon TO Role_QuanLy;
GRANT EXECUTE ON sp_GetChiTietHoaDon TO Role_QuanLy;
GRANT EXECUTE ON sp_ThongKeDoanhThu TO Role_QuanLy;
GRANT EXECUTE ON sp_LapPhieuNhapHang TO Role_QuanLy;
GRANT EXECUTE ON sp_ThemChiTietPhieuNhap TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaPhieuNhap TO Role_QuanLy;
GRANT EXECUTE ON sp_LoadKho TO Role_QuanLy;
GRANT EXECUTE ON sp_ThemMonKho TO Role_QuanLy;
GRANT EXECUTE ON sp_SuaMonKho TO Role_QuanLy;
GRANT EXECUTE ON sp_XoaMonKho TO Role_QuanLy;
GRANT EXECUTE ON sp_CapNhatSoLuongKho TO Role_QuanLy;
GO

-- ===== QUYỀN THỰC THI TẤT CẢ FUNCTIONS =====
GRANT EXECUTE ON fn_TongNgayLamMotThang TO Role_QuanLy;
GRANT EXECUTE ON fn_TinhTongTien TO Role_QuanLy;
GRANT EXECUTE ON fn_TongGiaTriNhapTheoThang TO Role_QuanLy;
GRANT SELECT ON fn_KiemTraHangTonThap TO Role_QuanLy;
GO

-- ===== QUYỀN QUẢN TRÒ HỆ THỐNG =====
-- Quyền tạo/xóa/sửa user
GRANT ALTER ANY USER TO Role_QuanLy;
GRANT CREATE USER TO Role_QuanLy;

-- Quyền quản lý role
GRANT ALTER ANY ROLE TO Role_QuanLy;

-- Quyền tạo/xóa login (cần chạy trên master)
USE master;
GRANT ALTER ANY LOGIN TO NV01;
GRANT CREATE LOGIN TO NV01;
GO

USE QuanLyQuanBar;
GO

-- ===== QUYỀN SCHEMA =====
GRANT CREATE TABLE TO Role_QuanLy;
GRANT CREATE VIEW TO Role_QuanLy;
GRANT CREATE PROCEDURE TO Role_QuanLy;
GRANT CREATE FUNCTION TO Role_QuanLy;
GO



--------------@@@@@@@@@@@@@@@@@@@@@@@@@@@---------------------------------------------------------------------------------
GO
-- Q02 - NHÂN VIÊN PHỤC VỤ
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Role_PhucVu')
    CREATE ROLE Role_PhucVu;
GO
GRANT SELECT ON vw_ThongTinCaNhan TO Role_PhucVu;
GRANT SELECT ON vw_ChamCongCaNhan TO Role_PhucVu;
GRANT SELECT ON vw_BangLuongCaNhan TO Role_PhucVu;
GRANT SELECT ON vw_DanhSachBan TO Role_PhucVu;
Grant select,insert on ChamCong to Role_PhucVu;
GRANT SELECT ON LichLamViec TO Role_PhucVu;
GRANT SELECT ON Quyen TO Role_PhucVu;
GRANT UPDATE ON Kho TO Role_PhucVu;
GRANT SELECT ON Kho TO Role_PhucVu;
GRANT EXECUTE ON sp_NhanVienChamCong TO Role_PhucVu;
GRANT SELECT, insert, update ON KhachHang TO Role_PhucVu;
GRANT SELECT, UPDATE, INSERT, DELETE ON DatBan TO Role_PhucVu;
GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietHD TO Role_PhucVu;
GRANT SELECT, UPDATE ON Ban TO Role_PhucVu;
GRANT SELECT, INSERT, UPDATE, DELETE ON ChiTietHD TO Role_PhucVu;
GRANT EXECUTE ON sp_ThemMonVaoHoaDon TO Role_PhucVu;
GRANT EXECUTE ON sp_XoaMonKhoiHoaDon TO Role_PhucVu;
GRANT EXECUTE ON sp_CapNhatTrangThaiBan TO Role_PhucVu;
GRANT EXECUTE ON fn_TinhTongTien TO Role_PhucVu;
GO
select*from NhanVien

-- Q03 - THU NGÂN
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Role_ThuNgan')
    CREATE ROLE Role_ThuNgan;
GO
-- Quyền xem thông tin cá nhân (qua VIEW)
GRANT SELECT ON vw_ThongTinCaNhan TO Role_ThuNgan;
GRANT SELECT ON vw_ChamCongCaNhan TO Role_ThuNgan;
GRANT SELECT ON vw_BangLuongCaNhan TO Role_ThuNgan;
Grant select ON vw_LichSuHoaDon to Role_ThuNgan;
Grant select,insert on ChamCong to Role_ThuNgan;
-- Quyền xem danh mục chung
GRANT SELECT ON LichLamViec TO Role_ThuNgan;
GRANT SELECT ON Quyen TO Role_ThuNgan;

--GRANT SELECT ON NhanVien TO Role_ThuNgan;
GRANT EXECUTE ON sp_NhanVienChamCong TO Role_ThuNgan;
Grant select,insert,Update on KhachHang to Role_ThuNgan;
GRANT SELECT, UPDATE, INSERT, DELETE ON DatBan TO Role_ThuNgan;
GRANT SELECT, UPDATE ON Ban TO Role_ThuNgan;
GRANT SELECT ON ChiTietHD TO Role_ThuNgan;
GRANT SELECT ON Kho TO Role_ThuNgan;
GRANT EXECUTE ON fn_TinhTongTien TO Role_ThuNgan;
GRANT EXECUTE ON sp_ThanhToanHoaDon TO Role_ThuNgan;
GRANT EXECUTE ON sp_DatBan TO Role_ThuNgan;
GRANT EXECUTE ON sp_GetChiTietHoaDon TO Role_ThuNgan;
GRANT EXECUTE ON sp_LayDanhSachBan TO Role_ThuNgan;
GRANT EXECUTE ON sp_LuuKhachHang TO Role_ThuNgan;


--GRANT SELECT (MaNV, TenNV) ON dbo.NhanVien TO Role_ThuNgan;
-- Quyền tự chấm công
-- Quyền xem và cập nhật thanh toán bàn
-- Quyền xem chi tiết hóa đơn để tính tiền
-- Quyền xem menu và giá
select * from KhachHang

GO

-- Q04 - BẾP
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Role_Bep')
    CREATE ROLE Role_Bep;
GO
-- Quyền xem thông tin cá nhân (qua VIEW)
GRANT SELECT ON vw_ThongTinCaNhan TO Role_Bep;
GRANT SELECT ON vw_ChamCongCaNhan TO Role_Bep;
GRANT SELECT ON vw_BangLuongCaNhan TO Role_Bep;
Grant select,insert on ChamCong to Role_Bep;
-- Quyền xem danh mục chung
GRANT SELECT ON LichLamViec TO Role_Bep;
GRANT SELECT ON Quyen TO Role_Bep;
-- Quyền tự chấm công
GRANT EXECUTE ON sp_NhanVienChamCong TO Role_Bep;
-- Quyền xem món khách gọi
GRANT SELECT ON ChiTietHD TO Role_Bep;
-- Quyền xem và cập nhật kho (trừ nguyên liệu khi chế biến)
GRANT SELECT ON Kho TO Role_Bep;
GO
select *from KhachHang

-- Q05 - BẢO VỆ
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Role_BaoVe')
    CREATE ROLE Role_BaoVe;
GO
-- Quyền xem thông tin cá nhân (qua VIEW)
GRANT SELECT ON vw_ThongTinCaNhan TO Role_BaoVe;
GRANT SELECT ON vw_ChamCongCaNhan TO Role_BaoVe;
GRANT SELECT ON vw_BangLuongCaNhan TO Role_BaoVe;
Grant select,insert on ChamCong to Role_BaoVe;
-- Quyền xem danh mục chung
GRANT SELECT ON LichLamViec TO Role_BaoVe;
GRANT SELECT ON Quyen TO Role_BaoVe;
-- Quyền tự chấm công
GRANT EXECUTE ON sp_NhanVienChamCong TO Role_BaoVe;
-- Quyền xem thông tin khách đặt bàn
GO


-- Xem quyền của từng role
SELECT 
    dp.name AS RoleName,
    o.name AS ObjectName,
    p.permission_name,
    p.state_desc
FROM sys.database_permissions p
INNER JOIN sys.database_principals dp ON p.grantee_principal_id = dp.principal_id
INNER JOIN sys.objects o ON p.major_id = o.object_id
WHERE dp.name LIKE 'Role_%'
ORDER BY dp.name, o.name, p.permission_name;
GO

--Tạo login user cho NV01
USE master;
GO
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'NV01')
    DROP LOGIN NV01;
GO
CREATE LOGIN NV01 WITH PASSWORD = 'nva123';

GO

USE QuanLyQuanBar;
GO
--ALTER USER NV01 WITH LOGIN = NV01;
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'NV01')
    DROP USER NV01;
GO
CREATE USER NV01 FOR LOGIN NV01;
GO
--Gán nhóm quyền Role_QuanLy cho NV01
ALTER ROLE Role_QuanLy ADD MEMBER NV01;
GO
USE master;
GRANT ALTER ANY LOGIN TO NV01;
GRANT CREATE LOGIN TO NV01;


GO
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'NV02')
    DROP LOGIN NV02;
GO
CREATE LOGIN NV02 WITH PASSWORD = 'ttb123';
GO

USE QuanLyQuanBar;
GO
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'NV02')
    DROP USER NV02;
GO
CREATE USER NV02 FOR LOGIN NV02;
GO
--Gán nhóm quyền Role_PhucVu cho NV02
ALTER ROLE Role_PhucVu ADD MEMBER NV02;
GO


USE master;
GO
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'NV04')
    DROP LOGIN NV04;
GO
CREATE LOGIN NV04 WITH PASSWORD = 'ptd123';
GO

USE QuanLyQuanBar;
GO
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'NV04')
    DROP USER NV04;
GO
CREATE USER NV04 FOR LOGIN NV04;
GO
ALTER ROLE Role_ThuNgan ADD MEMBER NV04;
GO
------------------------
USE master;
GO
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'NV07')
    DROP LOGIN NV07;
GO
CREATE LOGIN NV07 WITH PASSWORD = '123';
GO

USE QuanLyQuanBar;
GO
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'NV07')
    DROP USER NV07;
GO
CREATE USER NV07 FOR LOGIN NV07;
GO
ALTER ROLE Role_Bep ADD MEMBER NV07;
GO
---------------------------
USE master;
GO
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'NV09')
    DROP LOGIN NV09;
GO
CREATE LOGIN NV09 WITH PASSWORD = '123';
GO

USE QuanLyQuanBar;
GO
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'NV09')
    DROP USER NV09;
GO
CREATE USER NV09 FOR LOGIN NV09;
GO
ALTER ROLE Role_BaoVe ADD MEMBER NV09;
GO

select* from vw_ThongTinCaNhan v 
join Quyen q on v.MaQuyen = q.MaQuyen

-- Kiểm tra dữ liệu bàn
SELECT * FROM Ban

-- Kiểm tra dữ liệu món
SELECT k.MaMon, k.TenMon, k.SoLuongTon,
       (SELECT TOP 1 GiaMoi FROM CapNhatGia 
        WHERE MaMon = k.MaMon 
        ORDER BY NgayCapNhat DESC, SoLanCapNhatTrongNgay DESC) AS Gia
FROM Kho k
WHERE k.SoLuongTon > 0

-- Kiểm tra function tính tổng tiền
SELECT dbo.fn_TinhTongTien('B01')
select * from LichLamViec
select * from NhanVien
select * from ChamCong
select * from BangLuong
select * from KhachHang
select * from LichSuBan
select * from Kho
select * from Ban
USE QuanLyQuanBar;
GO

USE QuanLyQuanBar;
GO

select * from NhanVien

