using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace QLTB.BLL
{
    public static class MatKhauHelper
    {
        public static string Bam(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bam = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau ?? ""));
                StringBuilder sb = new StringBuilder(64);
                foreach (byte b in bam)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public static bool Khop(string matKhauNhap, string chuoiBamTrongCSDL)
        {
            return SoSanhChuoiBam(Bam(matKhauNhap), chuoiBamTrongCSDL);
        }

        public static bool SoSanhChuoiBam(string bamA, string bamB)
        {
            if (bamA == null || bamB == null)
                return false;
            return string.Equals(bamA.Trim(), bamB.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private const string KyTu = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        private const int DoDaiMatKhauTam = 10;

        public static string SinhMatKhauTam()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                while (true)
                {
                    byte[] ngauNhien = new byte[DoDaiMatKhauTam];
                    rng.GetBytes(ngauNhien);

                    char[] kyTu = new char[DoDaiMatKhauTam];
                    for (int i = 0; i < DoDaiMatKhauTam; i++)
                        kyTu[i] = KyTu[ngauNhien[i] % KyTu.Length];

                    string matKhau = new string(kyTu);
                    if (matKhau.Any(char.IsUpper) && matKhau.Any(char.IsLower) && matKhau.Any(char.IsDigit))
                        return matKhau;
                }
            }
        }
    }
}
