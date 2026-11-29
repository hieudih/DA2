using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public static class PhienDangNhap
    {
        public static NguoiDungDTO NguoiDung { get; private set; }

        public static bool DaDangNhap
        {
            get { return NguoiDung != null; }
        }

        public static bool LaQTV
        {
            get { return NguoiDung != null && NguoiDung.VaiTro == HangSo.VaiTroQTV; }
        }

        internal static void BatDau(NguoiDungDTO nd)
        {
            nd.MatKhau = null;
            NguoiDung = nd;
        }

        public static void KetThuc()
        {
            NguoiDung = null;
        }

        public static void KiemTra()
        {
            if (!DaDangNhap)
                throw new TaiKhoanBiKhoaException("Phiên đăng nhập đã kết thúc, vui lòng đăng nhập lại");

            string trangThai = new NguoiDungDAL().LayTrangThai(NguoiDung.MaND);
            if (trangThai == null)
            {
                KetThuc();
                throw new TaiKhoanBiKhoaException("Tài khoản không còn tồn tại");
            }
            if (trangThai != HangSo.TaiKhoanHoatDong)
            {
                KetThuc();
                throw new TaiKhoanBiKhoaException();
            }
        }

        public static void KiemTraQTV()
        {
            KiemTra();
            if (!LaQTV)
                throw new NghiepVuException("Bạn không có quyền thực hiện chức năng này");
        }
    }
}
