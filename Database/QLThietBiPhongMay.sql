USE master;
GO
IF DB_ID(N'QLThietBiPhongMay') IS NOT NULL
BEGIN
    ALTER DATABASE QLThietBiPhongMay SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLThietBiPhongMay;
END
GO
CREATE DATABASE QLThietBiPhongMay;
GO
USE QLThietBiPhongMay;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;
GO

CREATE TABLE NguoiDung (
    MaND            INT IDENTITY(1,1) NOT NULL,
    TenDangNhap     VARCHAR(30)   NOT NULL,
    MatKhau         CHAR(64)      NOT NULL,
    HoTen           NVARCHAR(50)  NOT NULL,
    VaiTro          VARCHAR(3)    NOT NULL,
    TrangThai       NVARCHAR(20)  NOT NULL CONSTRAINT DF_NguoiDung_TrangThai DEFAULT N'Hoạt động',
    PhaiDoiMatKhau  BIT           NOT NULL CONSTRAINT DF_NguoiDung_PhaiDoiMatKhau DEFAULT 1,
    CONSTRAINT PK_NguoiDung PRIMARY KEY (MaND),
    CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN ('QTV', 'KTV')),
    CONSTRAINT CK_NguoiDung_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Khóa'))
);
GO

CREATE TABLE PhongMay (
    MaPhong     VARCHAR(5)    NOT NULL,
    TenPhong    NVARCHAR(50)  NOT NULL,
    SoMayToiDa  INT           NOT NULL,
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhongMay_TrangThai DEFAULT N'Đang sử dụng',
    CONSTRAINT PK_PhongMay PRIMARY KEY (MaPhong),
    CONSTRAINT CK_PhongMay_SoMayToiDa CHECK (SoMayToiDa > 0),
    CONSTRAINT CK_PhongMay_TrangThai CHECK (TrangThai IN (N'Đang sử dụng', N'Tạm ngưng', N'Ngừng sử dụng'))
);
GO

CREATE TABLE LoaiThietBi (
    MaLoai   INT IDENTITY(1,1) NOT NULL,
    TenLoai  NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_LoaiThietBi PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiThietBi_TenLoai UNIQUE (TenLoai)
);
GO

CREATE TABLE MayTinh (
    MaMay       INT IDENTITY(1,1) NOT NULL,
    MaPhong     VARCHAR(5)    NOT NULL,
    SoMay       INT           NOT NULL,
    CPU         NVARCHAR(50)  NULL,
    RAM         NVARCHAR(20)  NULL,
    OCung       NVARCHAR(50)  NULL,
    HeDieuHanh  NVARCHAR(50)  NULL,
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_MayTinh_TrangThai DEFAULT N'Đang sử dụng',
    CONSTRAINT PK_MayTinh PRIMARY KEY (MaMay),
    CONSTRAINT FK_MayTinh_PhongMay FOREIGN KEY (MaPhong) REFERENCES PhongMay(MaPhong),
    CONSTRAINT UQ_MayTinh_MaPhong_SoMay UNIQUE (MaPhong, SoMay),
    CONSTRAINT UQ_MayTinh_MaMay_MaPhong UNIQUE (MaMay, MaPhong),
    CONSTRAINT CK_MayTinh_SoMay CHECK (SoMay > 0),
    CONSTRAINT CK_MayTinh_TrangThai CHECK (TrangThai IN (N'Đang sử dụng', N'Ngừng sử dụng'))
);
GO

CREATE TABLE ThietBi (
    MaTB       INT IDENTITY(1,1) NOT NULL,
    TenTB      NVARCHAR(100) NOT NULL,
    MaLoai     INT           NOT NULL,
    MaPhong    VARCHAR(5)    NOT NULL,
    MaMay      INT           NULL,
    NgayNhap   DATE          NOT NULL CONSTRAINT DF_ThietBi_NgayNhap DEFAULT GETDATE(),
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT DF_ThietBi_TrangThai DEFAULT N'Tốt',
    NgayXoa    DATETIME      NULL,
    MaND_Xoa   INT           NULL,
    CONSTRAINT PK_ThietBi PRIMARY KEY (MaTB),
    CONSTRAINT FK_ThietBi_LoaiThietBi FOREIGN KEY (MaLoai) REFERENCES LoaiThietBi(MaLoai),
    CONSTRAINT FK_ThietBi_PhongMay FOREIGN KEY (MaPhong) REFERENCES PhongMay(MaPhong),
    CONSTRAINT FK_ThietBi_MayTinh FOREIGN KEY (MaMay, MaPhong) REFERENCES MayTinh(MaMay, MaPhong),
    CONSTRAINT FK_ThietBi_NguoiXoa FOREIGN KEY (MaND_Xoa) REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_ThietBi_TrangThai CHECK (TrangThai IN (N'Tốt', N'Hỏng', N'Đang sửa')),
    CONSTRAINT CK_ThietBi_XoaMem CHECK ((NgayXoa IS NULL AND MaND_Xoa IS NULL)
                                     OR (NgayXoa IS NOT NULL AND MaND_Xoa IS NOT NULL))
);
GO

