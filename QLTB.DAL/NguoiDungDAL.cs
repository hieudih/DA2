using System;
using System.Collections.Generic;
using System.Data;
using QLTB.DTO;

namespace QLTB.DAL
{
    public class NguoiDungDAL
    {
        private const string CauChon =
            "SELECT MaND, TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai, PhaiDoiMatKhau FROM NguoiDung";

        public NguoiDungDTO LayTheoTenDangNhap(string tenDangNhap)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE TenDangNhap = @TenDangNhap",
                DbHelper.ThamSo("@TenDangNhap", tenDangNhap));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public NguoiDungDTO LayTheoMa(int maND)
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE MaND = @MaND",
                DbHelper.ThamSo("@MaND", maND));
            return dt.Rows.Count == 0 ? null : Doc(dt.Rows[0]);
        }

        public List<NguoiDungDTO> LayDanhSachKTV()
        {
            DataTable dt = DbHelper.ExecuteQuery(CauChon + " WHERE VaiTro = @VaiTro ORDER BY HoTen",
                DbHelper.ThamSo("@VaiTro", HangSo.VaiTroKTV));
            List<NguoiDungDTO> ds = new List<NguoiDungDTO>();
            foreach (DataRow r in dt.Rows)
                ds.Add(Doc(r));
            return ds;
        }

        public bool TonTaiTenDangNhap(string tenDangNhap)
        {
            object kq = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @TenDangNhap",
                DbHelper.ThamSo("@TenDangNhap", tenDangNhap));
            return Convert.ToInt32(kq) > 0;
        }

        public string LayTrangThai(int maND)
        {
            object kq = DbHelper.ExecuteScalar("SELECT TrangThai FROM NguoiDung WHERE MaND = @MaND",
                DbHelper.ThamSo("@MaND", maND));
            return (kq == null || kq == DBNull.Value) ? null : Convert.ToString(kq);
        }

        public int DemThamChieu(int maND)
        {
            object kq = DbHelper.ExecuteScalar(
                @"SELECT (SELECT COUNT(*) FROM PhieuBaoHong WHERE MaND_GhiNhan = @MaND)
                       + (SELECT COUNT(*) FROM SuaChua WHERE MaKTV = @MaND)
                       + (SELECT COUNT(*) FROM LichSuTrangThai WHERE MaND = @MaND)
                       + (SELECT COUNT(*) FROM LichSuDieuChuyen WHERE MaND = @MaND)
                       + (SELECT COUNT(*) FROM ThietBi WHERE MaND_Xoa = @MaND)",
                DbHelper.ThamSo("@MaND", maND));
            return Convert.ToInt32(kq);
        }

        public bool XoaKTV(int maND)
        {
            int soDong = DbHelper.ExecuteNonQuery(
                @"DELETE FROM NguoiDung
                  WHERE MaND = @MaND AND VaiTro = @VaiTro
                    AND NOT EXISTS (SELECT 1 FROM PhieuBaoHong WHERE MaND_GhiNhan = @MaND)
                    AND NOT EXISTS (SELECT 1 FROM SuaChua WHERE MaKTV = @MaND)
                    AND NOT EXISTS (SELECT 1 FROM LichSuTrangThai WHERE MaND = @MaND)
                    AND NOT EXISTS (SELECT 1 FROM LichSuDieuChuyen WHERE MaND = @MaND)
                    AND NOT EXISTS (SELECT 1 FROM ThietBi WHERE MaND_Xoa = @MaND)",
                DbHelper.ThamSo("@MaND", maND),
                DbHelper.ThamSo("@VaiTro", HangSo.VaiTroKTV));
            return soDong == 1;
        }

        public int ThemKTV(string tenDangNhap, string matKhauBam, string hoTen)
        {
            const string sql =
                @"INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai, PhaiDoiMatKhau)
                  VALUES (@TenDangNhap, @MatKhau, @HoTen, @VaiTro, @TrangThai, 1);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);";
            object kq = DbHelper.ExecuteScalar(sql,
                DbHelper.ThamSo("@TenDangNhap", tenDangNhap),
                DbHelper.ThamSo("@MatKhau", matKhauBam),
                DbHelper.ThamSo("@HoTen", hoTen),
                DbHelper.ThamSo("@VaiTro", HangSo.VaiTroKTV),
                DbHelper.ThamSo("@TrangThai", HangSo.TaiKhoanHoatDong));
            return Convert.ToInt32(kq);
        }

        public void CapNhatMatKhau(int maND, string matKhauBam, bool phaiDoiMatKhau)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE NguoiDung SET MatKhau = @MatKhau, PhaiDoiMatKhau = @PhaiDoi WHERE MaND = @MaND",
                DbHelper.ThamSo("@MatKhau", matKhauBam),
                DbHelper.ThamSo("@PhaiDoi", phaiDoiMatKhau),
                DbHelper.ThamSo("@MaND", maND));
        }

        public void CapNhatHoTen(int maND, string hoTen)
        {
            DbHelper.ExecuteNonQuery("UPDATE NguoiDung SET HoTen = @HoTen WHERE MaND = @MaND",
                DbHelper.ThamSo("@HoTen", hoTen),
                DbHelper.ThamSo("@MaND", maND));
        }

        public void CapNhatTrangThai(int maND, string trangThai)
        {
            DbHelper.ExecuteNonQuery("UPDATE NguoiDung SET TrangThai = @TrangThai WHERE MaND = @MaND",
                DbHelper.ThamSo("@TrangThai", trangThai),
                DbHelper.ThamSo("@MaND", maND));
        }

        private static NguoiDungDTO Doc(DataRow r)
        {
            return new NguoiDungDTO
            {
                MaND = Convert.ToInt32(r["MaND"]),
                TenDangNhap = Convert.ToString(r["TenDangNhap"]),
                MatKhau = Convert.ToString(r["MatKhau"]),
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = Convert.ToString(r["VaiTro"]),
                TrangThai = Convert.ToString(r["TrangThai"]),
                PhaiDoiMatKhau = Convert.ToBoolean(r["PhaiDoiMatKhau"])
            };
        }
    }
}
