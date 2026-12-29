using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmMain : Form
    {
        private static readonly Color MauTot = Color.Teal;
        private static readonly Color MauHong = Color.Firebrick;
        private static readonly Color MauDangSua = Color.DarkOrange;

        private readonly SuCoBLL suCoBLL = new SuCoBLL();
        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();

        public bool DangXuat { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            dgvPhieu.AutoGenerateColumns = false;
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            bool laQTV = PhienDangNhap.LaQTV;
            mnuQuanLyKTV.Visible = laQTV;
            mnuBaoCao.Visible = laQTV;
            btnThongKe.Visible = laQTV;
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
            {
                DongVaDangXuat();
                return;
            }
            HienThiNguoiDung();
            NapTongQuan();
        }

        private void NapTongQuan()
        {
            try
            {
                List<PhieuBaoHongDTO> phieu = suCoBLL.TimPhieu(true, null);
                if (PhienDangNhap.LaQTV)
                    HienThiSoLieuThietBi(thietBiBLL.KiemKe(null));
                else
                    HienThiSoLieuCongViec(phieu);

                lblPhieuDangMo.Text = phieu.Count == 0
                    ? "Không có phiếu báo hỏng nào đang mở"
                    : "Phiếu báo hỏng đang mở (" + phieu.Count + ")";
                dgvPhieu.DataSource = phieu;
                dgvPhieu.ClearSelection();
            }
            catch (Exception ex)
            {
                if (XuLyLoi.HienThi(ex))
                    BeginInvoke(new MethodInvoker(DongVaDangXuat));
            }
        }

        private void HienThiSoLieuThietBi(List<ThietBiDTO> thietBi)
        {
            DatThe(lblTenThe1, lblSoThe1, "Tổng thiết bị", thietBi.Count, Color.SteelBlue);
            DatThe(lblTenThe2, lblSoThe2, "Tốt", thietBi.Count(t => t.TrangThai == HangSo.ThietBiTot), MauTot);
            DatThe(lblTenThe3, lblSoThe3, "Hỏng", thietBi.Count(t => t.TrangThai == HangSo.ThietBiHong), MauHong);
            DatThe(lblTenThe4, lblSoThe4, "Đang sửa", thietBi.Count(t => t.TrangThai == HangSo.ThietBiDangSua), MauDangSua);
        }

        private void HienThiSoLieuCongViec(List<PhieuBaoHongDTO> phieu)
        {
            DatThe(lblTenThe1, lblSoThe1, "Phiếu đang mở", phieu.Count, Color.SteelBlue);
            DatThe(lblTenThe2, lblSoThe2, "Chờ xử lý", phieu.Count(suCoBLL.CoTheNhan), MauHong);
            DatThe(lblTenThe3, lblSoThe3, "Tôi đang sửa", phieu.Count(suCoBLL.CoTheCapNhat), MauDangSua);
            DatThe(lblTenThe4, lblSoThe4, "Cần nhận lại", phieu.Count(suCoBLL.CoTheNhanLai), MauHong);
        }

        private static void DatThe(Label ten, Label so, string tieuDe, int giaTri, Color mau)
        {
            ten.Text = tieuDe;
            so.Text = giaTri.ToString();
            so.ForeColor = mau;
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            NapTongQuan();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapTongQuan();
        }

        private void dgvPhieu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            PhieuBaoHongDTO p = (PhieuBaoHongDTO)dgvPhieu.Rows[e.RowIndex].DataBoundItem;
            MoForm(new frmPhieuSuaChua(p.MaPhieu));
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
    }
}
