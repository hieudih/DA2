using System;
using System.Collections.Generic;
using System.Data;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class MayTinhDAL
    {
        private const string CauChon =
            @"SELECT m.MaMay, m.MaPhong, m.SoMay, m.CPU, m.RAM, m.OCung, m.HeDieuHanh, m.TrangThai,
                     (SELECT COUNT(*) FROM ThietBi t
                      WHERE t.MaMay = m.MaMay AND t.NgayXoa IS NULL) AS SoThietBi
              FROM MayTinh m";

        public List<MayTinhDTO> TimKiem(string maPhong, int? soMay, string trangThai)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon +
                @" WHERE (@MaPhong IS NULL OR m.MaPhong = @MaPhong)
                     AND (@SoMay IS NULL OR m.SoMay = @SoMay)
                     AND (@TrangThai IS NULL OR m.TrangThai = @TrangThai)
                   ORDER BY m.MaPhong, m.SoMay",
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSo("@SoMay", soMay),
                DbHelper.ThamSo("@TrangThai", trangThai));
            List<MayTinhDTO> ds = new List<MayTinhDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public MayTinhDTO LayTheoMa(int maMay)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE m.MaMay = @MaMay",
                DbHelper.ThamSo("@MaMay", maMay));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public MayTinhDTO LayTheoSoMay(string maPhong, int soMay)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE m.MaPhong = @MaPhong AND m.SoMay = @SoMay",
                DbHelper.ThamSo("@MaPhong", maPhong),
                DbHelper.ThamSo("@SoMay", soMay));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public int DemThietBiChuaXoa(int maMay)
        {
            return Dem("SELECT COUNT(*) FROM ThietBi WHERE MaMay = @MaMay AND NgayXoa IS NULL", maMay);
        }

        public int DemThietBi(int maMay)
        {
            return Dem("SELECT COUNT(*) FROM ThietBi WHERE MaMay = @MaMay", maMay);
        }

        public int DemLichSuDieuChuyen(int maMay)
        {
            return Dem("SELECT COUNT(*) FROM LichSuDieuChuyen WHERE MaMayCu = @MaMay OR MaMayMoi = @MaMay", maMay);
        }

        public int Them(MayTinhDTO m)
        {
            object kq = DbHelper.ExecuteScalar(
                @"INSERT INTO MayTinh (MaPhong, SoMay, CPU, RAM, OCung, HeDieuHanh, TrangThai)
                  VALUES (@MaPhong, @SoMay, @CPU, @RAM, @OCung, @HeDieuHanh, @TrangThai);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.ThamSo("@MaPhong", m.MaPhong),
                DbHelper.ThamSo("@SoMay", m.SoMay),
                DbHelper.ThamSo("@CPU", m.CPU),
                DbHelper.ThamSo("@RAM", m.RAM),
                DbHelper.ThamSo("@OCung", m.OCung),
                DbHelper.ThamSo("@HeDieuHanh", m.HeDieuHanh),
                DbHelper.ThamSo("@TrangThai", m.TrangThai));
            return Convert.ToInt32(kq);
        }

        public void Sua(MayTinhDTO m)
        {
            DbHelper.ExecuteNonQuery(
                @"UPDATE MayTinh SET SoMay = @SoMay, CPU = @CPU, RAM = @RAM, OCung = @OCung,
                         HeDieuHanh = @HeDieuHanh, TrangThai = @TrangThai
                  WHERE MaMay = @MaMay",
                DbHelper.ThamSo("@SoMay", m.SoMay),
                DbHelper.ThamSo("@CPU", m.CPU),
                DbHelper.ThamSo("@RAM", m.RAM),
                DbHelper.ThamSo("@OCung", m.OCung),
                DbHelper.ThamSo("@HeDieuHanh", m.HeDieuHanh),
                DbHelper.ThamSo("@TrangThai", m.TrangThai),
                DbHelper.ThamSo("@MaMay", m.MaMay));
        }

        public void Xoa(int maMay)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM MayTinh WHERE MaMay = @MaMay",
                DbHelper.ThamSo("@MaMay", maMay));
        }

        private static int Dem(string sql, int maMay)
        {
            object kq = DbHelper.ExecuteScalar(sql, DbHelper.ThamSo("@MaMay", maMay));
            return Convert.ToInt32(kq);
        }

        private static MayTinhDTO Doc(DataRow r)
        {
            return new MayTinhDTO
            {
                MaMay = Convert.ToInt32(r["MaMay"]),
                MaPhong = Convert.ToString(r["MaPhong"]),
                SoMay = Convert.ToInt32(r["SoMay"]),
                CPU = DbHelper.DocChuoi(r["CPU"]),
                RAM = DbHelper.DocChuoi(r["RAM"]),
                OCung = DbHelper.DocChuoi(r["OCung"]),
                HeDieuHanh = DbHelper.DocChuoi(r["HeDieuHanh"]),
                TrangThai = Convert.ToString(r["TrangThai"]),
                SoThietBi = Convert.ToInt32(r["SoThietBi"])
            };
        }
    }
}
