USE QLThietBiPhongMay;
GO
SET NOCOUNT ON;
BEGIN TRAN;

PRINT N'1. Thêm QTV thứ hai (UX_NguoiDung_MotQTV)';
INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro)
VALUES ('qtv2', REPLICATE('A', 64), N'Thử', 'QTV');

PRINT N'2. Trùng tên đăng nhập (UQ_NguoiDung_TenDangNhap)';
INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro)
VALUES ('ktv.binh', REPLICATE('A', 64), N'Thử', 'KTV');

PRINT N'3. Gắn thiết bị vào máy của phòng khác (FK_ThietBi_MayTinh)';
INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay)
VALUES (N'Thử',
        (SELECT MaLoai FROM LoaiThietBi WHERE TenLoai = N'Chuột'),
        'A102',
        (SELECT MaMay FROM MayTinh WHERE MaPhong = 'A101' AND SoMay = 1));

PRINT N'4. Trạng thái thiết bị sai chính tả (CK_ThietBi_TrangThai)';
UPDATE ThietBi SET TrangThai = N'Tot' WHERE MaTB = 1;

PRINT N'5. Xóa mềm thiếu người xóa (CK_ThietBi_XoaMem)';
UPDATE ThietBi SET NgayXoa = GETDATE() WHERE MaTB = 1;

PRINT N'6. Trùng số máy trong cùng phòng (UQ_MayTinh_MaPhong_SoMay)';
INSERT INTO MayTinh (MaPhong, SoMay) VALUES ('A101', 1);

PRINT N'7. Số máy tối đa bằng 0 (CK_PhongMay_SoMayToiDa)';
UPDATE PhongMay SET SoMayToiDa = 0 WHERE MaPhong = 'A101';

PRINT N'8. Phiếu đang mở thứ hai cho cùng thiết bị (UX_Phieu_DangMo)';
INSERT INTO PhieuBaoHong (MaTB, MoTa, MaND_GhiNhan)
SELECT TOP 1 MaTB, N'Thử', 1 FROM PhieuBaoHong WHERE TrangThaiXuLy = N'Chờ xử lý';

PRINT N'9. Lần sửa đang mở thứ hai cho cùng phiếu (UX_SuaChua_DangMo)';
INSERT INTO SuaChua (MaPhieu, MaKTV)
SELECT TOP 1 MaPhieu, 2 FROM SuaChua WHERE NgayHoanThanh IS NULL;

PRINT N'10. Ngày hoàn thành trước ngày bắt đầu (CK_SuaChua_ThoiGian)';
UPDATE SuaChua SET NgayHoanThanh = DATEADD(DAY, -1, NgayBatDau) WHERE MaSC = 1;

PRINT N'11. Điều chuyển có máy cũ trùng máy mới (CK_LichSuDieuChuyen_KhacMay)';
INSERT INTO LichSuDieuChuyen (MaTB, MaMayCu, MaMayMoi, MaND) VALUES (1, 1, 1, 1);

PRINT N'12. Xóa phòng đang có máy và thiết bị (khóa ngoại chặn)';
DELETE FROM PhongMay WHERE MaPhong = 'A101';

PRINT N'13. Máy có hai thiết bị cùng loại (UX_ThietBi_MotLoaiMoiMay)';
INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay)
SELECT N'Thử', MaLoai, MaPhong, MaMay FROM ThietBi WHERE MaTB = 1;

ROLLBACK;
PRINT N'--- Đã hoàn tác, dữ liệu mẫu giữ nguyên ---';
GO
