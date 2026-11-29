using System;
using System.Windows.Forms;
using QLTB.BLL;

namespace QLTB.GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            bool thieuTen = txtTenDangNhap.Text.Trim().Length == 0;
            bool thieuMatKhau = txtMatKhau.Text.Length == 0;
            if (thieuTen)
                errorProvider.SetError(txtTenDangNhap, "Vui lòng nhập tên đăng nhập");
            if (thieuMatKhau)
                errorProvider.SetError(txtMatKhau, "Vui lòng nhập mật khẩu");
            if (thieuTen || thieuMatKhau)
            {
                if (thieuTen) txtTenDangNhap.Focus(); else txtMatKhau.Focus();
                return;
            }

            try
            {
                taiKhoanBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;
            }
            catch (NghiepVuException ex)
            {
                MessageBox.Show(ex.Message, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
            catch (Exception ex)
            {
                XuLyLoi.HienThi(ex);
            }
        }
    }
}
