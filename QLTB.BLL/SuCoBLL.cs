using System;
using System.Data;
using System.Data.SqlClient;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class SuCoBLL
    {
        private readonly SuCoDAL dal = new SuCoDAL();

        public DataTable DanhSach(int? maTB = null)
        {
            PhienDangNhap.KiemTra();
            return dal.DanhSach(maTB);
        }

        public DataTable LichSu(int? phieu, int? maTB)
        {
            PhienDangNhap.KiemTra();
            return dal.LichSu(phieu, maTB);
        }

        public ThietBiDTO TraCuu(string ma)
        {
            PhienDangNhap.KiemTra();
            string so = (ma ?? "").Trim();
            if (so.StartsWith("TB",StringComparison.OrdinalIgnoreCase)) so = so.Substring(2);
            int id;
            if (!int.TryParse(so,System.Globalization.NumberStyles.None,null,out id) || id<=0)
                throw new NghiepVuException("Mã thiết bị không hợp lệ. Ví dụ: TB0006.");
            return new ThietBiDAL().LayTheoMa(id) ?? throw new NghiepVuException("Không tìm thấy thiết bị đang quản lý.");
        }

        private static string VanBan(string s,int max,bool batBuoc)
        {
            s=(s ?? "").Trim();
            if ((batBuoc && s.Length==0) || s.Length>max)
                throw new NghiepVuException("Vui lòng nhập đủ nội dung, tối đa " + max + " ký tự mỗi trường.");
            return s.Length==0 ? null : s;
        }

        private static void Ghi(Action action)
        {
            try { action(); }
            catch (SqlException ex) when (ex.Number==51001) { throw new NghiepVuException(ex.Message); }
        }

        public int BaoHong(int tb,string nguoiBao,string moTa)
        {
            PhienDangNhap.KiemTra();
            int id=0;
            Ghi(() => id=dal.BaoHong(tb,PhienDangNhap.NguoiDung.MaND,VanBan(nguoiBao,50,false),VanBan(moTa,500,true)));
            return id;
        }

        private static int KiemTraKTV()
        {
            PhienDangNhap.KiemTra();
            if (PhienDangNhap.NguoiDung.VaiTro!=HangSo.VaiTroKTV)
                throw new NghiepVuException("Chỉ kỹ thuật viên được xử lý sửa chữa.");
            return PhienDangNhap.NguoiDung.MaND;
        }

        public void TiepNhan(int phieu)
        {
            int nd=KiemTraKTV();
            Ghi(() => dal.TiepNhan(phieu,nd));
        }

        public void GhiKetQua(int phieu,int lan,string noiDung,string ketQua,string trangThai)
        {
            int nd=KiemTraKTV();
            if (trangThai!=HangSo.PhieuHoanThanh && trangThai!=HangSo.PhieuKhongSuaDuoc && trangThai!=HangSo.PhieuDangXuLy)
                throw new NghiepVuException("Chọn kết quả xử lý hợp lệ.");
            Ghi(() => dal.GhiKetQua(phieu,lan,nd,VanBan(noiDung,500,true),VanBan(ketQua,500,true),trangThai));
        }
    }
}
