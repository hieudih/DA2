using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using QLTB.DAL;
using QLTB.DTO;

namespace QLTB.BLL
{
    public class ThietBiBLL
    {
        private const string DuLieuDaThayDoi = "Dữ liệu thiết bị vừa được thay đổi ở nơi khác, hãy tải lại danh sách";
        private const string DangSuaChiVeCapPhong = "Thiết bị đang sửa chỉ chuyển được về cấp phòng";

        private static readonly Regex MauMaThietBi = new Regex(@"^(?:TB)?(\d{1,9})$", RegexOptions.IgnoreCase);

        private readonly ThietBiDAL dal = new ThietBiDAL();
        private readonly LoaiThietBiDAL loaiDAL = new LoaiThietBiDAL();
        private readonly PhongMayDAL phongDAL = new PhongMayDAL();
        private readonly MayTinhDAL mayDAL = new MayTinhDAL();

        public static readonly string[] DanhSachTrangThai =
        {
            HangSo.ThietBiTot,
            HangSo.ThietBiHong,
            HangSo.ThietBiDangSua
        };

        public List<ThietBiDTO> KiemKe(string maPhong)
        {
            PhienDangNhap.KiemTraQTV();
            return TimKiem("", null, maPhong, null, false, null);
        }

        public List<LoaiThietBiDTO> LayLoai()
        {
            return loaiDAL.LayTatCa();
        }

        public List<ThietBiDTO> TimKiem(string tuKhoa, int? maLoai, string maPhong, int? maMay, bool chiCapPhong, string trangThai)
        {
            tuKhoa = KiemTraHopLe.ChuanHoa(tuKhoa);
            int? maTB = null;
            Match khop = MauMaThietBi.Match(tuKhoa);
            int so;
            if (khop.Success && int.TryParse(khop.Groups[1].Value, out so))
                maTB = so;
            return dal.TimKiem(tuKhoa, maTB, maLoai, maPhong, maMay, chiCapPhong, trangThai);
        }

        public List<ThietBiDTO> LayTheoMay(int maMay)
        {
            return dal.LayTheoMay(maMay);
        }

        public List<ThietBiDTO> LayTheoViTri(string maPhong, int? maMay)
        {
            return dal.LayTheoViTri(maPhong, maMay);
        }

        public ThietBiDTO LayThietBiCungLoai(int? maMay, int maLoai)
        {
            return maMay.HasValue ? dal.LayCungLoaiTrenMay(maMay.Value, maLoai) : null;
        }

        public List<LichSuTrangThaiDTO> LayLichSuTrangThai(int maTB)
        {
            return dal.LayLichSuTrangThai(maTB);
        }

        public List<LichSuDieuChuyenDTO> LayLichSuDieuChuyen(int maTB)
        {
            return dal.LayLichSuDieuChuyen(maTB);
        }

