using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class ThietBiDAL
    {
        private const string CauChon =
            @"SELECT t.MaTB, t.TenTB, t.MaLoai, l.TenLoai, t.MaPhong, t.MaMay, m.SoMay,
                     t.NgayNhap, t.TrangThai, t.NgayXoa, t.MaND_Xoa
              FROM ThietBi t
              JOIN LoaiThietBi l ON l.MaLoai = t.MaLoai
              LEFT JOIN MayTinh m ON m.MaMay = t.MaMay";

        private const string SapXep = " ORDER BY t.MaPhong, m.SoMay, t.MaLoai, t.MaTB";

        public List<ThietBiDTO> TimKiem(string tuKhoa, int? maTB, int? maLoai, string maPhong, int? maMay,
            bool chiCapPhong, string trangThai)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                @" WHERE t.NgayXoa IS NULL
                     AND (@TuKhoa = '' OR t.TenTB LIKE @Mau OR t.MaTB = @MaTB)
                     AND (@MaLoai IS NULL OR t.MaLoai = @MaLoai)
                     AND (@MaPhong IS NULL OR t.MaPhong = @MaPhong)
                     AND (@MaMay IS NULL OR t.MaMay = @MaMay)
                     AND (@CapPhong = 0 OR t.MaMay IS NULL)
                     AND (@TrangThai IS NULL OR t.TrangThai = @TrangThai)" + SapXep,
                DbHelper.ThamSo("@TuKhoa", tuKhoa),
                DbHelper.ThamSo("@Mau", DbHelper.MauLike(tuKhoa)),
                DbHelper.ThamSoSo("@MaTB", maTB),
                DbHelper.ThamSoSo("@MaLoai", maLoai),
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSoSo("@MaMay", maMay),
                DbHelper.ThamSo("@CapPhong", chiCapPhong),
                DbHelper.ThamSo("@TrangThai", trangThai));
            return DocDanhSach(dt);
        }

        public List<ThietBiDTO> LayTheoMay(int maMay)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                " WHERE t.MaMay = @MaMay AND t.NgayXoa IS NULL" + SapXep,
                DbHelper.ThamSo("@MaMay", maMay));
            return DocDanhSach(dt);
        }

        public List<ThietBiDTO> LayTheoViTri(string maPhong, int? maMay)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                @" WHERE t.MaPhong = @MaPhong AND t.NgayXoa IS NULL
                     AND ((@MaMay IS NULL AND t.MaMay IS NULL) OR t.MaMay = @MaMay)" + SapXep,
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSoSo("@MaMay", maMay));
            return DocDanhSach(dt);
        }

        public List<ThietBiDTO> LayCoTheBaoHong(string maPhong, int? maMay, bool chiCapPhong)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                @" JOIN PhongMay p ON p.MaPhong = t.MaPhong
                   WHERE t.NgayXoa IS NULL AND t.TrangThai = @Tot
                     AND p.TrangThai <> @PhongNgung
                     AND (m.MaMay IS NULL OR m.TrangThai <> @MayNgung)
                     AND NOT EXISTS (SELECT 1 FROM PhieuBaoHong pb
                                     WHERE pb.MaTB = t.MaTB AND pb.TrangThaiXuLy IN (@ChoXuLy, @DangXuLy))
                     AND t.MaPhong = @MaPhong
                     AND (@MaMay IS NULL OR t.MaMay = @MaMay)
                     AND (@CapPhong = 0 OR t.MaMay IS NULL)" + SapXep,
                DbHelper.ThamSo("@Tot", HangSo.ThietBiTot),
                DbHelper.ThamSo("@PhongNgung", HangSo.PhongNgungSuDung),
                DbHelper.ThamSo("@MayNgung", HangSo.MayNgungSuDung),
                DbHelper.ThamSo("@ChoXuLy", HangSo.PhieuChoXuLy),
                DbHelper.ThamSo("@DangXuLy", HangSo.PhieuDangXuLy),
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSoSo("@MaMay", maMay),
                DbHelper.ThamSo("@CapPhong", chiCapPhong));
            return DocDanhSach(dt);
        }

        public ThietBiDTO LayTheoMa(int maTB)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE t.MaTB = @MaTB AND t.NgayXoa IS NULL",
                DbHelper.ThamSo("@MaTB", maTB));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public ThietBiDTO LayCungLoaiTrenMay(int maMay, int maLoai)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                " WHERE t.MaMay = @MaMay AND t.MaLoai = @MaLoai AND t.NgayXoa IS NULL ORDER BY t.MaTB",
                DbHelper.ThamSo("@MaMay", maMay),
                DbHelper.ThamSo("@MaLoai", maLoai));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public int DemPhieuDangMo(int maTB)
        {
            object kq = DbHelper.ExecuteScalar(
                @"SELECT COUNT(*) FROM PhieuBaoHong
                  WHERE MaTB = @MaTB AND TrangThaiXuLy IN (@ChoXuLy, @DangXuLy)",
                DbHelper.ThamSo("@MaTB", maTB),
                DbHelper.ThamSo("@ChoXuLy", HangSo.PhieuChoXuLy),
                DbHelper.ThamSo("@DangXuLy", HangSo.PhieuDangXuLy));
            return Convert.ToInt32(kq);
        }

        public int DemPhieu(int maTB)
        {
            object kq = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM PhieuBaoHong WHERE MaTB = @MaTB",
                DbHelper.ThamSo("@MaTB", maTB));
            return Convert.ToInt32(kq);
        }

        public int Them(ThietBiDTO t, int maND)
        {
            try
            {
                return DbHelper.ChayTransaction((cn, tr) =>
                {
                    object ma = DbHelper.ExecuteScalar(cn, tr,
                        @"INSERT INTO ThietBi (TenTB, MaLoai, MaPhong, MaMay, NgayNhap, TrangThai)
                          VALUES (@TenTB, @MaLoai, @MaPhong, @MaMay, @NgayNhap, @TrangThai);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        DbHelper.ThamSo("@TenTB", t.TenTB),
                        DbHelper.ThamSo("@MaLoai", t.MaLoai),
                        DbHelper.ThamSo("@MaPhong", t.MaPhong),
                        DbHelper.ThamSoSo("@MaMay", t.MaMay),
                        DbHelper.ThamSo("@NgayNhap", t.NgayNhap),
                        DbHelper.ThamSo("@TrangThai", t.TrangThai));
                    int maTB = Convert.ToInt32(ma);
                    DbHelper.ExecuteNonQuery(cn, tr,
                        @"INSERT INTO LichSuTrangThai (MaTB, TrangThaiCu, TrangThaiMoi, ThoiGian, MaND)
                          VALUES (@MaTB, NULL, @TrangThai, GETDATE(), @MaND)",
                        DbHelper.ThamSo("@MaTB", maTB),
                        DbHelper.ThamSo("@TrangThai", t.TrangThai),
                        DbHelper.ThamSo("@MaND", maND));
                    return maTB;
                });
            }
            catch (SqlException ex) when (LaLoiTrungKhoa(ex))
            {
                throw new DBConcurrencyException("Máy " + t.MaMay + " vừa được gắn thiết bị cùng loại.", ex);
            }
        }

        public void Sua(int maTB, string tenTB, DateTime ngayNhap)
        {
            int soDong = DbHelper.ExecuteNonQuery(
                "UPDATE ThietBi SET TenTB = @TenTB, NgayNhap = @NgayNhap WHERE MaTB = @MaTB AND NgayXoa IS NULL",
                DbHelper.ThamSo("@TenTB", tenTB),
                DbHelper.ThamSo("@NgayNhap", ngayNhap),
                DbHelper.ThamSo("@MaTB", maTB));
            if (soDong != 1)
                throw new DBConcurrencyException("Thiết bị " + maTB + " không còn tồn tại.");
        }

        public void XoaHan(int maTB)
        {
            DbHelper.ChayTransaction((cn, tr) =>
            {
                DbHelper.ExecuteNonQuery(cn, tr, "DELETE FROM LichSuDieuChuyen WHERE MaTB = @MaTB",
                    DbHelper.ThamSo("@MaTB", maTB));
                DbHelper.ExecuteNonQuery(cn, tr, "DELETE FROM LichSuTrangThai WHERE MaTB = @MaTB",
                    DbHelper.ThamSo("@MaTB", maTB));
                int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                    @"DELETE FROM ThietBi
                      WHERE MaTB = @MaTB AND NOT EXISTS (SELECT 1 FROM PhieuBaoHong p WHERE p.MaTB = @MaTB)",
                    DbHelper.ThamSo("@MaTB", maTB));
                if (soDong != 1)
                    throw new DBConcurrencyException("Thiết bị " + maTB + " vừa có phiếu báo hỏng.");
            });
        }

        public void XoaMem(int maTB, int maND)
        {
            int soDong = DbHelper.ExecuteNonQuery(
                @"UPDATE ThietBi SET NgayXoa = GETDATE(), MaND_Xoa = @MaND
                  WHERE MaTB = @MaTB AND NgayXoa IS NULL
                    AND NOT EXISTS (SELECT 1 FROM PhieuBaoHong p
                                    WHERE p.MaTB = @MaTB AND p.TrangThaiXuLy IN (@ChoXuLy, @DangXuLy))",
                DbHelper.ThamSo("@MaND", maND),
                DbHelper.ThamSo("@MaTB", maTB),
                DbHelper.ThamSo("@ChoXuLy", HangSo.PhieuChoXuLy),
                DbHelper.ThamSo("@DangXuLy", HangSo.PhieuDangXuLy));
            if (soDong != 1)
                throw new DBConcurrencyException("Thiết bị " + maTB + " vừa thay đổi.");
        }

        public void Chuyen(int maTB, int? maMayCu, int? maMayMoi, int maND)
        {
            try
            {
                DbHelper.ChayTransaction((cn, tr) =>
                {
                    int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                        @"UPDATE ThietBi SET MaMay = @MaMayMoi
                          WHERE MaTB = @MaTB AND NgayXoa IS NULL
                            AND (TrangThai <> @DangSua OR @MaMayMoi IS NULL)
                            AND ((MaMay IS NULL AND @MaMayCu IS NULL) OR MaMay = @MaMayCu)",
                        DbHelper.ThamSoSo("@MaMayMoi", maMayMoi),
                        DbHelper.ThamSo("@MaTB", maTB),
                        DbHelper.ThamSo("@DangSua", HangSo.ThietBiDangSua),
                        DbHelper.ThamSoSo("@MaMayCu", maMayCu));
                    if (soDong != 1)
                        throw new DBConcurrencyException("Thiết bị " + maTB + " vừa thay đổi vị trí hoặc trạng thái.");
                    GhiLichSuDieuChuyen(cn, tr, maTB, maMayCu, maMayMoi, maND);
                });
            }
            catch (SqlException ex) when (LaLoiTrungKhoa(ex))
            {
                throw new DBConcurrencyException("Máy " + maMayMoi + " vừa được gắn thiết bị cùng loại.", ex);
            }
        }

        public void HoanDoi(int maTB1, int? viTri1, int maTB2, int? viTri2, int maND)
        {
            try
            {
                DbHelper.ChayTransaction((cn, tr) =>
                {
                    int soDong = DbHelper.ExecuteNonQuery(cn, tr,
                        @"UPDATE ThietBi SET MaMay = CASE MaTB WHEN @MaTB1 THEN @ViTri2 ELSE @ViTri1 END
                          WHERE NgayXoa IS NULL
                            AND ((MaTB = @MaTB1
                                  AND ((MaMay IS NULL AND @ViTri1 IS NULL) OR MaMay = @ViTri1)
                                  AND (TrangThai <> @DangSua OR @ViTri2 IS NULL))
                              OR (MaTB = @MaTB2
                                  AND ((MaMay IS NULL AND @ViTri2 IS NULL) OR MaMay = @ViTri2)
                                  AND (TrangThai <> @DangSua OR @ViTri1 IS NULL)))",
                        DbHelper.ThamSo("@MaTB1", maTB1),
                        DbHelper.ThamSo("@MaTB2", maTB2),
                        DbHelper.ThamSoSo("@ViTri1", viTri1),
                        DbHelper.ThamSoSo("@ViTri2", viTri2),
                        DbHelper.ThamSo("@DangSua", HangSo.ThietBiDangSua));
                    if (soDong != 2)
                        throw new DBConcurrencyException("Thiết bị " + maTB1 + " hoặc " + maTB2 + " vừa thay đổi.");
                    GhiLichSuDieuChuyen(cn, tr, maTB1, viTri1, viTri2, maND);
                    GhiLichSuDieuChuyen(cn, tr, maTB2, viTri2, viTri1, maND);
                });
            }
            catch (SqlException ex) when (LaLoiTrungKhoa(ex))
            {
                throw new DBConcurrencyException("Vị trí hoán đổi vừa được gắn thiết bị cùng loại.", ex);
            }
        }

        public List<LichSuTrangThaiDTO> LayLichSuTrangThai(int maTB)
        {
            DataTable dt = DbHelper.ExecuteQuery(
                @"SELECT ls.MaLS, ls.MaTB, ls.TrangThaiCu, ls.TrangThaiMoi, ls.ThoiGian, ls.MaND, nd.HoTen
                  FROM LichSuTrangThai ls
                  JOIN NguoiDung nd ON nd.MaND = ls.MaND
                  WHERE ls.MaTB = @MaTB
                  ORDER BY ls.ThoiGian DESC, ls.MaLS DESC",
                DbHelper.ThamSo("@MaTB", maTB));
            List<LichSuTrangThaiDTO> ds = new List<LichSuTrangThaiDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new LichSuTrangThaiDTO
                {
                    MaLS = Convert.ToInt32(r["MaLS"]),
                    MaTB = Convert.ToInt32(r["MaTB"]),
                    TrangThaiCu = DbHelper.DocChuoi(r["TrangThaiCu"]),
                    TrangThaiMoi = Convert.ToString(r["TrangThaiMoi"]),
                    ThoiGian = Convert.ToDateTime(r["ThoiGian"]),
                    MaND = Convert.ToInt32(r["MaND"]),
                    HoTen = Convert.ToString(r["HoTen"])
                });
            }
            return ds;
        }

        public List<LichSuDieuChuyenDTO> LayLichSuDieuChuyen(int maTB)
        {
            DataTable dt = DbHelper.ExecuteQuery(
                @"SELECT d.MaLSDC, d.MaTB, d.MaMayCu, mc.SoMay AS SoMayCu, d.MaMayMoi, mm.SoMay AS SoMayMoi,
                         d.ThoiGian, d.MaND, nd.HoTen
                  FROM LichSuDieuChuyen d
                  LEFT JOIN MayTinh mc ON mc.MaMay = d.MaMayCu
                  LEFT JOIN MayTinh mm ON mm.MaMay = d.MaMayMoi
                  JOIN NguoiDung nd ON nd.MaND = d.MaND
                  WHERE d.MaTB = @MaTB
                  ORDER BY d.ThoiGian DESC, d.MaLSDC DESC",
                DbHelper.ThamSo("@MaTB", maTB));
            List<LichSuDieuChuyenDTO> ds = new List<LichSuDieuChuyenDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new LichSuDieuChuyenDTO
                {
                    MaLSDC = Convert.ToInt32(r["MaLSDC"]),
                    MaTB = Convert.ToInt32(r["MaTB"]),
                    MaMayCu = DbHelper.DocSoNull(r["MaMayCu"]),
                    SoMayCu = DbHelper.DocSoNull(r["SoMayCu"]),
                    MaMayMoi = DbHelper.DocSoNull(r["MaMayMoi"]),
                    SoMayMoi = DbHelper.DocSoNull(r["SoMayMoi"]),
                    ThoiGian = Convert.ToDateTime(r["ThoiGian"]),
                    MaND = Convert.ToInt32(r["MaND"]),
                    HoTen = Convert.ToString(r["HoTen"])
                });
            }
            return ds;
        }

        private static void GhiLichSuDieuChuyen(SqlConnection cn, SqlTransaction tr, int maTB, int? maMayCu, int? maMayMoi, int maND)
        {
            DbHelper.ExecuteNonQuery(cn, tr,
                @"INSERT INTO LichSuDieuChuyen (MaTB, MaMayCu, MaMayMoi, ThoiGian, MaND)
                  VALUES (@MaTB, @MaMayCu, @MaMayMoi, GETDATE(), @MaND)",
                DbHelper.ThamSo("@MaTB", maTB),
                DbHelper.ThamSoSo("@MaMayCu", maMayCu),
                DbHelper.ThamSoSo("@MaMayMoi", maMayMoi),
                DbHelper.ThamSo("@MaND", maND));
        }

        private static bool LaLoiTrungKhoa(SqlException ex)
        {
            return ex.Number == 2601 || ex.Number == 2627;
        }

        private static List<ThietBiDTO> DocDanhSach(DataTable dt)
        {
            List<ThietBiDTO> ds = new List<ThietBiDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        private static ThietBiDTO Doc(DataRow r)
        {
            return new ThietBiDTO
            {
                MaTB = Convert.ToInt32(r["MaTB"]),
                TenTB = Convert.ToString(r["TenTB"]),
                MaLoai = Convert.ToInt32(r["MaLoai"]),
                TenLoai = Convert.ToString(r["TenLoai"]),
                MaPhong = Convert.ToString(r["MaPhong"]),
                MaMay = DbHelper.DocSoNull(r["MaMay"]),
                SoMay = DbHelper.DocSoNull(r["SoMay"]),
                NgayNhap = Convert.ToDateTime(r["NgayNhap"]),
                TrangThai = Convert.ToString(r["TrangThai"]),
                NgayXoa = DbHelper.DocNgayNull(r["NgayXoa"]),
                MaND_Xoa = DbHelper.DocSoNull(r["MaND_Xoa"])
            };
        }
    }
}
