using System.Collections.Generic;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class PhongMayBLL
    {
        private readonly PhongMayDAL dal = new PhongMayDAL();

        public static readonly string[] DanhSachTrangThai =
        {
            HangSo.PhongDangSuDung,
            HangSo.PhongTamNgung,
            HangSo.PhongNgungSuDung
        };

        public List<PhongMayDTO> TimKiem(string tuKhoa, string trangThai)
        {
            return dal.TimKiem(KiemTraHopLe.ChuanHoa(tuKhoa), trangThai);
        }

        public void Them(PhongMayDTO p)
        {
            PhienDangNhap.KiemTraQTV();
            ChuanHoa(p);

            if (p.MaPhong.Length == 0 || p.TenPhong.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin phòng");
            if (!KiemTraHopLe.MaPhongHopLe(p.MaPhong))
                throw new NghiepVuException("Mã phòng dài 2–5 ký tự, chỉ gồm chữ không dấu, chữ số và gạch ngang");
            KiemTraSoMayVaTrangThai(p);
            if (dal.TonTai(p.MaPhong))
                throw new NghiepVuException("Mã phòng này đã tồn tại");
            if (p.TrangThai != HangSo.PhongNgungSuDung && dal.DemPhongChuaNgung() >= HangSo.SoPhongToiDa)
                throw new NghiepVuException("Đã đạt tối đa " + HangSo.SoPhongToiDa + " phòng");

            dal.Them(p);
        }

        public void Sua(PhongMayDTO p)
        {
            PhienDangNhap.KiemTraQTV();
            ChuanHoa(p);

            if (p.TenPhong.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin phòng");
            KiemTraSoMayVaTrangThai(p);

            PhongMayDTO cu = dal.LayTheoMa(p.MaPhong);
            if (cu == null)
                throw new NghiepVuException("Không tìm thấy phòng " + p.MaPhong);

            int soMayDangDung = dal.DemMayDangDung(p.MaPhong);
            if (p.SoMayToiDa < soMayDangDung)
                throw new NghiepVuException("Số máy tối đa không được nhỏ hơn số máy hiện có");

            bool chuyenSangNgung = p.TrangThai == HangSo.PhongNgungSuDung && cu.TrangThai != HangSo.PhongNgungSuDung;
            if (chuyenSangNgung && (soMayDangDung > 0 || dal.DemThietBiChuaXoa(p.MaPhong) > 0))
                throw new NghiepVuException("Phòng còn máy hoặc thiết bị đang dùng, chưa thể ngừng sử dụng");

            bool moLai = cu.TrangThai == HangSo.PhongNgungSuDung && p.TrangThai != HangSo.PhongNgungSuDung;
            if (moLai && dal.DemPhongChuaNgung() >= HangSo.SoPhongToiDa)
                throw new NghiepVuException("Đã đạt tối đa " + HangSo.SoPhongToiDa + " phòng");

            dal.Sua(p);
        }

        public void Xoa(string maPhong)
        {
            PhienDangNhap.KiemTraQTV();
            maPhong = KiemTraHopLe.ChuanHoa(maPhong).ToUpperInvariant();

            if (dal.DemMayDangDung(maPhong) > 0 || dal.DemThietBiChuaXoa(maPhong) > 0)
                throw new NghiepVuException("Chỉ được xóa phòng trống");
            if (dal.DemMay(maPhong) > 0 || dal.DemThietBi(maPhong) > 0)
            {
                PhongMayDTO p = dal.LayTheoMa(maPhong);
                if (p != null && p.TrangThai == HangSo.PhongNgungSuDung)
                    throw new NghiepVuException("Phòng đã có lịch sử nên không thể xóa");
                throw new NghiepVuException("Phòng đã có lịch sử, hãy chuyển sang Ngừng sử dụng");
            }

            dal.Xoa(maPhong);
        }

        private static void ChuanHoa(PhongMayDTO p)
        {
            p.MaPhong = KiemTraHopLe.ChuanHoa(p.MaPhong).ToUpperInvariant();
            p.TenPhong = KiemTraHopLe.ChuanHoa(p.TenPhong);
        }

        private static void KiemTraSoMayVaTrangThai(PhongMayDTO p)
        {
            if (p.SoMayToiDa <= 0)
                throw new NghiepVuException("Số máy tối đa phải lớn hơn 0");
            if (System.Array.IndexOf(DanhSachTrangThai, p.TrangThai) < 0)
                throw new NghiepVuException("Trạng thái phòng không hợp lệ");
        }
    }
}