CREATE TABLE PhieuBaoHong (
    MaPhieu        INT IDENTITY(1,1) NOT NULL,
    MaTB           INT            NOT NULL,
    NgayBao        DATETIME       NOT NULL CONSTRAINT DF_PhieuBaoHong_NgayBao DEFAULT GETDATE(),
    NguoiBao       NVARCHAR(50)   NULL,
    MoTa           NVARCHAR(500)  NOT NULL,
    MaND_GhiNhan   INT            NOT NULL,
    TrangThaiXuLy  NVARCHAR(20)   NOT NULL CONSTRAINT DF_PhieuBaoHong_TrangThaiXuLy DEFAULT N'Chờ xử lý',
    CONSTRAINT PK_PhieuBaoHong PRIMARY KEY (MaPhieu),
    CONSTRAINT FK_PhieuBaoHong_ThietBi FOREIGN KEY (MaTB) REFERENCES ThietBi(MaTB),
    CONSTRAINT FK_PhieuBaoHong_NguoiGhiNhan FOREIGN KEY (MaND_GhiNhan) REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_PhieuBaoHong_TrangThaiXuLy CHECK (TrangThaiXuLy IN (N'Chờ xử lý', N'Đang xử lý', N'Hoàn thành', N'Không sửa được'))
);
GO

CREATE TABLE SuaChua (
    MaSC           INT IDENTITY(1,1) NOT NULL,
    MaPhieu        INT            NOT NULL,
    MaKTV          INT            NOT NULL,
    NgayBatDau     DATETIME       NOT NULL CONSTRAINT DF_SuaChua_NgayBatDau DEFAULT GETDATE(),
    NgayHoanThanh  DATETIME       NULL,
    NoiDung        NVARCHAR(500)  NULL,
    KetQua         NVARCHAR(500)  NULL,
    CONSTRAINT PK_SuaChua PRIMARY KEY (MaSC),
    CONSTRAINT FK_SuaChua_PhieuBaoHong FOREIGN KEY (MaPhieu) REFERENCES PhieuBaoHong(MaPhieu),
    CONSTRAINT FK_SuaChua_KTV FOREIGN KEY (MaKTV) REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_SuaChua_ThoiGian CHECK (NgayHoanThanh IS NULL OR NgayHoanThanh >= NgayBatDau)
);
GO

CREATE TABLE LichSuTrangThai (
    MaLS          INT IDENTITY(1,1) NOT NULL,
    MaTB          INT           NOT NULL,
    TrangThaiCu   NVARCHAR(20)  NULL,
    TrangThaiMoi  NVARCHAR(20)  NOT NULL,
    ThoiGian      DATETIME      NOT NULL CONSTRAINT DF_LichSuTrangThai_ThoiGian DEFAULT GETDATE(),
    MaND          INT           NOT NULL,
    CONSTRAINT PK_LichSuTrangThai PRIMARY KEY (MaLS),
    CONSTRAINT FK_LichSuTrangThai_ThietBi FOREIGN KEY (MaTB) REFERENCES ThietBi(MaTB),
    CONSTRAINT FK_LichSuTrangThai_NguoiDung FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_LichSuTrangThai_TrangThaiCu CHECK (TrangThaiCu IN (N'Tốt', N'Hỏng', N'Đang sửa')),
    CONSTRAINT CK_LichSuTrangThai_TrangThaiMoi CHECK (TrangThaiMoi IN (N'Tốt', N'Hỏng', N'Đang sửa'))
);
GO

