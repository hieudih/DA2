using System;
using System.Windows.Forms;
using QLTB.BLL;

namespace QLTB.GUI
{
    internal static class XuLyLoi
    {
        public static bool HienThi(Exception ex)
        {
            if (ex is TaiKhoanBiKhoaException)
            {
                PhienDangNhap.KetThuc();
                MessageBox.Show(ex.Message, "Phiên đăng nhập kết thúc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            if (ex is NghiepVuException)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            MessageBox.Show("Đã xảy ra lỗi ngoài dự kiến:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
