USE QLThietBiPhongMay;
GO
UPDATE NguoiDung
SET MatKhau = CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'Reset@2026'), 2),
    PhaiDoiMatKhau = 1
WHERE VaiTro = 'QTV';
GO
