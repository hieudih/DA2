using System;
using System.Collections.Generic;
using System.Data;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class PhongMayDAL
    {
        private const string CauChon =
            @"SELECT p.MaPhong, p.TenPhong, p.SoMayToiDa, p.TrangThai,
                     (SELECT COUNT(*) FROM MayTinh m
                      WHERE m.MaPhong = p.MaPhong AND m.TrangThai = @MayDangDung) AS SoMayDangDung
              FROM PhongMay p";

        public List<PhongMayDTO> TimKiem(string tuKhoa, string trangThai)
        {
            string sql = CauChon +
                @" WHERE (@TuKhoa = '' OR p.MaPhong LIKE @Mau OR p.TenPhong LIKE @Mau)
                     AND (@TrangThai IS NULL OR p.TrangThai = @TrangThai)
                   ORDER BY p.MaPhong";
            DataTable dt = DbHelper.ExecuteQuery(sql,
                DbHelper.ThamSo("@MayDangDung", HangSo.MayDangSuDung),
                DbHelper.ThamSo("@TuKhoa", tuKhoa),
                DbHelper.ThamSo("@Mau", DbHelper.MauLike(tuKhoa)),
                DbHelper.ThamSo("@TrangThai", trangThai));
            List<PhongMayDTO> ds = new List<PhongMayDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public PhongMayDTO LayTheoMa(string maPhong)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE p.MaPhong = @MaPhong",
                DbHelper.ThamSo("@MayDangDung", HangSo.MayDangSuDung),
                DbHelper.ThamSo("@MaPhong", maPhong));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public bool TonTai(string maPhong)
        {
            return DemTheo("SELECT COUNT(*) FROM PhongMay WHERE MaPhong = @MaPhong", maPhong) > 0;
        }

        public int DemPhongChuaNgung()
        {
            object kq = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM PhongMay WHERE TrangThai <> @NgungSuDung",
                DbHelper.ThamSo("@NgungSuDung", HangSo.PhongNgungSuDung));
            return Convert.ToInt32(kq);
        }

        public int DemMayDangDung(string maPhong)
        {
            object kq = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM MayTinh WHERE MaPhong = @MaPhong AND TrangThai = @MayDangDung",
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSo("@MayDangDung", HangSo.MayDangSuDung));
            return Convert.ToInt32(kq);
        }

        public int DemThietBiChuaXoa(string maPhong)
        {
            return DemTheo("SELECT COUNT(*) FROM ThietBi WHERE MaPhong = @MaPhong AND NgayXoa IS NULL", maPhong);
        }

        public int DemMay(string maPhong)
        {
            return DemTheo("SELECT COUNT(*) FROM MayTinh WHERE MaPhong = @MaPhong", maPhong);
        }

        public int DemThietBi(string maPhong)
        {
            return DemTheo("SELECT COUNT(*) FROM ThietBi WHERE MaPhong = @MaPhong", maPhong);
        }

        public void Them(PhongMayDTO p)
        {
            DbHelper.ExecuteNonQuery(
                @"INSERT INTO PhongMay (MaPhong, TenPhong, SoMayToiDa, TrangThai)
                  VALUES (@MaPhong, @TenPhong, @SoMayToiDa, @TrangThai)",
                DbHelper.ThamSo("@MaPhong", p.MaPhong),
                DbHelper.ThamSo("@TenPhong", p.TenPhong),
                DbHelper.ThamSo("@SoMayToiDa", p.SoMayToiDa),
                DbHelper.ThamSo("@TrangThai", p.TrangThai));
        }

        public void Sua(PhongMayDTO p)
        {
            DbHelper.ExecuteNonQuery(
                @"UPDATE PhongMay SET TenPhong = @TenPhong, SoMayToiDa = @SoMayToiDa, TrangThai = @TrangThai
                  WHERE MaPhong = @MaPhong",
                DbHelper.ThamSo("@TenPhong", p.TenPhong),
                DbHelper.ThamSo("@SoMayToiDa", p.SoMayToiDa),
                DbHelper.ThamSo("@TrangThai", p.TrangThai),
                DbHelper.ThamSo("@MaPhong", p.MaPhong));
        }

        public void Xoa(string maPhong)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM PhongMay WHERE MaPhong = @MaPhong",
                DbHelper.ThamSo("@MaPhong", maPhong));
        }

        private static int DemTheo(string sql, string maPhong)
        {
            object kq = DbHelper.ExecuteScalar(sql, DbHelper.ThamSo("@MaPhong", maPhong));
            return Convert.ToInt32(kq);
        }

        private static PhongMayDTO Doc(DataRow r)
        {
            return new PhongMayDTO
            {
                MaPhong = Convert.ToString(r["MaPhong"]),
                TenPhong = Convert.ToString(r["TenPhong"]),
                SoMayToiDa = Convert.ToInt32(r["SoMayToiDa"]),
                TrangThai = Convert.ToString(r["TrangThai"]),
                SoMayDangDung = Convert.ToInt32(r["SoMayDangDung"])
            };
        }
    }
}
