using System;
using System.Windows.Forms;
using QLTB.BLL;

namespace QLTB.GUI
{
    public partial class frmDoiMatKhau : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        public frmDoiMatKhau() : this(false) { }

        public frmDoiMatKhau(bool batBuoc)
        {
            InitializeComponent();
            lblThongBao.Visible = batBuoc;
            if (batBuoc)
                lblThongBao.Text = "Bạn cần đổi mật khẩu trước khi sử dụng";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                taiKhoanBLL.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text);
                MessageBox.Show("Thay đổi mật khẩu thành công", "Đổi mật khẩu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                if (XuLyLoi.HienThi(ex))
                    DialogResult = DialogResult.Abort;
            }
        }
    }
}
