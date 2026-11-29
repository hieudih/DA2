using System;
using System.Windows.Forms;
using QLTB.BLL;

namespace QLTB.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (frmDangNhap dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK)
                        return;
                }

                if (PhienDangNhap.NguoiDung.PhaiDoiMatKhau)
                {
                    using (frmDoiMatKhau doiMatKhau = new frmDoiMatKhau(true))
                    {
                        if (doiMatKhau.ShowDialog() != DialogResult.OK)
                        {
                            PhienDangNhap.KetThuc();
                            continue;
                        }
                    }
                }

                using (frmMain main = new frmMain())
                {
                    main.ShowDialog();
                    if (!main.DangXuat)
                        return;
                }
            }
        }
    }
}
