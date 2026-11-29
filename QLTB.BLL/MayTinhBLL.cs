using System;
using System.Collections.Generic;
using System.Globalization;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class MayTinhBLL
    {
        private readonly MayTinhDAL dal = new MayTinhDAL();
        private readonly PhongMayDAL phongDAL = new PhongMayDAL();

        public static readonly string[] DanhSachTrangThai =
        {
            HangSo.MayDangSuDung,
            HangSo.MayNgungSuDung
        };

        public List<MayTinhDTO> TimKiem(string maPhong, string soMay, string trangThai)
        {
            soMay = KiemTraHopLe.ChuanHoa(soMay);
            int? so = soMay.Length == 0 ? (int?)null : DocSoMay(soMay);
            return dal.TimKiem(maPhong, so, trangThai);
        }

        public int Them(string maPhong, string soMay, string cpu, string ram, string oCung, string heDieuHanh, string trangThai)
        {
            PhienDangNhap.KiemTraQTV();
            maPhong = KiemTraHopLe.ChuanHoa(maPhong);
            soMay = KiemTraHopLe.ChuanHoa(soMay);

            if (maPhong.Length == 0 || soMay.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin máy");

            MayTinhDTO m = new MayTinhDTO { MaPhong = maPhong, SoMay = DocSoMay(soMay), TrangThai = trangThai };
            GanCauHinh(m, cpu, ram, oCung, heDieuHanh);
            KiemTraTrangThai(m.TrangThai);

            PhongMayDTO phong = phongDAL.LayTheoMa(maPhong);
            if (phong == null)
                throw new NghiepVuException("Không tìm thấy phòng " + maPhong);
            if (phong.TrangThai == HangSo.PhongNgungSuDung)
                throw new NghiepVuException("Phòng đã ngừng sử dụng");

            KiemTraTrungSoMay(m);

            if (m.TrangThai == HangSo.MayDangSuDung && phongDAL.DemMayDangDung(maPhong) >= phong.SoMayToiDa)
                throw new NghiepVuException("Phòng đã đủ số máy tối đa");

            return dal.Them(m);
        }

        public void Sua(int maMay, string soMay, string cpu, string ram, string oCung, string heDieuHanh, string trangThai)
        {
            PhienDangNhap.KiemTraQTV();
            soMay = KiemTraHopLe.ChuanHoa(soMay);

            if (soMay.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin máy");
            int so = DocSoMay(soMay);
            KiemTraTrangThai(trangThai);

            MayTinhDTO cu = dal.LayTheoMa(maMay);
            if (cu == null)
                throw new NghiepVuException("Không tìm thấy máy");

            MayTinhDTO m = new MayTinhDTO { MaMay = maMay, MaPhong = cu.MaPhong, SoMay = so, TrangThai = trangThai };
            GanCauHinh(m, cpu, ram, oCung, heDieuHanh);

            if (m.SoMay != cu.SoMay)
                KiemTraTrungSoMay(m);

            bool chuyenSangNgung = cu.TrangThai == HangSo.MayDangSuDung && m.TrangThai == HangSo.MayNgungSuDung;
            if (chuyenSangNgung && dal.DemThietBiChuaXoa(maMay) > 0)
                throw new NghiepVuException("Máy còn thiết bị, hãy chuyển thiết bị đi hoặc xóa trước");

            bool moLai = cu.TrangThai == HangSo.MayNgungSuDung && m.TrangThai == HangSo.MayDangSuDung;
            if (moLai)
            {
                PhongMayDTO phong = phongDAL.LayTheoMa(cu.MaPhong);
                if (phong.TrangThai == HangSo.PhongNgungSuDung)
                    throw new NghiepVuException("Phòng đã ngừng sử dụng");
                if (phongDAL.DemMayDangDung(cu.MaPhong) >= phong.SoMayToiDa)
                    throw new NghiepVuException("Phòng đã đủ số máy tối đa");
            }

            dal.Sua(m);
        }

        public void Xoa(int maMay)
        {
            PhienDangNhap.KiemTraQTV();

            MayTinhDTO m = dal.LayTheoMa(maMay);
            if (m == null)
                throw new NghiepVuException("Không tìm thấy máy");
            if (dal.DemThietBiChuaXoa(maMay) > 0)
                throw new NghiepVuException("Chỉ được xóa máy trống");
            if (dal.DemThietBi(maMay) > 0 || dal.DemLichSuDieuChuyen(maMay) > 0)
            {
                if (m.TrangThai == HangSo.MayNgungSuDung)
                    throw new NghiepVuException("Máy đã có lịch sử nên không thể xóa");
                throw new NghiepVuException("Máy đã có lịch sử, hãy chuyển sang Ngừng sử dụng");
            }

            dal.Xoa(maMay);
        }

        private void KiemTraTrungSoMay(MayTinhDTO m)
        {
            MayTinhDTO trung = dal.LayTheoSoMay(m.MaPhong, m.SoMay);
            if (trung == null || trung.MaMay == m.MaMay)
                return;
            if (trung.TrangThai == HangSo.MayDangSuDung)
                throw new NghiepVuException("Số máy này đã tồn tại trong phòng");
            throw new NghiepVuException("Số máy này thuộc một máy đã ngừng sử dụng, hãy chuyển máy đó về Đang sử dụng");
        }

        private static int DocSoMay(string soMay)
        {
            int so;
            if (!int.TryParse(soMay, NumberStyles.None, CultureInfo.InvariantCulture, out so) || so <= 0)
                throw new NghiepVuException("Số máy phải là số nguyên lớn hơn 0");
            return so;
        }

        private static void KiemTraTrangThai(string trangThai)
        {
            if (Array.IndexOf(DanhSachTrangThai, trangThai) < 0)
                throw new NghiepVuException("Trạng thái máy không hợp lệ");
        }

        private static void GanCauHinh(MayTinhDTO m, string cpu, string ram, string oCung, string heDieuHanh)
        {
            m.CPU = RongThanhNull(cpu);
            m.RAM = RongThanhNull(ram);
            m.OCung = RongThanhNull(oCung);
            m.HeDieuHanh = RongThanhNull(heDieuHanh);
        }

        private static string RongThanhNull(string giaTri)
        {
            giaTri = KiemTraHopLe.ChuanHoa(giaTri);
            return giaTri.Length == 0 ? null : giaTri;
        }
    }
}
