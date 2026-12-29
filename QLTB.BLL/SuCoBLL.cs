using System.Collections.Generic;
using System.Data;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class SuCoBLL
    {
        private const string DuLieuDaThayDoi = "Dữ liệu thiết bị vừa được thay đổi ở nơi khác, hãy tải lại danh sách";
        private const string PhieuDaThayDoi = "Phiếu vừa được cập nhật ở nơi khác, hãy tải lại danh sách";

        private readonly PhieuBaoHongDAL phieuDAL = new PhieuBaoHongDAL();
        private readonly ThietBiDAL thietBiDAL = new ThietBiDAL();
        private readonly PhongMayDAL phongDAL = new PhongMayDAL();
        private readonly MayTinhDAL mayDAL = new MayTinhDAL();

        private static bool LaKTV
        {
            get { return PhienDangNhap.DaDangNhap && PhienDangNhap.NguoiDung.VaiTro == HangSo.VaiTroKTV; }
        }

        private static int MaNguoiDung
        {
            get { return PhienDangNhap.DaDangNhap ? PhienDangNhap.NguoiDung.MaND : 0; }
        }

        public List<ThietBiDTO> LayThietBiCoTheBaoHong(string maPhong, int? maMay, bool chiCapPhong)
        {
            maPhong = KiemTraHopLe.ChuanHoa(maPhong);
            if (maPhong.Length == 0)
                return new List<ThietBiDTO>();
            return thietBiDAL.LayCoTheBaoHong(maPhong, maMay, chiCapPhong);
        }

        public ThietBiDTO TimThietBiBaoHong(string ma)
        {
            if (KiemTraHopLe.ChuanHoa(ma).Length == 0)
                throw new NghiepVuException("Vui lòng nhập mã thiết bị");
            int? maTB = KiemTraHopLe.DocMaThietBi(ma);
            if (!maTB.HasValue)
                throw new NghiepVuException("Không tìm thấy thiết bị");
            return KiemTraCoTheBaoHong(maTB.Value);
        }

        public int GhiNhanBaoHong(int maTB, string nguoiBao, string moTa)
        {
            PhienDangNhap.KiemTra();
            moTa = KiemTraHopLe.ChuanHoa(moTa);
            nguoiBao = KiemTraHopLe.ChuanHoa(nguoiBao);

            if (moTa.Length == 0)
                throw new NghiepVuException("Vui lòng nhập mô tả lỗi");
            if (moTa.Length > HangSo.DoDaiMoTaToiDa)
                throw new NghiepVuException("Mô tả lỗi tối đa " + HangSo.DoDaiMoTaToiDa + " ký tự");
            if (nguoiBao.Length > HangSo.DoDaiNguoiBaoToiDa)
                throw new NghiepVuException("Tên người báo tối đa " + HangSo.DoDaiNguoiBaoToiDa + " ký tự");

            KiemTraCoTheBaoHong(maTB);
            try
            {
                return phieuDAL.GhiNhan(maTB, nguoiBao.Length == 0 ? null : nguoiBao, moTa, MaNguoiDung);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(DuLieuDaThayDoi);
            }
        }

        public List<PhieuBaoHongDTO> TimPhieu(bool chiDangMo, string trangThai)
        {
            return phieuDAL.TimKiem(chiDangMo, trangThai);
        }

        public List<SuaChuaDTO> LayLanSua(int maPhieu)
        {
            return phieuDAL.LayLanSua(maPhieu);
        }

        public ThietBiDTO TraCuuThietBi(string ma)
        {
            PhienDangNhap.KiemTra();
            int? maTB = KiemTraHopLe.DocMaThietBi(ma);
            if (!maTB.HasValue)
                throw new NghiepVuException("Mã thiết bị không hợp lệ. Ví dụ: TB0006.");
            ThietBiDTO t = thietBiDAL.LayTheoMa(maTB.Value);
            if (t == null)
                throw new NghiepVuException("Không tìm thấy thiết bị đang quản lý.");
            return t;
        }

        public List<PhieuBaoHongDTO> LayPhieuCuaThietBi(int maTB)
        {
            return phieuDAL.LayTheoThietBi(maTB);
        }

        public List<SuaChuaDTO> LayLanSuaCuaThietBi(int maTB)
        {
            return phieuDAL.LayLanSuaTheoThietBi(maTB);
        }

        public bool CoTheNhan(PhieuBaoHongDTO p)
        {
            return LaKTV && p != null && p.TrangThaiXuLy == HangSo.PhieuChoXuLy;
        }

        public bool CoTheNhanLai(PhieuBaoHongDTO p)
        {
            return LaKTV && p != null && p.TrangThaiXuLy == HangSo.PhieuDangXuLy
                && p.KTVPhuTrachBiKhoa && p.MaKTVXuLy != MaNguoiDung;
        }

        public bool CoTheCapNhat(PhieuBaoHongDTO p)
        {
            return p != null && p.TrangThaiXuLy == HangSo.PhieuDangXuLy
                && p.CoLanSuaDangMo && p.MaKTVXuLy == MaNguoiDung;
        }

        public void NhanXuLy(int maPhieu)
        {
            PhienDangNhap.KiemTra();
            if (!LaKTV)
                throw new NghiepVuException("Chỉ kỹ thuật viên được nhận phiếu");

            PhieuBaoHongDTO p = LayPhieuTonTai(maPhieu);
            if (p.TrangThaiXuLy != HangSo.PhieuChoXuLy)
                throw new NghiepVuException("Chỉ nhận được phiếu đang chờ xử lý");

            try
            {
                phieuDAL.NhanXuLy(p.MaPhieu, p.MaTB, MaNguoiDung);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(PhieuDaThayDoi);
            }
        }

        public void NhanLai(int maPhieu)
        {
            PhienDangNhap.KiemTra();
            if (!LaKTV)
                throw new NghiepVuException("Chỉ kỹ thuật viên được nhận phiếu");

            PhieuBaoHongDTO p = LayPhieuTonTai(maPhieu);
            if (p.TrangThaiXuLy != HangSo.PhieuDangXuLy || !p.CoLanSuaDangMo)
                throw new NghiepVuException("Chỉ nhận lại được phiếu đang xử lý");
            if (p.MaKTVXuLy == MaNguoiDung)
                throw new NghiepVuException("Bạn đang phụ trách phiếu này");
            if (!p.KTVPhuTrachBiKhoa)
                throw new NghiepVuException("Chỉ nhận lại được phiếu khi kỹ thuật viên phụ trách đã bị khóa");

            try
            {
                phieuDAL.NhanLai(p.MaPhieu, p.MaSCDangMo.Value, p.MaKTVXuLy.Value, MaNguoiDung,
                    HangSo.KetQuaChuyenGiao);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(PhieuDaThayDoi);
            }
        }

        public void CapNhatLanSua(int maPhieu, string noiDung, string ketQua, string trangThaiPhieuMoi)
        {
            PhienDangNhap.KiemTra();

            PhieuBaoHongDTO p = LayPhieuTonTai(maPhieu);
            if (p.TrangThaiXuLy != HangSo.PhieuDangXuLy || !p.CoLanSuaDangMo)
                throw new NghiepVuException("Chỉ cập nhật được phiếu đang xử lý");
            if (p.MaKTVXuLy != MaNguoiDung)
                throw new NghiepVuException("Chỉ kỹ thuật viên phụ trách được cập nhật phiếu");

            noiDung = KiemTraHopLe.ChuanHoa(noiDung);
            ketQua = KiemTraHopLe.ChuanHoa(ketQua);
            if (noiDung.Length == 0 || ketQua.Length == 0)
                throw new NghiepVuException("Vui lòng nhập nội dung đã làm và kết quả");
            if (noiDung.Length > HangSo.DoDaiNoiDungSuaChuaToiDa)
                throw new NghiepVuException("Nội dung đã làm tối đa " + HangSo.DoDaiNoiDungSuaChuaToiDa + " ký tự");
            if (ketQua.Length > HangSo.DoDaiNoiDungSuaChuaToiDa)
                throw new NghiepVuException("Kết quả tối đa " + HangSo.DoDaiNoiDungSuaChuaToiDa + " ký tự");

            string phieuMoi;
            string thietBiMoi;
            if (trangThaiPhieuMoi == HangSo.PhieuDangXuLy)
            {
                phieuMoi = null;
                thietBiMoi = null;
            }
            else if (trangThaiPhieuMoi == HangSo.PhieuHoanThanh)
            {
                phieuMoi = HangSo.PhieuHoanThanh;
                thietBiMoi = HangSo.ThietBiTot;
            }
            else if (trangThaiPhieuMoi == HangSo.PhieuKhongSuaDuoc)
            {
                phieuMoi = HangSo.PhieuKhongSuaDuoc;
                thietBiMoi = HangSo.ThietBiHong;
            }
            else
            {
                throw new NghiepVuException("Vui lòng chọn kết quả của lần sửa");
            }

            try
            {
                phieuDAL.CapNhatLanSua(p.MaPhieu, p.MaTB, p.MaSCDangMo.Value, MaNguoiDung, noiDung, ketQua,
                    phieuMoi, thietBiMoi);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(PhieuDaThayDoi);
            }
        }

        private PhieuBaoHongDTO LayPhieuTonTai(int maPhieu)
        {
            PhieuBaoHongDTO p = phieuDAL.LayTheoMa(maPhieu);
            if (p == null)
                throw new NghiepVuException("Không tìm thấy phiếu");
            return p;
        }

        private ThietBiDTO KiemTraCoTheBaoHong(int maTB)
        {
            ThietBiDTO t = thietBiDAL.LayTheoMa(maTB);
            if (t == null)
                throw new NghiepVuException("Không tìm thấy thiết bị");
            if (thietBiDAL.DemPhieuDangMo(maTB) > 0)
                throw new NghiepVuException("Thiết bị " + t.MaHienThi + " đang có phiếu báo hỏng chưa xử lý xong");
            if (t.TrangThai != HangSo.ThietBiTot)
                throw new NghiepVuException("Thiết bị " + t.MaHienThi + " đang ở trạng thái " + t.TrangThai
                    + ", chỉ ghi nhận báo hỏng được thiết bị Tốt");

            PhongMayDTO phong = phongDAL.LayTheoMa(t.MaPhong);
            if (phong == null || phong.TrangThai == HangSo.PhongNgungSuDung)
                throw new NghiepVuException("Phòng đã ngừng sử dụng");
            if (t.MaMay.HasValue)
            {
                MayTinhDTO may = mayDAL.LayTheoMa(t.MaMay.Value);
                if (may == null || may.TrangThai != HangSo.MayDangSuDung)
                    throw new NghiepVuException("Máy đã ngừng sử dụng");
            }
            return t;
        }
    }
}
