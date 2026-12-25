using System;
using System.Data;

namespace QLTB.DAL
{
    public class SuCoDAL
    {
        public DataTable DanhSach(int? maTB)
        {
            return DbHelper.ExecuteQuery(@"SELECT p.MaPhieu, p.MaTB, t.TenTB, t.MaPhong, p.NgayBao,
                p.TrangThaiXuLy, p.NguoiBao, n.HoTen AS NguoiGhiNhan, p.MoTa, s.MaSC AS LanDangMo
                FROM PhieuBaoHong p JOIN ThietBi t ON t.MaTB=p.MaTB
                JOIN NguoiDung n ON n.MaND=p.MaND_GhiNhan
                LEFT JOIN SuaChua s ON s.MaPhieu=p.MaPhieu AND s.NgayHoanThanh IS NULL
                WHERE @tb IS NULL OR p.MaTB=@tb ORDER BY p.NgayBao DESC, p.MaPhieu DESC",
                DbHelper.ThamSoSo("@tb", maTB));
        }

        public DataTable LichSu(int? maPhieu, int? maTB)
        {
            return DbHelper.ExecuteQuery(@"SELECT s.MaPhieu, s.MaSC, n.HoTen AS KyThuatVien, s.NgayBatDau,
                s.NgayHoanThanh, s.NoiDung, s.KetQua FROM SuaChua s
                JOIN PhieuBaoHong p ON p.MaPhieu=s.MaPhieu JOIN NguoiDung n ON n.MaND=s.MaKTV
                WHERE (@phieu IS NULL OR s.MaPhieu=@phieu) AND (@tb IS NULL OR p.MaTB=@tb)
                ORDER BY s.NgayBatDau DESC, s.MaSC DESC",
                DbHelper.ThamSoSo("@phieu", maPhieu), DbHelper.ThamSoSo("@tb", maTB));
        }

        public int BaoHong(int maTB, int maND, string nguoiBao, string moTa)
        {
            return DbHelper.ChayTransaction((cn, tr) => Convert.ToInt32(DbHelper.ExecuteScalar(cn, tr, @"
                DECLARE @cu nvarchar(20);
                SELECT @cu=TrangThai FROM ThietBi WITH (UPDLOCK,HOLDLOCK) WHERE MaTB=@tb AND NgayXoa IS NULL;
                IF @cu IS NULL THROW 51001,N'Thiết bị đã bị xóa hoặc không tồn tại.',1;
                IF @cu=N'Đang sửa' OR EXISTS (SELECT 1 FROM PhieuBaoHong WHERE MaTB=@tb
                     AND TrangThaiXuLy IN (N'Chờ xử lý',N'Đang xử lý'))
                    THROW 51001,N'Thiết bị đang sửa hoặc đã có phiếu chưa xử lý xong.',1;
                INSERT PhieuBaoHong(MaTB,NguoiBao,MoTa,MaND_GhiNhan) VALUES (@tb,@bao,@mota,@nd);
                DECLARE @id int=CONVERT(int,SCOPE_IDENTITY());
                IF @cu<>N'Hỏng'
                BEGIN
                    UPDATE ThietBi SET TrangThai=N'Hỏng' WHERE MaTB=@tb;
                    INSERT LichSuTrangThai(MaTB,TrangThaiCu,TrangThaiMoi,MaND) VALUES(@tb,@cu,N'Hỏng',@nd);
                END;
                SELECT @id;", DbHelper.ThamSo("@tb",maTB), DbHelper.ThamSo("@nd",maND),
                DbHelper.ThamSo("@bao",nguoiBao), DbHelper.ThamSo("@mota",moTa))));
        }

        public void TiepNhan(int phieu, int nd)
        {
            DbHelper.ChayTransaction((cn,tr) => {
                DbHelper.ExecuteNonQuery(cn,tr,@"
                    DECLARE @tb int;
                    UPDATE PhieuBaoHong SET TrangThaiXuLy=N'Đang xử lý', @tb=MaTB
                    WHERE MaPhieu=@p AND TrangThaiXuLy=N'Chờ xử lý';
                    IF @@ROWCOUNT<>1 THROW 51001,N'Phiếu không còn chờ xử lý. Hãy tải lại.',1;
                    UPDATE ThietBi SET TrangThai=N'Đang sửa' WHERE MaTB=@tb AND NgayXoa IS NULL AND TrangThai=N'Hỏng';
                    IF @@ROWCOUNT<>1 THROW 51001,N'Trạng thái thiết bị không phù hợp.',1;
                    INSERT SuaChua(MaPhieu,MaKTV) VALUES(@p,@nd);
                    INSERT LichSuTrangThai(MaTB,TrangThaiCu,TrangThaiMoi,MaND) VALUES(@tb,N'Hỏng',N'Đang sửa',@nd);",
                    DbHelper.ThamSo("@p",phieu),DbHelper.ThamSo("@nd",nd));
            });
        }

        public void GhiKetQua(int phieu,int lanSua,int nd,string noiDung,string ketQua,string trangThaiPhieu)
        {
            DbHelper.ChayTransaction((cn,tr) => {
                DbHelper.ExecuteNonQuery(cn,tr,@"
                    DECLARE @tb int, @luc datetime=GETDATE();
                    UPDATE PhieuBaoHong SET TrangThaiXuLy=@tt, @tb=MaTB
                    WHERE MaPhieu=@p AND TrangThaiXuLy=N'Đang xử lý';
                    IF @@ROWCOUNT<>1 THROW 51001,N'Phiếu đã thay đổi. Hãy tải lại.',1;
                    UPDATE SuaChua SET NoiDung=@noi, KetQua=@kq, NgayHoanThanh=@luc
                    WHERE MaSC=@lan AND MaPhieu=@p AND NgayHoanThanh IS NULL;
                    IF @@ROWCOUNT<>1 THROW 51001,N'Lần sửa đã thay đổi. Hãy tải lại.',1;
                    IF @tt=N'Đang xử lý'
                        INSERT SuaChua(MaPhieu,MaKTV,NgayBatDau) VALUES(@p,@nd,@luc);
                    ELSE
                    BEGIN
                        DECLARE @moi nvarchar(20)=CASE WHEN @tt=N'Hoàn thành' THEN N'Tốt' ELSE N'Hỏng' END;
                        UPDATE ThietBi SET TrangThai=@moi WHERE MaTB=@tb AND TrangThai=N'Đang sửa' AND NgayXoa IS NULL;
                        IF @@ROWCOUNT<>1 THROW 51001,N'Trạng thái thiết bị không phù hợp.',1;
                        INSERT LichSuTrangThai(MaTB,TrangThaiCu,TrangThaiMoi,MaND)
                        VALUES(@tb,N'Đang sửa',@moi,@nd);
                    END;",DbHelper.ThamSo("@p",phieu),DbHelper.ThamSo("@lan",lanSua),DbHelper.ThamSo("@nd",nd),
                    DbHelper.ThamSo("@noi",noiDung),DbHelper.ThamSo("@kq",ketQua),DbHelper.ThamSo("@tt",trangThaiPhieu));
            });
        }
    }
}
