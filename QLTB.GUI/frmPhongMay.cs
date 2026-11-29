using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmPhongMay : Form
    {
        private const string TatCa = "Tất cả";
        private const int SoMayMacDinh = 30;

        private readonly PhongMayBLL phongBLL = new PhongMayBLL();
        private bool dangNap;

        public frmPhongMay()
        {
            InitializeComponent();
            dgvPhong.AutoGenerateColumns = false;

            cboLocTrangThai.Items.Add(TatCa);
            cboLocTrangThai.Items.AddRange(PhongMayBLL.DanhSachTrangThai);
            cboLocTrangThai.SelectedIndex = 0;
            cboTrangThai.Items.AddRange(PhongMayBLL.DanhSachTrangThai);

            PhanQuyen();
        }

        private void PhanQuyen()
        {
            bool laQTV = PhienDangNhap.LaQTV;
            grpThongTin.Enabled = laQTV;
            btnThem.Visible = laQTV;
            btnSua.Visible = laQTV;
            btnXoa.Visible = laQTV;
            btnLamMoi.Visible = laQTV;
            if (!laQTV)
                Text = "Danh sách phòng máy";
        }

        private void frmPhongMay_Shown(object sender, EventArgs e)
        {
            TaiDanhSach(null);
        }

        private void TaiDanhSach(string maPhongChon)
        {
            try
            {
                string trangThai = cboLocTrangThai.SelectedIndex > 0 ? (string)cboLocTrangThai.SelectedItem : null;
                List<PhongMayDTO> ds = phongBLL.TimKiem(txtTimKiem.Text, trangThai);

                dangNap = true;
                dgvPhong.DataSource = null;
                dgvPhong.DataSource = ds;
                dgvPhong.CurrentCell = null;
                dgvPhong.ClearSelection();
                foreach (DataGridViewRow row in dgvPhong.Rows)
                {
                    PhongMayDTO p = (PhongMayDTO)row.DataBoundItem;
                    if (p.MaPhong == maPhongChon)
                    {
                        dgvPhong.CurrentCell = row.Cells[0];
                        row.Selected = true;
                        break;
                    }
                }
                dangNap = false;

                lblSoLuong.Text = "Tìm thấy " + ds.Count + " phòng";
                HienThiPhongChon();
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
            }
        }

        private PhongMayDTO PhongDangChon()
        {
            if (dgvPhong.CurrentRow == null)
                return null;
            return dgvPhong.CurrentRow.DataBoundItem as PhongMayDTO;
        }

        private string MaPhongDangChon()
        {
            PhongMayDTO p = PhongDangChon();
            return p == null ? null : p.MaPhong;
        }

        private void HienThiPhongChon()
        {
            PhongMayDTO p = PhongDangChon();
            if (p == null)
            {
                grpThongTin.Text = PhienDangNhap.LaQTV ? "Thêm phòng mới" : "Thông tin phòng";
                txtMaPhong.ReadOnly = false;
                txtMaPhong.Clear();
                txtTenPhong.Clear();
                nudSoMayToiDa.Value = SoMayMacDinh;
                cboTrangThai.SelectedItem = HangSo.PhongDangSuDung;
            }
            else
            {
                grpThongTin.Text = "Thông tin phòng " + p.MaPhong;
                txtMaPhong.ReadOnly = true;
                txtMaPhong.Text = p.MaPhong;
                txtTenPhong.Text = p.TenPhong;
                nudSoMayToiDa.Value = Math.Min(Math.Max(p.SoMayToiDa, nudSoMayToiDa.Minimum), nudSoMayToiDa.Maximum);
                cboTrangThai.SelectedItem = p.TrangThai;
            }

            btnThem.Enabled = p == null;
            btnSua.Enabled = p != null;
            btnXoa.Enabled = p != null;
        }

        private PhongMayDTO DocNhapLieu()
        {
            return new PhongMayDTO
            {
                MaPhong = txtMaPhong.Text,
                TenPhong = txtTenPhong.Text,
                SoMayToiDa = (int)nudSoMayToiDa.Value,
                TrangThai = cboTrangThai.SelectedItem as string
            };
        }

        private void XuLyLoiVaDong(Exception ex)
        {
            if (XuLyLoi.HienThi(ex))
                BeginInvoke(new MethodInvoker(Close));
        }

        private static void ThongBao(string noiDung, string tieuDe)
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvPhong_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                HienThiPhongChon();
        }

        private void dgvPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            PhongMayDTO p = dgvPhong.Rows[e.RowIndex].DataBoundItem as PhongMayDTO;
            if (p != null && p.TrangThai == HangSo.PhongNgungSuDung)
                e.CellStyle.ForeColor = Color.Gray;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(MaPhongDangChon());
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            TaiDanhSach(MaPhongDangChon());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangNap = true;
            dgvPhong.CurrentCell = null;
            dgvPhong.ClearSelection();
            dangNap = false;
            HienThiPhongChon();
            txtMaPhong.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                PhongMayDTO p = DocNhapLieu();
                phongBLL.Them(p);
                ThongBao("Đã thêm phòng " + p.MaPhong + ".", "Thêm phòng");
                txtTimKiem.Clear();
                cboLocTrangThai.SelectedIndex = 0;
                TaiDanhSach(p.MaPhong);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            PhongMayDTO chon = PhongDangChon();
            if (chon == null)
                return;

            try
            {
                PhongMayDTO p = DocNhapLieu();
                p.MaPhong = chon.MaPhong;
                phongBLL.Sua(p);
                ThongBao("Đã cập nhật phòng " + p.MaPhong + ".", "Sửa phòng");
                TaiDanhSach(p.MaPhong);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            PhongMayDTO chon = PhongDangChon();
            if (chon == null)
                return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phòng " + chon.MaPhong + " không?", "Xóa phòng",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                phongBLL.Xoa(chon.MaPhong);
                ThongBao("Đã xóa phòng " + chon.MaPhong + ".", "Xóa phòng");
                TaiDanhSach(null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }
    }
}
