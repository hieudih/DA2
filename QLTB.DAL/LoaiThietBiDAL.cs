using System;
using System.Collections.Generic;
using System.Data;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class LoaiThietBiDAL
    {
        public List<LoaiThietBiDTO> LayTatCa()
        {
            DataTable dt = DbHelper.ExecuteQuery("SELECT MaLoai, TenLoai FROM LoaiThietBi ORDER BY MaLoai");
            List<LoaiThietBiDTO> ds = new List<LoaiThietBiDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public LoaiThietBiDTO LayTheoMa(int maLoai)
        {
            DataTable dt = DbHelper.ExecuteQuery("SELECT MaLoai, TenLoai FROM LoaiThietBi WHERE MaLoai = @MaLoai",
                DbHelper.ThamSo("@MaLoai", maLoai));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        private static LoaiThietBiDTO Doc(DataRow r)
        {
            return new LoaiThietBiDTO
            {
                MaLoai = Convert.ToInt32(r["MaLoai"]),
                TenLoai = Convert.ToString(r["TenLoai"])
            };
        }
    }
}
