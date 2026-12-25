using System;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmMain : Form
    {
        public bool DangXuat { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            bool laQTV = PhienDangNhap.LaQTV;
            mnuQuanLyKTV.Visible = laQTV;
            mnuBaoCao.Visible = laQTV;
            HienThiNguoiDung();
        }

        private void HienThiNguoiDung()
        {
            NguoiDungDTO nd = PhienDangNhap.NguoiDung;
            lblNguoiDung.Text = "Người dùng: " + nd.HoTen + " (" + nd.VaiTro + ")";
        }

        private void MoForm(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }

            if (!PhienDangNhap.DaDangNhap)
                DongVaDangXuat();
            else
                HienThiNguoiDung();
        }

        private void DongVaDangXuat()
        {
            DangXuat = true;
            Close();
        }

        private void mnuThongTinTaiKhoan_Click(object sender, EventArgs e)
        {
            MoForm(new frmThongTinTaiKhoan());
        }

        private void mnuQuanLyKTV_Click(object sender, EventArgs e)
        {
            MoForm(new frmQuanLyKTV());
        }

        private void mnuPhongMay_Click(object sender, EventArgs e)
        {
            MoForm(new frmPhongMay());
        }

        private void mnuMayTinh_Click(object sender, EventArgs e)
        {
            MoForm(new frmMayTinh());
        }

        private void mnuThietBi_Click(object sender, EventArgs e)
        {
            MoForm(new frmThietBi());
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            MoForm(new frmDoiMatKhau(false));
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.KetThuc();
            DongVaDangXuat();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuBaoHong_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoHong());
        }

        private void mnuPhieuSuaChua_Click(object sender, EventArgs e)
        {
            MoForm(new frmPhieuSuaChua());
        }

        private void mnuTraCuu_Click(object sender, EventArgs e)
        {
            MoForm(new frmTraCuuQR());
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoCao(true));
        }

        private void mnuKiemKe_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoCao(false));
        }

        private void lblChaoMung_Click(object sender, EventArgs e)
        {

        }
    }
}
