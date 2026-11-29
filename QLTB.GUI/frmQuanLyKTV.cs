using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmQuanLyKTV : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        public frmQuanLyKTV()
        {
            InitializeComponent();
            dgvKTV.AutoGenerateColumns = false;
        }

        private void frmQuanLyKTV_Load(object sender, EventArgs e)
        {
            TaiDanhSach(null);
        }

        private void TaiDanhSach(string tenDangNhapChon)
        {
            try
            {
                List<NguoiDungDTO> ds = taiKhoanBLL.LayDanhSachKTV();
                dgvKTV.DataSource = null;
                dgvKTV.DataSource = ds;

                foreach (DataGridViewRow row in dgvKTV.Rows)
                {
                    NguoiDungDTO nd = (NguoiDungDTO)row.DataBoundItem;
                    if (nd.TenDangNhap == tenDangNhapChon)
                    {
                        dgvKTV.CurrentCell = row.Cells[0];
                        break;
                    }
                }
                CapNhatNut();
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private NguoiDungDTO KtvDangChon()
        {
            if (dgvKTV.CurrentRow == null)
                return null;
            return dgvKTV.CurrentRow.DataBoundItem as NguoiDungDTO;
        }

        private void CapNhatNut()
        {
            NguoiDungDTO nd = KtvDangChon();
            btnKhoa.Enabled = nd != null && nd.TrangThai == HangSo.TaiKhoanHoatDong;
            btnMoKhoa.Enabled = nd != null && nd.TrangThai == HangSo.TaiKhoanKhoa;
            btnDatLaiMatKhau.Enabled = nd != null;
            btnXoa.Enabled = nd != null;
        }

        private void XuLyLoiVaDong(Exception ex)
        {
            if (XuLyLoi.HienThi(ex))
                BeginInvoke(new MethodInvoker(Close));
        }

        private void dgvKTV_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void dgvKTV_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            NguoiDungDTO nd = dgvKTV.Rows[e.RowIndex].DataBoundItem as NguoiDungDTO;
            if (nd != null && nd.TrangThai == HangSo.TaiKhoanKhoa)
                e.CellStyle.ForeColor = Color.Gray;
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = txtTenDangNhapMoi.Text.Trim();
                string matKhauTam = taiKhoanBLL.TaoKTV(txtHoTenMoi.Text, txtTenDangNhapMoi.Text);
                HienMatKhauTam("Đã tạo tài khoản " + tenDangNhap + ".", matKhauTam);
                txtHoTenMoi.Clear();
                txtTenDangNhapMoi.Clear();
                TaiDanhSach(tenDangNhap);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = KtvDangChon();
            if (nd == null)
                return;
            if (MessageBox.Show("Bạn có chắc chắn muốn khóa tài khoản " + nd.TenDangNhap + " không?", "Khóa tài khoản",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                taiKhoanBLL.KhoaTaiKhoan(nd.MaND);
                TaiDanhSach(nd.TenDangNhap);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = KtvDangChon();
            if (nd == null)
                return;

            try
            {
                taiKhoanBLL.MoKhoaTaiKhoan(nd.MaND);
                TaiDanhSach(nd.TenDangNhap);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = KtvDangChon();
            if (nd == null)
                return;
            if (MessageBox.Show("Đặt lại mật khẩu cho tài khoản " + nd.TenDangNhap + "?\nMật khẩu hiện tại của tài khoản này sẽ không dùng được nữa.",
                    "Đặt lại mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string matKhauTam = taiKhoanBLL.DatLaiMatKhau(nd.MaND);
                HienMatKhauTam("Đã đặt lại mật khẩu cho tài khoản " + nd.TenDangNhap + ".", matKhauTam);
                TaiDanhSach(nd.TenDangNhap);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = KtvDangChon();
            if (nd == null)
                return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản " + nd.TenDangNhap + " không?", "Xóa tài khoản",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                taiKhoanBLL.XoaTaiKhoan(nd.MaND);
                MessageBox.Show("Đã xóa tài khoản " + nd.TenDangNhap + ".", "Xóa tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach(null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void HienMatKhauTam(string tieuDe, string matKhauTam)
        {
            MessageBox.Show(
                tieuDe + "\n\nMật khẩu tạm: " + matKhauTam +
                "\n\nMật khẩu này chỉ hiện một lần. Hãy ghi lại và gửi cho kỹ thuật viên; " +
                "kỹ thuật viên phải đổi mật khẩu ở lần đăng nhập tiếp theo.",
                "Mật khẩu tạm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
