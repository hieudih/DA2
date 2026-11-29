using System.Collections.Generic;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class TaiKhoanBLL
    {
        private readonly NguoiDungDAL dal = new NguoiDungDAL();

        public NguoiDungDTO DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = KiemTraHopLe.ChuanHoa(tenDangNhap);
            if (tenDangNhap.Length == 0 || string.IsNullOrEmpty(matKhau))
                throw new NghiepVuException("Vui lòng nhập tên đăng nhập và mật khẩu");

            string matKhauBam = MatKhauHelper.Bam(matKhau);
            NguoiDungDTO nd = dal.LayTheoTenDangNhap(tenDangNhap);

            if (nd == null || !MatKhauHelper.SoSanhChuoiBam(matKhauBam, nd.MatKhau))
                throw new NghiepVuException("Tên đăng nhập hoặc mật khẩu không đúng");

            if (nd.TrangThai != HangSo.TaiKhoanHoatDong)
                throw new TaiKhoanBiKhoaException();

            PhienDangNhap.BatDau(nd);
            return nd;
        }

        public void DoiMatKhau(string matKhauCu, string matKhauMoi, string nhapLai)
        {
            PhienDangNhap.KiemTra();

            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(nhapLai))
                throw new NghiepVuException("Vui lòng nhập đủ mật khẩu cũ, mật khẩu mới và nhập lại mật khẩu mới");

            NguoiDungDTO nd = dal.LayTheoMa(PhienDangNhap.NguoiDung.MaND);
            if (!MatKhauHelper.Khop(matKhauCu, nd.MatKhau))
                throw new NghiepVuException("Mật khẩu cũ không chính xác");
            if (!KiemTraHopLe.DoDaiMatKhauHopLe(matKhauMoi))
                throw new NghiepVuException("Mật khẩu mới phải từ 8–12 ký tự");
            if (matKhauMoi == matKhauCu)
                throw new NghiepVuException("Mật khẩu mới phải khác mật khẩu cũ");
            if (nhapLai != matKhauMoi)
                throw new NghiepVuException("Mật khẩu nhập lại phải trùng mật khẩu mới");

            dal.CapNhatMatKhau(nd.MaND, MatKhauHelper.Bam(matKhauMoi), false);
            PhienDangNhap.NguoiDung.PhaiDoiMatKhau = false;
        }

        public void CapNhatHoTen(string hoTen)
        {
            PhienDangNhap.KiemTra();

            hoTen = KiemTraHopLe.ChuanHoaHoTen(hoTen);
            KiemTraHoTen(hoTen);

            dal.CapNhatHoTen(PhienDangNhap.NguoiDung.MaND, hoTen);
            PhienDangNhap.NguoiDung.HoTen = hoTen;
        }

        public List<NguoiDungDTO> LayDanhSachKTV()
        {
            PhienDangNhap.KiemTraQTV();
            return dal.LayDanhSachKTV();
        }

        public string TaoKTV(string hoTen, string tenDangNhap)
        {
            PhienDangNhap.KiemTraQTV();

            hoTen = KiemTraHopLe.ChuanHoaHoTen(hoTen);
            tenDangNhap = KiemTraHopLe.ChuanHoa(tenDangNhap);
            if (hoTen.Length == 0 || tenDangNhap.Length == 0)
                throw new NghiepVuException("Vui lòng nhập họ tên và tên đăng nhập");

            KiemTraHoTen(hoTen);
            if (!KiemTraHopLe.TenDangNhapHopLe(tenDangNhap))
                throw new NghiepVuException("Tên đăng nhập dài 4–30 ký tự, chỉ gồm chữ không dấu, chữ số, dấu chấm và gạch dưới");
            if (dal.TonTaiTenDangNhap(tenDangNhap))
                throw new NghiepVuException("Tên đăng nhập này đã tồn tại, hãy dùng tên khác");

            string matKhauTam = MatKhauHelper.SinhMatKhauTam();
            dal.ThemKTV(tenDangNhap, MatKhauHelper.Bam(matKhauTam), hoTen);
            return matKhauTam;
        }

        public void KhoaTaiKhoan(int maND)
        {
            DoiTrangThai(maND, HangSo.TaiKhoanKhoa);
        }

        public void MoKhoaTaiKhoan(int maND)
        {
            DoiTrangThai(maND, HangSo.TaiKhoanHoatDong);
        }

        public string DatLaiMatKhau(int maND)
        {
            PhienDangNhap.KiemTraQTV();
            LayKTV(maND);

            string matKhauTam = MatKhauHelper.SinhMatKhauTam();
            dal.CapNhatMatKhau(maND, MatKhauHelper.Bam(matKhauTam), true);
            return matKhauTam;
        }

        public void XoaTaiKhoan(int maND)
        {
            PhienDangNhap.KiemTraQTV();
            LayKTV(maND);
            if (dal.DemThamChieu(maND) > 0 || !dal.XoaKTV(maND))
                throw new NghiepVuException("Tài khoản đã có lịch sử nên không thể xóa, hãy khóa tài khoản");
        }

        private void DoiTrangThai(int maND, string trangThai)
        {
            PhienDangNhap.KiemTraQTV();
            LayKTV(maND);
            dal.CapNhatTrangThai(maND, trangThai);
        }

        private NguoiDungDTO LayKTV(int maND)
        {
            NguoiDungDTO nd = dal.LayTheoMa(maND);
            if (nd == null)
                throw new NghiepVuException("Không tìm thấy tài khoản");
            if (nd.VaiTro != HangSo.VaiTroKTV)
                throw new NghiepVuException("Chỉ thao tác được trên tài khoản kỹ thuật viên");
            return nd;
        }

        private static void KiemTraHoTen(string hoTen)
        {
            if (!KiemTraHopLe.HoTenDungDoDai(hoTen))
                throw new NghiepVuException("Họ tên phải từ 2–50 ký tự");
            if (!KiemTraHopLe.HoTenChiChuCai(hoTen))
                throw new NghiepVuException("Họ tên chỉ được chứa chữ cái và dấu cách");
        }
    }
}
