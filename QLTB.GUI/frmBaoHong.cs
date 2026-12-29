using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmBaoHong : Form
    {
        private const string MucTatCaViTri = "(Tất cả vị trí)";
        private const string MucCapPhong = "(Cấp phòng / dự phòng)";

        private readonly SuCoBLL suCoBLL = new SuCoBLL();
        private readonly PhongMayBLL phongBLL = new PhongMayBLL();
        private readonly MayTinhBLL mayBLL = new MayTinhBLL();
        private bool dangNap;

        public frmBaoHong()
        {
            InitializeComponent();
            dgvThietBi.AutoGenerateColumns = false;
            txtNguoiBao.MaxLength = HangSo.DoDaiNguoiBaoToiDa;
            txtMoTa.MaxLength = HangSo.DoDaiMoTaToiDa;
            lblNguoiGhiNhan.Text = "Người ghi nhận: " + PhienDangNhap.NguoiDung.HoTen;
            CapNhatSoKyTu();
            HienThiThietBiChon();
        }

        private void frmBaoHong_Shown(object sender, EventArgs e)
        {
            try
            {
                dangNap = true;
                cboPhong.Items.Clear();
                foreach (PhongMayDTO p in phongBLL.TimKiem("", null))
                {
                    if (p.TrangThai != HangSo.PhongNgungSuDung)
                        cboPhong.Items.Add(p);
                }
                if (cboPhong.Items.Count > 0)
                    cboPhong.SelectedIndex = 0;
                NapViTri();
                dangNap = false;
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
                return;
            }
            TaiDanhSach(null);
            txtMaTB.Focus();
        }

        private void NapViTri()
        {
            PhongMayDTO phong = cboPhong.SelectedItem as PhongMayDTO;
            cboViTri.Items.Clear();
            cboViTri.Items.Add(MucTatCaViTri);
            cboViTri.Items.Add(MucCapPhong);
            if (phong != null)
            {
                foreach (MayTinhDTO m in mayBLL.TimKiem(phong.MaPhong, "", HangSo.MayDangSuDung))
                    cboViTri.Items.Add(m);
            }
            cboViTri.SelectedIndex = 0;
        }

        private void TaiDanhSach(int? maTBChon)
        {
            try
            {
                PhongMayDTO phong = cboPhong.SelectedItem as PhongMayDTO;
                MayTinhDTO may = cboViTri.SelectedItem as MayTinhDTO;
                bool chiCapPhong = MucCapPhong.Equals(cboViTri.SelectedItem);
                List<ThietBiDTO> ds = phong == null
                    ? new List<ThietBiDTO>()
                    : suCoBLL.LayThietBiCoTheBaoHong(phong.MaPhong, may == null ? (int?)null : may.MaMay, chiCapPhong);

                dangNap = true;
                dgvThietBi.DataSource = null;
                dgvThietBi.DataSource = ds;
                dgvThietBi.CurrentCell = null;
                dgvThietBi.ClearSelection();
                if (maTBChon.HasValue)
                {
                    foreach (DataGridViewRow row in dgvThietBi.Rows)
                    {
                        if (((ThietBiDTO)row.DataBoundItem).MaTB == maTBChon.Value)
                        {
                            dgvThietBi.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
                dangNap = false;

                lblSoLuong.Text = ds.Count + " thiết bị có thể ghi nhận báo hỏng";
                HienThiThietBiChon();
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
            }
        }

        private ThietBiDTO ThietBiDangChon()
        {
            if (dgvThietBi.CurrentRow == null)
                return null;
            return dgvThietBi.CurrentRow.DataBoundItem as ThietBiDTO;
        }

        private void HienThiThietBiChon()
        {
            ThietBiDTO t = ThietBiDangChon();
            if (t == null)
            {
                lblThietBiChon.Text = "Chưa chọn thiết bị. Nhập mã rồi bấm Tìm, hoặc chọn một dòng trong danh sách.";
                btnGhiNhan.Enabled = false;
                return;
            }
            lblThietBiChon.Text = "Thiết bị: " + t.MaHienThi + " - " + t.TenTB + " (" + t.TenLoai + "), "
                + t.ViTri + ", phòng " + t.MaPhong;
            btnGhiNhan.Enabled = true;
        }

        private void TimTheoMa()
        {
            try
            {
                ThietBiDTO t = suCoBLL.TimThietBiBaoHong(txtMaTB.Text);
                dangNap = true;
                ChonPhong(t.MaPhong);
                NapViTri();
                ChonViTri(t.MaMay);
                dangNap = false;
                TaiDanhSach(t.MaTB);
                txtMoTa.Focus();
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
            }
        }

        private void ChonPhong(string maPhong)
        {
            foreach (object item in cboPhong.Items)
            {
                PhongMayDTO p = (PhongMayDTO)item;
                if (p.MaPhong == maPhong)
                {
                    cboPhong.SelectedItem = p;
                    return;
                }
            }
        }

        private void ChonViTri(int? maMay)
        {
            if (!maMay.HasValue)
            {
                cboViTri.SelectedItem = MucCapPhong;
                return;
            }
            foreach (object item in cboViTri.Items)
            {
                MayTinhDTO m = item as MayTinhDTO;
                if (m != null && m.MaMay == maMay.Value)
                {
                    cboViTri.SelectedItem = m;
                    return;
                }
            }
        }

        private void CapNhatSoKyTu()
        {
            lblSoKyTu.Text = txtMoTa.TextLength + "/" + HangSo.DoDaiMoTaToiDa + " ký tự";
        }

        private void XuLyLoiVaDong(Exception ex)
        {
            if (XuLyLoi.HienThi(ex))
                BeginInvoke(new MethodInvoker(Close));
        }

        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap)
                return;
            try
            {
                dangNap = true;
                NapViTri();
                dangNap = false;
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
                return;
            }
            TaiDanhSach(null);
        }

        private void cboViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                TaiDanhSach(null);
        }

        private void dgvThietBi_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                HienThiThietBiChon();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TimTheoMa();
        }

        private void txtMaTB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            TimTheoMa();
        }

        private void txtMoTa_TextChanged(object sender, EventArgs e)
        {
            CapNhatSoKyTu();
        }

        private void btnGhiNhan_Click(object sender, EventArgs e)
        {
            ThietBiDTO t = ThietBiDangChon();
            if (t == null)
                return;

            try
            {
                suCoBLL.GhiNhanBaoHong(t.MaTB, txtNguoiBao.Text, txtMoTa.Text);
                MessageBox.Show("Đã ghi nhận báo hỏng", "Ghi nhận báo hỏng",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaTB.Clear();
                txtNguoiBao.Clear();
                txtMoTa.Clear();
                TaiDanhSach(null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }
    }
}
