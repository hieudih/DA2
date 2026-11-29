using System;

namespace QLTB.DTO
{
    public class ThietBiDTO
    {
        public const string CapPhong = "Cấp phòng";

        public int MaTB { get; set; }
        public string TenTB { get; set; }
        public int MaLoai { get; set; }
        public string MaPhong { get; set; }
        public int? MaMay { get; set; }
        public DateTime NgayNhap { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayXoa { get; set; }
        public int? MaND_Xoa { get; set; }

        public string TenLoai { get; set; }
        public int? SoMay { get; set; }

        public string MaHienThi
        {
            get { return DinhDangMa(MaTB); }
        }

        public string ViTri
        {
            get { return SoMay.HasValue ? "Máy " + SoMay.Value : CapPhong; }
        }

        public static string DinhDangMa(int maTB)
        {
            return "TB" + maTB.ToString("D4");
        }

        public override string ToString()
        {
            return MaHienThi + " - " + TenTB + " (" + TrangThai + ")";
        }
    }
}
