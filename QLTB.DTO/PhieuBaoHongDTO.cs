using System;

namespace QLTB.DTO
{
    public class PhieuBaoHongDTO
    {
        public int MaPhieu { get; set; }
        public int MaTB { get; set; }
        public DateTime NgayBao { get; set; }
        public string NguoiBao { get; set; }
        public string MoTa { get; set; }
        public int MaND_GhiNhan { get; set; }
        public string TrangThaiXuLy { get; set; }

        public string TenTB { get; set; }
        public string TenLoai { get; set; }
        public string MaPhong { get; set; }
        public int? SoMay { get; set; }
        public string TrangThaiThietBi { get; set; }
        public bool ThietBiDaXoa { get; set; }
        public string TenNguoiGhiNhan { get; set; }

        public int? MaSCDangMo { get; set; }
        public int? MaKTVXuLy { get; set; }
        public string TenKTVXuLy { get; set; }
        public string TrangThaiKTVXuLy { get; set; }

        public bool CoLanSuaDangMo
        {
            get { return MaSCDangMo.HasValue; }
        }

        public bool KTVPhuTrachBiKhoa
        {
            get { return CoLanSuaDangMo && TrangThaiKTVXuLy != HangSo.TaiKhoanHoatDong; }
        }

        public string ViTri
        {
            get { return SoMay.HasValue ? "Máy " + SoMay.Value : ThietBiDTO.CapPhong; }
        }

        public string ThietBiHienThi
        {
            get { return ThietBiDTO.DinhDangMa(MaTB) + " - " + TenTB + (ThietBiDaXoa ? " (đã xóa)" : ""); }
        }
    }
}