        public int Them(ThietBiDTO t)
        {
            PhienDangNhap.KiemTraQTV();
            t.TenTB = KiemTraHopLe.ChuanHoa(t.TenTB);
            t.MaPhong = KiemTraHopLe.ChuanHoa(t.MaPhong);

            if (t.TenTB.Length == 0 || t.MaLoai <= 0 || t.MaPhong.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin thiết bị");
            KiemTraNgayNhap(t.NgayNhap);

            LoaiThietBiDTO loai = loaiDAL.LayTheoMa(t.MaLoai);
            if (loai == null)
                throw new NghiepVuException("Loại thiết bị không hợp lệ");
            bool laThungMay = loai.TenLoai == HangSo.LoaiThungMay;
            if (laThungMay && !t.MaMay.HasValue)
                throw new NghiepVuException("Thùng máy phải gắn với một máy");

            if (t.MaMay.HasValue)
            {
                MayTinhDTO may = mayDAL.LayTheoMa(t.MaMay.Value);
                if (may == null)
                    throw new NghiepVuException("Không tìm thấy máy");
                if (may.TrangThai != HangSo.MayDangSuDung)
                    throw new NghiepVuException("Máy đã ngừng sử dụng");
                t.MaPhong = may.MaPhong;
            }

            PhongMayDTO phong = phongDAL.LayTheoMa(t.MaPhong);
            if (phong == null)
                throw new NghiepVuException("Không tìm thấy phòng " + t.MaPhong);
            if (phong.TrangThai == HangSo.PhongNgungSuDung)
                throw new NghiepVuException("Phòng đã ngừng sử dụng");

            if (t.MaMay.HasValue && dal.LayCungLoaiTrenMay(t.MaMay.Value, t.MaLoai) != null)
                throw new NghiepVuException("Máy này đã có " + TenLoaiThuong(loai.TenLoai));

            t.NgayNhap = t.NgayNhap.Date;
            t.TrangThai = HangSo.ThietBiTot;
            try
            {
                return dal.Them(t, PhienDangNhap.NguoiDung.MaND);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException("Máy này đã có " + TenLoaiThuong(loai.TenLoai));
            }
        }

        public void Sua(int maTB, string tenTB, DateTime ngayNhap)
        {
            PhienDangNhap.KiemTraQTV();
            tenTB = KiemTraHopLe.ChuanHoa(tenTB);

            if (tenTB.Length == 0)
                throw new NghiepVuException("Vui lòng nhập đầy đủ thông tin thiết bị");
            KiemTraNgayNhap(ngayNhap);
            if (dal.LayTheoMa(maTB) == null)
                throw new NghiepVuException("Không tìm thấy thiết bị");

            try
            {
                dal.Sua(maTB, tenTB, ngayNhap.Date);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(DuLieuDaThayDoi);
            }
        }

        public bool Xoa(int maTB)
        {
            PhienDangNhap.KiemTraQTV();

            if (dal.LayTheoMa(maTB) == null)
                throw new NghiepVuException("Không tìm thấy thiết bị");
            if (dal.DemPhieuDangMo(maTB) > 0)
                throw new NghiepVuException("Thiết bị đang có phiếu báo hỏng chưa xử lý xong, chưa thể xóa");

            try
            {
                if (dal.DemPhieu(maTB) > 0)
                {
                    dal.XoaMem(maTB, PhienDangNhap.NguoiDung.MaND);
                    return true;
                }
                dal.XoaHan(maTB);
                return false;
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(DuLieuDaThayDoi);
            }
        }

        public ThietBiDTO KiemTraChuyen(int maTB)
        {
            PhienDangNhap.KiemTra();
            ThietBiDTO t = dal.LayTheoMa(maTB);
            if (t == null)
                throw new NghiepVuException("Không tìm thấy thiết bị");
            if (t.TenLoai == HangSo.LoaiThungMay)
                throw new NghiepVuException("Thùng máy không chuyển được");
            if (t.TrangThai == HangSo.ThietBiDangSua && !t.MaMay.HasValue)
                throw new NghiepVuException(DangSuaChiVeCapPhong);
            return t;
        }

        public ThietBiDTO Chuyen(int maTB, int? maMayMoi)
        {
            PhienDangNhap.KiemTra();

            ThietBiDTO t = dal.LayTheoMa(maTB);
            if (t == null)
                throw new NghiepVuException("Không tìm thấy thiết bị");
            if (t.TenLoai == HangSo.LoaiThungMay)
                throw new NghiepVuException("Thùng máy không chuyển được");
            if (t.MaMay == maMayMoi)
                throw new NghiepVuException("Thiết bị đã ở vị trí này");
            if (t.TrangThai == HangSo.ThietBiDangSua && maMayMoi.HasValue)
                throw new NghiepVuException(DangSuaChiVeCapPhong);

            ThietBiDTO doi = null;
            if (maMayMoi.HasValue)
            {
                MayTinhDTO may = mayDAL.LayTheoMa(maMayMoi.Value);
                if (may == null)
                    throw new NghiepVuException("Không tìm thấy máy");
                if (may.MaPhong != t.MaPhong)
                    throw new NghiepVuException("Chỉ chuyển được thiết bị trong cùng phòng");
                if (may.TrangThai != HangSo.MayDangSuDung)
                    throw new NghiepVuException("Máy đã ngừng sử dụng");

                doi = dal.LayCungLoaiTrenMay(maMayMoi.Value, t.MaLoai);
                if (doi != null && doi.TrangThai == HangSo.ThietBiDangSua && t.MaMay.HasValue)
                    throw new NghiepVuException("Máy đích có " + TenLoaiThuong(t.TenLoai)
                        + " đang sửa, chỉ hoán đổi được với thiết bị ở cấp phòng");
            }

            int maND = PhienDangNhap.NguoiDung.MaND;
            try
            {
                if (doi == null)
                    dal.Chuyen(maTB, t.MaMay, maMayMoi, maND);
                else
                    dal.HoanDoi(maTB, t.MaMay, doi.MaTB, doi.MaMay, maND);
            }
            catch (DBConcurrencyException)
            {
                throw new NghiepVuException(DuLieuDaThayDoi);
            }
            return doi;
        }

        private static string TenLoaiThuong(string tenLoai)
        {
            return tenLoai.ToLowerInvariant();
        }

        private static void KiemTraNgayNhap(DateTime ngayNhap)
        {
            if (ngayNhap.Date > DateTime.Today)
                throw new NghiepVuException("Ngày nhập không hợp lệ");
        }
    }
}