CREATE TABLE LichSuDieuChuyen (
    MaLSDC    INT IDENTITY(1,1) NOT NULL,
    MaTB      INT       NOT NULL,
    MaMayCu   INT       NULL,
    MaMayMoi  INT       NULL,
    ThoiGian  DATETIME  NOT NULL CONSTRAINT DF_LichSuDieuChuyen_ThoiGian DEFAULT GETDATE(),
    MaND      INT       NOT NULL,
    CONSTRAINT PK_LichSuDieuChuyen PRIMARY KEY (MaLSDC),
    CONSTRAINT FK_LichSuDieuChuyen_ThietBi FOREIGN KEY (MaTB) REFERENCES ThietBi(MaTB),
    CONSTRAINT FK_LichSuDieuChuyen_MayCu FOREIGN KEY (MaMayCu) REFERENCES MayTinh(MaMay),
    CONSTRAINT FK_LichSuDieuChuyen_MayMoi FOREIGN KEY (MaMayMoi) REFERENCES MayTinh(MaMay),
    CONSTRAINT FK_LichSuDieuChuyen_NguoiDung FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_LichSuDieuChuyen_KhacMay CHECK (ISNULL(MaMayCu, 0) <> ISNULL(MaMayMoi, 0))
);
GO

CREATE UNIQUE INDEX UX_NguoiDung_MotQTV ON NguoiDung(VaiTro) WHERE VaiTro = 'QTV';
CREATE UNIQUE INDEX UX_Phieu_DangMo ON PhieuBaoHong(MaTB) WHERE TrangThaiXuLy IN (N'Chờ xử lý', N'Đang xử lý');
CREATE UNIQUE INDEX UX_SuaChua_DangMo ON SuaChua(MaPhieu) WHERE NgayHoanThanh IS NULL;
CREATE UNIQUE INDEX UX_ThietBi_MotLoaiMoiMay ON ThietBi(MaMay, MaLoai) WHERE MaMay IS NOT NULL AND NgayXoa IS NULL;
GO

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai, PhaiDoiMatKhau) VALUES
('admin',     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'Admin@123'), 2), N'Nguyễn Văn An',  'QTV', N'Hoạt động', 0),
('ktv.binh',  CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'Ktv@12345'), 2), N'Trần Thị Bình',  'KTV', N'Hoạt động', 0),
('ktv.cuong', CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'Ktv@12345'), 2), N'Lê Văn Cường',   'KTV', N'Hoạt động', 1),
('ktv.dung',  CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'Ktv@12345'), 2), N'Phạm Minh Dũng', 'KTV', N'Khóa',      0);

INSERT INTO LoaiThietBi (TenLoai) VALUES
(N'Thùng máy'), (N'Màn hình'), (N'Bàn phím'), (N'Chuột'), (N'Máy chiếu'), (N'Điều hòa');

INSERT INTO PhongMay (MaPhong, TenPhong, SoMayToiDa, TrangThai) VALUES
('A101', N'Phòng máy A101', 40, N'Đang sử dụng'),
('A102', N'Phòng máy A102', 30, N'Đang sử dụng'),
('B201', N'Phòng máy B201', 35, N'Đang sử dụng'),
('B202', N'Phòng máy B202', 25, N'Đang sử dụng'),
('C301', N'Phòng máy C301', 20, N'Tạm ngưng'),
('C302', N'Phòng máy C302', 20, N'Ngừng sử dụng');

