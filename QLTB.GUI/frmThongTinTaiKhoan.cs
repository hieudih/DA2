using System;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmThongTinTaiKhoan : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        public frmThongTinTaiKhoan()
        {
            InitializeComponent();
            NguoiDungDTO nd = PhienDangNhap.NguoiDung;
            txtTenDangNhap.Text = nd.TenDangNhap;
            txtVaiTro.Text = nd.VaiTro == HangSo.VaiTroQTV ? "Quản trị viên" : "Kỹ thuật viên";
            txtHoTen.Text = nd.HoTen;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                taiKhoanBLL.CapNhatHoTen(txtHoTen.Text);
                txtHoTen.Text = PhienDangNhap.NguoiDung.HoTen;
                MessageBox.Show("Cập nhật thông tin thành công", "Thông tin tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (XuLyLoi.HienThi(ex))
                    Close();
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (frmDoiMatKhau form = new frmDoiMatKhau(false))
            {
                form.ShowDialog(this);
            }

            if (!PhienDangNhap.DaDangNhap)
                Close();
        }
    }
}
