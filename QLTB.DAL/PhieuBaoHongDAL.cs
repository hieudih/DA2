using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class PhieuBaoHongDAL
    {
        private const string CauChon =
            @"SELECT p.MaPhieu, p.MaTB, p.NgayBao, p.NguoiBao, p.MoTa, p.MaND_GhiNhan, p.TrangThaiXuLy,
                     t.TenTB, l.TenLoai, t.MaPhong, m.SoMay, t.TrangThai AS TrangThaiThietBi,
                     CAST(CASE WHEN t.NgayXoa IS NULL THEN 0 ELSE 1 END AS BIT) AS ThietBiDaXoa,
                     gn.HoTen AS TenNguoiGhiNhan,
                     (SELECT s.MaSC FROM SuaChua s
                      WHERE s.MaPhieu = p.MaPhieu AND s.NgayHoanThanh IS NULL) AS MaSCDangMo,
                     sc.MaKTV AS MaKTVXuLy, ktv.HoTen AS TenKTVXuLy, ktv.TrangThai AS TrangThaiKTVXuLy
              FROM PhieuBaoHong p
              JOIN ThietBi t ON t.MaTB = p.MaTB
              JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
              LEFT JOIN MayTinh m ON m.MaMay = t.MaMay
              JOIN NguoiDung gn ON gn.MaND = p.MaND_GhiNhan
              OUTER APPLY (SELECT TOP 1 s.MaKTV FROM SuaChua s
                           WHERE s.MaPhieu = p.MaPhieu ORDER BY s.MaSC DESC) sc
              LEFT JOIN NguoiDung ktv ON ktv.MaND = sc.MaKTV";

        private const string CauChonLanSua =
            @"SELECT s.MaSC, s.MaPhieu, s.MaKTV, s.NgayBatDau, s.NgayHoanThanh, s.NoiDung, s.KetQua,
                     nd.HoTen AS TenKTV,
                     ROW_NUMBER() OVER (PARTITION BY s.MaPhieu ORDER BY s.MaSC) AS LanThu
              FROM SuaChua s
              JOIN NguoiDung nd ON nd.MaND = s.MaKTV";

        public List<PhieuBaoHongDTO> TimKiem(bool chiDangMo, string trangThai)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                @" WHERE (@ChiDangMo = 0 OR p.TrangThaiXuLy IN (@ChoXuLy, @DangXuLy))
                     AND (@TrangThai IS NULL OR p.TrangThaiXuLy = @TrangThai)
                   ORDER BY CASE WHEN p.TrangThaiXuLy IN (@ChoXuLy, @DangXuLy) THEN 0 ELSE 1 END,
                            CASE WHEN p.TrangThaiXuLy IN (@ChoXuLy, @DangXuLy) THEN p.NgayBao END,
                            p.NgayBao DESC",
                DbHelper.ThamSo("@ChiDangMo", chiDangMo),
                DbHelper.ThamSo("@TrangThai", trangThai),
                DbHelper.ThamSo("@ChoXuLy", HangSo.PhieuChoXuLy),
                DbHelper.ThamSo("@DangXuLy", HangSo.PhieuDangXuLy));
            List<PhieuBaoHongDTO> ds = new List<PhieuBaoHongDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public PhieuBaoHongDTO LayTheoMa(int maPhieu)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE p.MaPhieu = @MaPhieu",
                DbHelper.ThamSo("@MaPhieu", maPhieu));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public List<PhieuBaoHongDTO> LayTheoThietBi(int maTB)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                " WHERE p.MaTB = @MaTB ORDER BY p.NgayBao DESC, p.MaPhieu DESC",
                DbHelper.ThamSo("@MaTB", maTB));
            List<PhieuBaoHongDTO> ds = new List<PhieuBaoHongDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public List<SuaChuaDTO> LayLanSua(int maPhieu)
        {
            return DocLanSua(DbHelper.ExecuteQuery(CauChonLanSua +
                " WHERE s.MaPhieu = @MaPhieu ORDER BY s.MaSC",
                DbHelper.ThamSo("@MaPhieu", maPhieu)));
        }

        public List<SuaChuaDTO> LayLanSuaTheoThietBi(int maTB)
        {
            return DocLanSua(DbHelper.ExecuteQuery(CauChonLanSua +
                @" JOIN PhieuBaoHong p ON p.MaPhieu = s.MaPhieu
                   WHERE p.MaTB = @MaTB ORDER BY s.NgayBatDau DESC, s.MaSC DESC",
                DbHelper.ThamSo("@MaTB", maTB)));
        }

        private static List<SuaChuaDTO> DocLanSua(DataTable dt)
        {
            List<SuaChuaDTO> ds = new List<SuaChuaDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new SuaChuaDTO
                {
                    MaSC = Convert.ToInt32(r["MaSC"]),
                    MaPhieu = Convert.ToInt32(r["MaPhieu"]),
                    MaKTV = Convert.ToInt32(r["MaKTV"]),
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayHoanThanh = DbHelper.DocNgayNull(r["NgayHoanThanh"]),
                    NoiDung = DbHelper.DocChuoi(r["NoiDung"]),
                    KetQua = DbHelper.DocChuoi(r["KetQua"]),
                    LanThu = Convert.ToInt32(r["LanThu"]),
                    TenKTV = Convert.ToString(r["TenKTV"])
                });
            }
            return ds;
        }

        public int GhiNhan(int maTB, string nguoiBao, string moTa, int maND)
        {
            try
            {
                return DbHelper.ChayTransaction((cn, tr) =>
                {
                    DateTime bayGio = LayGioServer(cn, tr);
                    DoiTrangThaiThietBi(cn, tr, maTB, HangSo.ThietBiTot, HangSo.ThietBiHong, bayGio, maND);

                    object ma = DbHelper.ExecuteScalar(cn, tr,
                        @"INSERT INTO PhieuBaoHong (MaTB, NgayBao, NguoiBao, MoTa, MaND_GhiNhan, TrangThaiXuLy)
                          VALUES (@MaTB, @NgayBao, @NguoiBao, @MoTa, @MaND, @ChoXuLy);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        DbHelper.ThamSo("@MaTB", maTB),
                        DbHelper.ThamSo("@NgayBao", bayGio),
                        DbHelper.ThamSo("@NguoiBao", nguoiBao),
                        DbHelper.ThamSo("@MoTa", moTa),
                        DbHelper.ThamSo("@MaND", maND),
                        DbHelper.ThamSo("@ChoXuLy", HangSo.PhieuChoXuLy));
                    return Convert.ToInt32(ma);
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new DBConcurrencyException("Thiết bị " + maTB + " vừa có phiếu báo hỏng.", ex);
            }
        }

        public void NhanXuLy(int maPhieu, int maTB, int maKTV)
        {
            try
            {
                DbHelper.ChayTransaction((cn, tr) =>
                {
                    DateTime bayGio = LayGioServer(cn, tr);
                    DoiTrangThaiPhieu(cn, tr, maPhieu, HangSo.PhieuChoXuLy, HangSo.PhieuDangXuLy);
                    DoiTrangThaiThietBi(cn, tr, maTB, HangSo.ThietBiHong, HangSo.ThietBiDangSua, bayGio, maKTV);
                    MoLanSua(cn, tr, maPhieu, maKTV, bayGio);
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new DBConcurrencyException("Phiếu " + maPhieu + " vừa có người nhận.", ex);
            }
        }

        public void NhanLai(int maPhieu, int maSCCu, int maKTVCu, int maKTVMoi, string ketQuaChuyenGiao)
        {
            try
            {
                DbHelper.ChayTransaction((cn, tr) =>
                {
                    DateTime bayGio = LayGioServer(cn, tr);
                    int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                        @"UPDATE SuaChua SET NgayHoanThanh = @BayGio, KetQua = @KetQua
                          WHERE MaSC = @MaSC AND MaKTV = @MaKTVCu AND NgayHoanThanh IS NULL
                            AND EXISTS (SELECT 1 FROM NguoiDung
                                        WHERE MaND = @MaKTVCu AND TrangThai <> @HoatDong)",
                        DbHelper.ThamSo("@BayGio", bayGio),
                        DbHelper.ThamSo("@KetQua", ketQuaChuyenGiao),
                        DbHelper.ThamSo("@MaSC", maSCCu),
                        DbHelper.ThamSo("@MaKTVCu", maKTVCu),
                        DbHelper.ThamSo("@HoatDong", HangSo.TaiKhoanHoatDong));
                    if (soDong != 1)
                        throw new DBConcurrencyException("Lần sửa " + maSCCu + " vừa thay đổi.");
                    MoLanSua(cn, tr, maPhieu, maKTVMoi, bayGio);
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new DBConcurrencyException("Phiếu " + maPhieu + " vừa có người nhận lại.", ex);
            }
        }

        public void CapNhatLanSua(int maPhieu, int maTB, int maSC, int maKTV, string noiDung, string ketQua,
            string trangThaiPhieuMoi, string trangThaiThietBiMoi)
        {
            try
            {
                DbHelper.ChayTransaction((cn, tr) =>
                {
                    DateTime bayGio = LayGioServer(cn, tr);
                    int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                        @"UPDATE SuaChua SET NgayHoanThanh = @BayGio, NoiDung = @NoiDung, KetQua = @KetQua
                          WHERE MaSC = @MaSC AND MaKTV = @MaKTV AND NgayHoanThanh IS NULL",
                        DbHelper.ThamSo("@BayGio", bayGio),
                        DbHelper.ThamSo("@NoiDung", noiDung),
                        DbHelper.ThamSo("@KetQua", ketQua),
                        DbHelper.ThamSo("@MaSC", maSC),
                        DbHelper.ThamSo("@MaKTV", maKTV));
                    if (soDong != 1)
                        throw new DBConcurrencyException("Lần sửa " + maSC + " vừa thay đổi.");

                    if (trangThaiPhieuMoi == null)
                    {
                        MoLanSua(cn, tr, maPhieu, maKTV, bayGio);
                        return;
                    }
                    DoiTrangThaiPhieu(cn, tr, maPhieu, HangSo.PhieuDangXuLy, trangThaiPhieuMoi);
                    DoiTrangThaiThietBi(cn, tr, maTB, HangSo.ThietBiDangSua, trangThaiThietBiMoi, bayGio, maKTV);
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new DBConcurrencyException("Phiếu " + maPhieu + " vừa thay đổi.", ex);
            }
        }

        private static DateTime LayGioServer(SqlConnection cn, SqlTransaction tr)
        {
            return Convert.ToDateTime(DbHelper.ExecuteScalar(cn, tr, "SELECT GETDATE()"));
        }

        private static void DoiTrangThaiPhieu(SqlConnection cn, SqlTransaction tr, int maPhieu,
            string trangThaiCu, string trangThaiMoi)
        {
            int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                @"UPDATE PhieuBaoHong SET TrangThaiXuLy = @Moi
                  WHERE MaPhieu = @MaPhieu AND TrangThaiXuLy = @Cu",
                DbHelper.ThamSo("@Moi", trangThaiMoi),
                DbHelper.ThamSo("@MaPhieu", maPhieu),
                DbHelper.ThamSo("@Cu", trangThaiCu));
            if (soDong != 1)
                throw new DBConcurrencyException("Phiếu " + maPhieu + " vừa thay đổi trạng thái.");
        }

        private static void DoiTrangThaiThietBi(SqlConnection cn, SqlTransaction tr, int maTB,
            string trangThaiCu, string trangThaiMoi, DateTime bayGio, int maND)
        {
            int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                @"UPDATE ThietBi SET TrangThai = @Moi
                  WHERE MaTB = @MaTB AND NgayXoa IS NULL AND TrangThai = @Cu",
                DbHelper.ThamSo("@Moi", trangThaiMoi),
                DbHelper.ThamSo("@MaTB", maTB),
                DbHelper.ThamSo("@Cu", trangThaiCu));
            if (soDong != 1)
                throw new DBConcurrencyException("Thiết bị " + maTB + " vừa thay đổi trạng thái.");

            DbHelper.ExecuteNonQuery(cn, tr,
                @"INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND)
                  VALUES (@MaTB, @Cu, @Moi, @ThoiGian, @MaND)",
                DbHelper.ThamSo("@MaTB", maTB),
                DbHelper.ThamSo("@Cu", trangThaiCu),
                DbHelper.ThamSo("@Moi", trangThaiMoi),
                DbHelper.ThamSo("@ThoiGian", bayGio),
                DbHelper.ThamSo("@MaND", maND));
        }

        private static void MoLanSua(SqlConnection cn, SqlTransaction tr, int maPhieu, int maKTV, DateTime bayGio)
        {
            DbHelper.ExecuteNonQuery(cn, tr,
                @"INSERT INTO SuaChua (MaPhieu, MaKTV, NgayBatDau)
                  VALUES (@MaPhieu, @MaKTV, @NgayBatDau)",
                DbHelper.ThamSo("@MaPhieu", maPhieu),
                DbHelper.ThamSo("@MaKTV", maKTV),
                DbHelper.ThamSo("@NgayBatDau", bayGio));
        }

        private static PhieuBaoHongDTO Doc(DataRow r)
        {
            return new PhieuBaoHongDTO
            {
                MaPhieu = Convert.ToInt32(r["MaPhieu"]),
                MaTB = Convert.ToInt32(r["MaTB"]),
                NgayBao = Convert.ToDateTime(r["NgayBao"]),
                NguoiBao = DbHelper.DocChuoi(r["NguoiBao"]),
                MoTa = Convert.ToString(r["MoTa"]),
                MaND_GhiNhan = Convert.ToInt32(r["MaND_GhiNhan"]),
                TrangThaiXuLy = Convert.ToString(r["TrangThaiXuLy"]),
                TenTB = Convert.ToString(r["TenTB"]),
                TenLoai = Convert.ToString(r["TenLoai"]),
                MaPhong = Convert.ToString(r["MaPhong"]),
                SoMay = DbHelper.DocSoNull(r["SoMay"]),
                TrangThaiThietBi = Convert.ToString(r["TrangThaiThietBi"]),
                ThietBiDaXoa = Convert.ToBoolean(r["ThietBiDaXoa"]),
                TenNguoiGhiNhan = Convert.ToString(r["TenNguoiGhiNhan"]),
                MaSCDangMo = DbHelper.DocSoNull(r["MaSCDangMo"]),
                MaKTVXuLy = DbHelper.DocSoNull(r["MaKTVXuLy"]),
                TenKTVXuLy = DbHelper.DocChuoi(r["TenKTVXuLy"]),
                TrangThaiKTVXuLy = DbHelper.DocChuoi(r["TrangThaiKTVXuLy"])
            };
        }
    }
}