INSERT INTO MayTinh (MaPhong, SoMay, CPU, RAM, OCung, HeDieuHanh, TrangThai) VALUES
('A101', 1, N'Intel Core i5-10400', N'8 GB',  N'SSD 256 GB', N'Windows 10', N'Đang sử dụng'),
('A101', 2, N'Intel Core i5-10400', N'8 GB',  N'SSD 256 GB', N'Windows 10', N'Đang sử dụng'),
('A101', 3, N'Intel Core i5-10400', N'8 GB',  N'SSD 256 GB', N'Windows 10', N'Đang sử dụng'),
('A102', 1, N'Intel Core i5-10400', N'8 GB',  N'SSD 256 GB', N'Windows 10', N'Đang sử dụng'),
('A102', 2, N'Intel Core i5-10400', N'8 GB',  N'SSD 256 GB', N'Windows 10', N'Đang sử dụng'),
('B201', 1, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Đang sử dụng'),
('B201', 2, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Đang sử dụng'),
('B201', 3, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Đang sử dụng'),
('B202', 1, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Đang sử dụng'),
('B202', 2, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Đang sử dụng'),
('B202', 3, N'Intel Core i5-12400', N'16 GB', N'SSD 512 GB', N'Windows 11', N'Ngừng sử dụng'),
('C301', 1, N'Intel Core i3-10100', N'8 GB',  N'HDD 500 GB', N'Windows 10', N'Đang sử dụng'),
('C301', 2, N'Intel Core i3-10100', N'8 GB',  N'HDD 500 GB', N'Windows 10', N'Đang sử dụng'),
('C302', 1, N'Intel Core i3-10100', N'8 GB',  N'HDD 500 GB', N'Windows 10', N'Ngừng sử dụng');

INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay, NgayNhap)
SELECT CASE l.TenLoai
           WHEN N'Thùng máy' THEN N'Thùng máy Dell OptiPlex 3080'
           WHEN N'Màn hình'  THEN N'Màn hình Dell P2219H'
           WHEN N'Bàn phím'  THEN N'Bàn phím Logitech K120'
           ELSE N'Chuột Logitech B100'
       END,
       l.MaLoai, m.MaPhong, m.MaMay, '2025-08-15'
FROM MayTinh m
CROSS JOIN LoaiThietBi l
WHERE m.TrangThai = N'Đang sử dụng'
  AND l.TenLoai IN (N'Thùng máy', N'Màn hình', N'Bàn phím', N'Chuột')
ORDER BY m.MaMay, l.MaLoai;

INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay, NgayNhap)
SELECT v.TenTB, l.MaLoai, v.MaPhong, NULL, '2025-08-15'
FROM (VALUES
    (1,  N'Máy chiếu Epson EB-X51', N'Máy chiếu', 'A101'),
    (2,  N'Điều hòa Daikin 2 HP',   N'Điều hòa',  'A101'),
    (3,  N'Màn hình Dell P2219H',   N'Màn hình',  'A101'),
    (4,  N'Chuột Logitech B100',    N'Chuột',     'A101'),
    (5,  N'Máy chiếu Epson EB-X51', N'Máy chiếu', 'A102'),
    (6,  N'Bàn phím Logitech K120', N'Bàn phím',  'A102'),
    (7,  N'Máy chiếu Epson EB-X51', N'Máy chiếu', 'B201'),
    (8,  N'Điều hòa Daikin 2 HP',   N'Điều hòa',  'B201'),
    (9,  N'Chuột Logitech B100',    N'Chuột',     'B201'),
    (10, N'Máy chiếu Epson EB-X51', N'Máy chiếu', 'B202'),
    (11, N'Màn hình Dell P2219H',   N'Màn hình',  'B202'),
    (12, N'Bàn phím Logitech K120', N'Bàn phím',  'B202'),
    (13, N'Chuột Logitech B100',    N'Chuột',     'B202'),
    (14, N'Điều hòa Daikin 2 HP',   N'Điều hòa',  'C301'),
    (15, N'Màn hình Dell P2219H',   N'Màn hình',  'C301')
) AS v(STT, TenTB, TenLoai, MaPhong)
JOIN LoaiThietBi l ON l.TenLoai = v.TenLoai
ORDER BY v.STT;

INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND)
SELECT MaTB, NULL, N'Tốt', CAST(NgayNhap AS DATETIME),
       (SELECT MaND FROM NguoiDung WHERE VaiTro = 'QTV')
FROM ThietBi
ORDER BY MaTB;
GO

DECLARE @admin INT = (SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'admin');
DECLARE @binh  INT = (SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ktv.binh');
DECLARE @dung  INT = (SELECT MaND FROM NguoiDung WHERE TenDangNhap = 'ktv.dung');
DECLARE @tb INT, @tb2 INT, @may1 INT, @may3 INT, @phieu INT;

SET @may1 = (SELECT MaMay FROM MayTinh WHERE MaPhong = 'A101' AND SoMay = 1);
SET @may3 = (SELECT MaMay FROM MayTinh WHERE MaPhong = 'A101' AND SoMay = 3);
SET @tb  = (SELECT t.MaTB FROM ThietBi t JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
            WHERE t.MaMay = @may1 AND l.TenLoai = N'Màn hình');
SET @tb2 = (SELECT t.MaTB FROM ThietBi t JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
            WHERE t.MaMay = @may3 AND l.TenLoai = N'Màn hình');
UPDATE ThietBi SET MaMay = CASE MaTB WHEN @tb THEN @may3 ELSE @may1 END WHERE MaTB IN (@tb, @tb2);
INSERT INTO LichSuDieuChuyen (MaTB, MaMayCu, MaMayMoi, ThoiGian, MaND) VALUES
(@tb,  @may1, @may3, '2026-10-05T09:00:00', @binh),
(@tb2, @may3, @may1, '2026-10-05T09:00:00', @binh);

SET @may3 = (SELECT MaMay FROM MayTinh WHERE MaPhong = 'B202' AND SoMay = 3);
INSERT INTO LichSuDieuChuyen (MaTB, MaMayCu, MaMayMoi, ThoiGian, MaND)
SELECT t.MaTB, @may3, NULL, '2026-10-08T14:00:00', @binh
FROM ThietBi t JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
WHERE t.MaPhong = 'B202' AND t.MaMay IS NULL
  AND l.TenLoai IN (N'Màn hình', N'Bàn phím', N'Chuột');

SET @tb = (SELECT t.MaTB FROM ThietBi t
           JOIN MayTinh m ON m.MaMay = t.MaMay
           JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
           WHERE m.MaPhong = 'A101' AND m.SoMay = 2 AND l.TenLoai = N'Màn hình');
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-10-20T08:30:00', N'Giảng viên Hoàng Thị Lan', N'Màn hình không lên hình', @binh, N'Chờ xử lý');
UPDATE ThietBi SET TrangThai = N'Hỏng' WHERE MaTB = @tb;
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND)
VALUES (@tb, N'Tốt', N'Hỏng', '2026-10-20T08:30:00', @binh);

SET @tb = (SELECT t.MaTB FROM ThietBi t
           JOIN MayTinh m ON m.MaMay = t.MaMay
           JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
           WHERE m.MaPhong = 'B201' AND m.SoMay = 1 AND l.TenLoai = N'Chuột');
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-10-22T09:00:00', NULL, N'Chuột bị liệt nút trái', @admin, N'Chờ xử lý');
UPDATE ThietBi SET TrangThai = N'Hỏng' WHERE MaTB = @tb;
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND)
VALUES (@tb, N'Tốt', N'Hỏng', '2026-10-22T09:00:00', @admin);

SET @tb = (SELECT t.MaTB FROM ThietBi t
           JOIN MayTinh m ON m.MaMay = t.MaMay
           JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
           WHERE m.MaPhong = 'A102' AND m.SoMay = 1 AND l.TenLoai = N'Bàn phím');
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-10-15T10:00:00', N'Sinh viên trực phòng', N'Bàn phím bị kẹt nhiều phím', @binh, N'Đang xử lý');
SET @phieu = SCOPE_IDENTITY();
INSERT INTO SuaChua (MaPhieu, MaKTV, NgayBatDau) VALUES (@phieu, @binh, '2026-10-16T08:00:00');
UPDATE ThietBi SET TrangThai = N'Đang sửa' WHERE MaTB = @tb;
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND) VALUES
(@tb, N'Tốt',  N'Hỏng',     '2026-10-15T10:00:00', @binh),
(@tb, N'Hỏng', N'Đang sửa', '2026-10-16T08:00:00', @binh);

