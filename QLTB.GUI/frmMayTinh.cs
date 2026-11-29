using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmMayTinh : Form
    {
        private const string TatCa = "Tất cả";
        private const string TieuDeThietBi = "Thiết bị gắn vào máy đang chọn";

        private readonly MayTinhBLL mayBLL = new MayTinhBLL();
        private readonly PhongMayBLL phongBLL = new PhongMayBLL();
        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();
        private bool dangNap;

        public frmMayTinh()
        {
            InitializeComponent();
            dgvMay.AutoGenerateColumns = false;
            dgvThietBi.AutoGenerateColumns = false;

            cboLocTrangThai.Items.Add(TatCa);
            cboLocTrangThai.Items.AddRange(MayTinhBLL.DanhSachTrangThai);
            cboLocTrangThai.SelectedIndex = 0;
            cboTrangThai.Items.AddRange(MayTinhBLL.DanhSachTrangThai);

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
                Text = "Danh sách máy tính";
        }

        private void frmMayTinh_Shown(object sender, EventArgs e)
        {
            if (TaiPhong())
                TaiDanhSach(null);
        }

        private bool TaiPhong()
        {
            try
            {
                List<PhongMayDTO> ds = phongBLL.TimKiem("", null);
                cboLocPhong.Items.Clear();
                cboPhong.Items.Clear();
                cboLocPhong.Items.Add(TatCa);
                foreach (PhongMayDTO p in ds)
                {
                    cboLocPhong.Items.Add(p);
                    cboPhong.Items.Add(p);
                }
                cboLocPhong.SelectedIndex = 0;
                return true;
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
                return false;
            }
        }

        private void TaiDanhSach(int? maMayChon)
        {
            try
            {
                PhongMayDTO phongLoc = cboLocPhong.SelectedItem as PhongMayDTO;
                string trangThai = cboLocTrangThai.SelectedIndex > 0 ? (string)cboLocTrangThai.SelectedItem : null;
                List<MayTinhDTO> ds = mayBLL.TimKiem(phongLoc == null ? null : phongLoc.MaPhong, txtLocSoMay.Text, trangThai);

                dangNap = true;
                dgvMay.DataSource = null;
                dgvMay.DataSource = ds;
                dgvMay.CurrentCell = null;
                dgvMay.ClearSelection();
                if (maMayChon.HasValue)
                {
                    foreach (DataGridViewRow row in dgvMay.Rows)
                    {
                        if (((MayTinhDTO)row.DataBoundItem).MaMay == maMayChon.Value)
                        {
                            dgvMay.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
                dangNap = false;

                lblSoLuong.Text = "Tìm thấy " + ds.Count + " máy";
                HienThiMayChon();
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
            }
        }

        private MayTinhDTO MayDangChon()
        {
            if (dgvMay.CurrentRow == null)
                return null;
            return dgvMay.CurrentRow.DataBoundItem as MayTinhDTO;
        }

        private int? MaMayDangChon()
        {
            MayTinhDTO m = MayDangChon();
            return m == null ? (int?)null : m.MaMay;
        }

        private void HienThiMayChon()
        {
            MayTinhDTO m = MayDangChon();
            if (m == null)
            {
                grpThongTin.Text = PhienDangNhap.LaQTV ? "Thêm máy mới" : "Thông tin máy";
                cboPhong.Enabled = true;
                cboPhong.SelectedItem = cboLocPhong.SelectedItem as PhongMayDTO;
                txtSoMay.Clear();
                txtCPU.Clear();
                txtRAM.Clear();
                txtOCung.Clear();
                txtHeDieuHanh.Clear();
                cboTrangThai.SelectedItem = HangSo.MayDangSuDung;
                dgvThietBi.DataSource = null;
                lblThietBi.Text = TieuDeThietBi;
            }
            else
            {
                grpThongTin.Text = "Máy " + m.SoMay + " - phòng " + m.MaPhong;
                ChonPhong(m.MaPhong);
                cboPhong.Enabled = false;
                txtSoMay.Text = m.SoMay.ToString();
                txtCPU.Text = m.CPU;
                txtRAM.Text = m.RAM;
                txtOCung.Text = m.OCung;
                txtHeDieuHanh.Text = m.HeDieuHanh;
                cboTrangThai.SelectedItem = m.TrangThai;
                TaiThietBi(m);
            }

            btnThem.Enabled = m == null;
            btnSua.Enabled = m != null;
            btnXoa.Enabled = m != null;
        }

        private void ChonPhong(string maPhong)
        {
            foreach (object item in cboPhong.Items)
            {
                PhongMayDTO p = item as PhongMayDTO;
                if (p != null && p.MaPhong == maPhong)
                {
                    cboPhong.SelectedItem = p;
                    return;
                }
            }
            cboPhong.SelectedIndex = -1;
        }

        private void TaiThietBi(MayTinhDTO m)
        {
            try
            {
                List<ThietBiDTO> ds = thietBiBLL.LayTheoMay(m.MaMay);
                dgvThietBi.DataSource = ds;
                lblThietBi.Text = "Thiết bị gắn vào máy " + m.SoMay + " phòng " + m.MaPhong + ": " + ds.Count;
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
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

        private void dgvMay_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                HienThiMayChon();
        }

        private void dgvMay_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            MayTinhDTO m = dgvMay.Rows[e.RowIndex].DataBoundItem as MayTinhDTO;
            if (m != null && m.TrangThai == HangSo.MayNgungSuDung)
                e.CellStyle.ForeColor = Color.Gray;
        }

        private void dgvThietBi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ThietBiDTO t = dgvThietBi.Rows[e.RowIndex].DataBoundItem as ThietBiDTO;
            if (t == null)
                return;
            if (t.TrangThai == HangSo.ThietBiHong)
                e.CellStyle.ForeColor = Color.Firebrick;
            else if (t.TrangThai == HangSo.ThietBiDangSua)
                e.CellStyle.ForeColor = Color.DarkOrange;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(MaMayDangChon());
        }

        private void txtLocSoMay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            TaiDanhSach(MaMayDangChon());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangNap = true;
            dgvMay.CurrentCell = null;
            dgvMay.ClearSelection();
            dangNap = false;
            HienThiMayChon();
            cboPhong.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                PhongMayDTO phong = cboPhong.SelectedItem as PhongMayDTO;
                int maMay = mayBLL.Them(phong == null ? null : phong.MaPhong, txtSoMay.Text,
                    txtCPU.Text, txtRAM.Text, txtOCung.Text, txtHeDieuHanh.Text, cboTrangThai.SelectedItem as string);
                ThongBao("Đã thêm máy mới vào phòng " + phong.MaPhong + ".", "Thêm máy");
                cboLocPhong.SelectedItem = phong;
                txtLocSoMay.Clear();
                cboLocTrangThai.SelectedIndex = 0;
                TaiDanhSach(maMay);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            MayTinhDTO chon = MayDangChon();
            if (chon == null)
                return;

            try
            {
                mayBLL.Sua(chon.MaMay, txtSoMay.Text, txtCPU.Text, txtRAM.Text, txtOCung.Text, txtHeDieuHanh.Text,
                    cboTrangThai.SelectedItem as string);
                ThongBao("Đã cập nhật máy.", "Sửa máy");
                TaiDanhSach(chon.MaMay);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            MayTinhDTO chon = MayDangChon();
            if (chon == null)
                return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa máy " + chon.SoMay + " phòng " + chon.MaPhong + " không?", "Xóa máy",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                mayBLL.Xoa(chon.MaMay);
                ThongBao("Đã xóa máy " + chon.SoMay + " phòng " + chon.MaPhong + ".", "Xóa máy");
                TaiDanhSach(null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }
    }
}
