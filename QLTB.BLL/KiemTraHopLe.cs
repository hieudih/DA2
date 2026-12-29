using System.Text;
using System.Text.RegularExpressions;
using QLTB.DTO;

namespace QLTB.BLL
{
    public static class KiemTraHopLe
    {
        public static string ChuanHoa(string giaTri)
        {
            return (giaTri ?? "").Trim();
        }

        public static string ChuanHoaHoTen(string hoTen)
        {
            return ChuanHoa(hoTen).Normalize(NormalizationForm.FormC);
        }

        private static readonly Regex MauHoTen = new Regex(@"^[\p{L}\p{M} ]+$");
        private static readonly Regex MauTenDangNhap = new Regex(@"^[A-Za-z0-9._]{4,30}$");
        private static readonly Regex MauMaPhong = new Regex(@"^[A-Za-z0-9-]{2,5}$");
        private static readonly Regex MauMaThietBi = new Regex(@"^(?:TB)?(\d{1,9})$", RegexOptions.IgnoreCase);

        public static int? DocMaThietBi(string ma)
        {
            Match khop = MauMaThietBi.Match(ChuanHoa(ma));
            int so;
            if (khop.Success && int.TryParse(khop.Groups[1].Value, out so))
                return so;
            return null;
        }

        public static bool HoTenDungDoDai(string hoTen)
        {
            return hoTen.Length >= 2 && hoTen.Length <= 50;
        }

        public static bool HoTenChiChuCai(string hoTen)
        {
            return MauHoTen.IsMatch(hoTen);
        }

        public static bool TenDangNhapHopLe(string tenDangNhap)
        {
            return MauTenDangNhap.IsMatch(tenDangNhap);
        }

        public static bool MaPhongHopLe(string maPhong)
        {
            return MauMaPhong.IsMatch(maPhong);
        }

        public static bool DoDaiMatKhauHopLe(string matKhau)
        {
            return matKhau != null
                && matKhau.Length >= HangSo.MatKhauToiThieu
                && matKhau.Length <= HangSo.MatKhauToiDa;
        }
    }
}