SET @tb = (SELECT t.MaTB FROM ThietBi t
           JOIN MayTinh m ON m.MaMay = t.MaMay
           JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
           WHERE m.MaPhong = 'B201' AND m.SoMay = 2 AND l.TenLoai = N'Thùng máy');
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-10-10T14:00:00', N'Giảng viên Đỗ Văn Hùng', N'Máy tự khởi động lại liên tục', @binh, N'Đang xử lý');
SET @phieu = SCOPE_IDENTITY();
INSERT INTO SuaChua (MaPhieu, MaKTV, NgayBatDau) VALUES (@phieu, @dung, '2026-10-11T09:00:00');
UPDATE ThietBi SET TrangThai = N'Đang sửa' WHERE MaTB = @tb;
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND) VALUES
(@tb, N'Tốt',  N'Hỏng',     '2026-10-10T14:00:00', @binh),
(@tb, N'Hỏng', N'Đang sửa', '2026-10-11T09:00:00', @dung);

SET @tb = (SELECT t.MaTB FROM ThietBi t JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
           WHERE t.MaPhong = 'A101' AND t.MaMay IS NULL AND l.TenLoai = N'Máy chiếu');
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-09-05T13:00:00', N'Giảng viên Đỗ Văn Hùng', N'Máy chiếu không lên đèn', @binh, N'Hoàn thành');
SET @phieu = SCOPE_IDENTITY();
INSERT INTO SuaChua (MaPhieu, MaKTV, NgayBatDau, NgayHoanThanh, NoiDung, KetQua) VALUES
(@phieu, @binh, '2026-09-06T08:00:00', '2026-09-06T16:00:00', N'Kiểm tra, xác định hỏng bóng đèn', N'Chưa xong, chờ linh kiện thay thế'),
(@phieu, @binh, '2026-09-06T16:00:00', '2026-09-12T10:00:00', N'Thay bóng đèn mới', N'Máy chiếu hoạt động bình thường');
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND) VALUES
(@tb, N'Tốt',      N'Hỏng',     '2026-09-05T13:00:00', @binh),
(@tb, N'Hỏng',     N'Đang sửa', '2026-09-06T08:00:00', @binh),
(@tb, N'Đang sửa', N'Tốt',      '2026-09-12T10:00:00', @binh);

INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay, NgayNhap, TrangThai, NgayXoa, MaND_Xoa)
VALUES (N'Thùng máy Dell OptiPlex 3080',
        (SELECT MaLoai FROM LoaiThietBi WHERE TenLoai = N'Thùng máy'),
        'C302',
        (SELECT MaMay FROM MayTinh WHERE MaPhong = 'C302' AND SoMay = 1),
        '2025-08-15', N'Hỏng', '2026-08-25T10:00:00', @admin);
SET @tb = SCOPE_IDENTITY();
INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
VALUES (@tb, '2026-08-20T08:00:00', NULL, N'Máy không khởi động được', @binh, N'Không sửa được');
SET @phieu = SCOPE_IDENTITY();
INSERT INTO SuaChua (MaPhieu, MaKTV, NgayBatDau, NgayHoanThanh, NoiDung, KetQua) VALUES
(@phieu, @binh, '2026-08-21T08:00:00', '2026-08-23T15:00:00', N'Kiểm tra nguồn và mainboard', N'Hỏng mainboard, không sửa được');
INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND) VALUES
(@tb, NULL,        N'Tốt',      '2025-08-15T00:00:00', @admin),
(@tb, N'Tốt',      N'Hỏng',     '2026-08-20T08:00:00', @binh),
(@tb, N'Hỏng',     N'Đang sửa', '2026-08-21T08:00:00', @binh),
(@tb, N'Đang sửa', N'Hỏng',     '2026-08-23T15:00:00', @binh);
GO

SELECT N'NguoiDung' AS Bang, COUNT(*) AS SoDong FROM NguoiDung
UNION ALL SELECT N'PhongMay', COUNT(*) FROM PhongMay
UNION ALL SELECT N'LoaiThietBi', COUNT(*) FROM LoaiThietBi
UNION ALL SELECT N'MayTinh', COUNT(*) FROM MayTinh
UNION ALL SELECT N'ThietBi', COUNT(*) FROM ThietBi
UNION ALL SELECT N'PhieuBaoHong', COUNT(*) FROM PhieuBaoHong
UNION ALL SELECT N'SuaChua', COUNT(*) FROM SuaChua
UNION ALL SELECT N'LichSuTrangThai', COUNT(*) FROM LichSuTrangThai
UNION ALL SELECT N'LichSuDieuChuyen', COUNT(*) FROM LichSuDieuChuyen;

SELECT p.MaPhong, t.TrangThai, COUNT(*) AS SoLuong
FROM ThietBi t
JOIN PhongMay p ON p.MaPhong = t.MaPhong
WHERE t.NgayXoa IS NULL AND p.TrangThai <> N'Ngừng sử dụng'
GROUP BY p.MaPhong, t.TrangThai
ORDER BY p.MaPhong, t.TrangThai;

SELECT t.MaTB, t.TrangThai
FROM ThietBi t
WHERE t.NgayXoa IS NULL AND t.TrangThai IN (N'Hỏng', N'Đang sửa')
  AND NOT EXISTS (SELECT 1 FROM PhieuBaoHong p
                  WHERE p.MaTB = t.MaTB AND p.TrangThaiXuLy IN (N'Chờ xử lý', N'Đang xử lý'));
SELECT p.MaPhong
FROM PhongMay p
WHERE p.SoMayToiDa < (SELECT COUNT(*) FROM MayTinh m
                      WHERE m.MaPhong = p.MaPhong AND m.TrangThai = N'Đang sử dụng');
SELECT t.MaMay, COUNT(*) AS SoThungMay
FROM ThietBi t
JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
WHERE l.TenLoai = N'Thùng máy' AND t.NgayXoa IS NULL AND t.MaMay IS NOT NULL
GROUP BY t.MaMay
HAVING COUNT(*) > 1;
GO
