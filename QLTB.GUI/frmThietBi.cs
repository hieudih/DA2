using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmThietBi : Form
    {
        private const string TatCa = "Tất cả";
        private const string MucCapPhong = "(Cấp phòng / dự phòng)";
        private const string KhoaGoc = "ALL";

        private class NutCay
        {
            public string MaPhong;
            public int? MaMay;
            public bool CapPhong;
        }

        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();
        private readonly PhongMayBLL phongBLL = new PhongMayBLL();
        private readonly MayTinhBLL mayBLL = new MayTinhBLL();
        private List<MayTinhDTO> dsMay = new List<MayTinhDTO>();
        private bool dangNap;

        public frmThietBi()
        {
            InitializeComponent();
            dgvThietBi.AutoGenerateColumns = false;
            dgvLichSuTrangThai.AutoGenerateColumns = false;
            dgvLichSuDieuChuyen.AutoGenerateColumns = false;

            cboLocTrangThai.Items.Add(TatCa);
            cboLocTrangThai.Items.AddRange(ThietBiBLL.DanhSachTrangThai);
            cboLocTrangThai.SelectedIndex = 0;

            PhanQuyen();
        }

        private void PhanQuyen()
        {
            bool laQTV = PhienDangNhap.LaQTV;
            pnlNhapLieu.Enabled = laQTV;
            btnThem.Visible = laQTV;
            btnSua.Visible = laQTV;
            btnXoa.Visible = laQTV;
            btnLamMoi.Visible = laQTV;
            if (!laQTV)
            {
                btnChuyen.Left = btnThem.Left;
                Text = "Danh sách thiết bị";
            }
        }

        private void frmThietBi_Shown(object sender, EventArgs e)
        {
            if (TaiDanhMuc() && TaiCay(null))
                TaiDanhSach(null);
        }

        private bool TaiDanhMuc()
        {
            try
            {
                List<LoaiThietBiDTO> dsLoai = thietBiBLL.LayLoai();
                cboLocLoai.Items.Clear();
                cboLocLoai.Items.Add(TatCa);
                cboLoai.Items.Clear();
                foreach (LoaiThietBiDTO l in dsLoai)
                {
                    cboLocLoai.Items.Add(l);
                    cboLoai.Items.Add(l);
                }
                cboLocLoai.SelectedIndex = 0;

                cboPhong.Items.Clear();
                foreach (PhongMayDTO p in phongBLL.TimKiem("", null))
                {
                    if (p.TrangThai != HangSo.PhongNgungSuDung)
                        cboPhong.Items.Add(p);
                }
                return true;
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
                return false;
            }
        }

        private bool TaiCay(string khoaChon)
        {
            List<PhongMayDTO> dsPhong;
            try
            {
                dsPhong = phongBLL.TimKiem("", null);
                dsMay = mayBLL.TimKiem(null, "", null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
                return false;
            }

            dangNap = true;
            tvPhong.BeginUpdate();
            try
            {
                tvPhong.Nodes.Clear();
                TreeNode goc = TaoNut(KhoaGoc, "Tất cả phòng", new NutCay());
                tvPhong.Nodes.Add(goc);
                foreach (PhongMayDTO p in dsPhong)
                {
                    TreeNode nutPhong = TaoNut("P:" + p.MaPhong, p.ToString(), new NutCay { MaPhong = p.MaPhong });
                    if (p.TrangThai == HangSo.PhongNgungSuDung)
                    {
                        nutPhong.Text += " (ngừng)";
                        nutPhong.ForeColor = Color.Gray;
                    }
                    nutPhong.Nodes.Add(TaoNut("C:" + p.MaPhong, "Cấp phòng / dự phòng",
                        new NutCay { MaPhong = p.MaPhong, CapPhong = true }));
                    foreach (MayTinhDTO m in dsMay)
                    {
                        if (m.MaPhong != p.MaPhong)
                            continue;
                        TreeNode nutMay = TaoNut("M:" + m.MaMay, m + " (" + m.SoThietBi + ")",
                            new NutCay { MaPhong = m.MaPhong, MaMay = m.MaMay });
                        if (m.TrangThai == HangSo.MayNgungSuDung)
                        {
                            nutMay.Text = m + " (ngừng)";
                            nutMay.ForeColor = Color.Gray;
                        }
                        nutPhong.Nodes.Add(nutMay);
                    }
                    goc.Nodes.Add(nutPhong);
                }
                goc.Expand();

                TreeNode[] tim = khoaChon == null ? new TreeNode[0] : tvPhong.Nodes.Find(khoaChon, true);
                tvPhong.SelectedNode = tim.Length > 0 ? tim[0] : goc;
                tvPhong.SelectedNode.EnsureVisible();
            }
            finally
            {
                tvPhong.EndUpdate();
                dangNap = false;
            }
            return true;
        }

        private static TreeNode TaoNut(string khoa, string noiDung, NutCay nut)
        {
            TreeNode n = new TreeNode(noiDung);
            n.Name = khoa;
            n.Tag = nut;
            return n;
        }

        private NutCay NutDangChon()
        {
            return tvPhong.SelectedNode == null ? new NutCay() : (NutCay)tvPhong.SelectedNode.Tag;
        }

        private string KhoaNutDangChon()
        {
            return tvPhong.SelectedNode == null ? null : tvPhong.SelectedNode.Name;
        }

        private static string KhoaViTri(string maPhong, int? maMay)
        {
            return maMay.HasValue ? "M:" + maMay.Value : "C:" + maPhong;
        }

        private void TaiDanhSach(int? maTBChon)
        {
            try
            {
                NutCay nut = NutDangChon();
                LoaiThietBiDTO loai = cboLocLoai.SelectedItem as LoaiThietBiDTO;
                string trangThai = cboLocTrangThai.SelectedIndex > 0 ? (string)cboLocTrangThai.SelectedItem : null;
                List<ThietBiDTO> ds = thietBiBLL.TimKiem(txtTimKiem.Text, loai == null ? (int?)null : loai.MaLoai,
                    nut.MaPhong, nut.MaMay, nut.CapPhong, trangThai);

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

                lblSoLuong.Text = "Tìm thấy " + ds.Count + " thiết bị";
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

        private int? MaThietBiDangChon()
        {
            ThietBiDTO t = ThietBiDangChon();
            return t == null ? (int?)null : t.MaTB;
        }

        private void HienThiThietBiChon()
        {
            ThietBiDTO t = ThietBiDangChon();
            if (t == null)
            {
                NutCay nut = NutDangChon();
                lblCheDo.Text = PhienDangNhap.LaQTV ? "Thêm thiết bị mới" : "Chọn một thiết bị để xem chi tiết";
                txtMaTB.Text = "";
                txtTenTB.Clear();
                txtTrangThai.Text = "";
                cboLoai.Enabled = true;
                cboLoai.SelectedIndex = -1;
                cboPhong.Enabled = true;
                cboMay.Enabled = true;
                ChonPhong(nut.MaPhong);
                ChonMay(nut.MaMay);
                dtpNgayNhap.Value = DateTime.Today;
                dgvLichSuTrangThai.DataSource = null;
                dgvLichSuDieuChuyen.DataSource = null;
            }
            else
            {
                lblCheDo.Text = "Thiết bị " + t.MaHienThi + " - " + t.ViTri + ", phòng " + t.MaPhong;
                txtMaTB.Text = t.MaHienThi;
                txtTenTB.Text = t.TenTB;
                txtTrangThai.Text = t.TrangThai;
                ChonLoai(t.MaLoai);
                ChonPhong(t.MaPhong);
                ChonMay(t.MaMay);
                cboLoai.Enabled = false;
                cboPhong.Enabled = false;
                cboMay.Enabled = false;
                dtpNgayNhap.Value = t.NgayNhap;
                TaiLichSu(t.MaTB);
            }

            btnThem.Enabled = t == null;
            btnSua.Enabled = t != null;
            btnXoa.Enabled = t != null;
            btnChuyen.Enabled = t != null;
        }

        private void ChonLoai(int maLoai)
        {
            foreach (object item in cboLoai.Items)
            {
                LoaiThietBiDTO l = (LoaiThietBiDTO)item;
                if (l.MaLoai == maLoai)
                {
                    cboLoai.SelectedItem = l;
                    return;
                }
            }
            cboLoai.SelectedIndex = -1;
        }

        private void ChonPhong(string maPhong)
        {
            foreach (object item in cboPhong.Items)
            {
                PhongMayDTO p = (PhongMayDTO)item;
                if (p.MaPhong == maPhong)
                {
                    cboPhong.SelectedItem = p;
                    NapMayCuaPhong();
                    return;
                }
            }
            cboPhong.SelectedIndex = -1;
            NapMayCuaPhong();
        }

        private void NapMayCuaPhong()
        {
            PhongMayDTO phong = cboPhong.SelectedItem as PhongMayDTO;
            cboMay.Items.Clear();
            cboMay.Items.Add(MucCapPhong);
            if (phong != null)
            {
                foreach (MayTinhDTO m in dsMay)
                {
                    if (m.MaPhong == phong.MaPhong && m.TrangThai == HangSo.MayDangSuDung)
                        cboMay.Items.Add(m);
                }
            }
            cboMay.SelectedIndex = 0;
        }

        private void ChonMay(int? maMay)
        {
            if (maMay.HasValue)
            {
                foreach (object item in cboMay.Items)
                {
                    MayTinhDTO m = item as MayTinhDTO;
                    if (m != null && m.MaMay == maMay.Value)
                    {
                        cboMay.SelectedItem = m;
                        return;
                    }
                }
            }
            cboMay.SelectedIndex = 0;
        }

        private void TaiLichSu(int maTB)
        {
            try
            {
                dgvLichSuTrangThai.DataSource = thietBiBLL.LayLichSuTrangThai(maTB);
                dgvLichSuDieuChuyen.DataSource = thietBiBLL.LayLichSuDieuChuyen(maTB);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void LamMoiSauThayDoi(string khoaNut, int? maTBChon)
        {
            if (TaiCay(khoaNut))
                TaiDanhSach(maTBChon);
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

        private void tvPhong_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (!dangNap)
                TaiDanhSach(null);
        }

        private void cboPhong_SelectionChangeCommitted(object sender, EventArgs e)
        {
            NapMayCuaPhong();
        }

        private void dgvThietBi_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                HienThiThietBiChon();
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
            TaiDanhSach(MaThietBiDangChon());
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            TaiDanhSach(MaThietBiDangChon());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangNap = true;
            dgvThietBi.CurrentCell = null;
            dgvThietBi.ClearSelection();
            dangNap = false;
            tabChiTiet.SelectedTab = tabThongTin;
            HienThiThietBiChon();
            txtTenTB.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                LoaiThietBiDTO loai = cboLoai.SelectedItem as LoaiThietBiDTO;
                PhongMayDTO phong = cboPhong.SelectedItem as PhongMayDTO;
                MayTinhDTO may = cboMay.SelectedItem as MayTinhDTO;
                ThietBiDTO t = new ThietBiDTO
                {
                    TenTB = txtTenTB.Text,
                    MaLoai = loai == null ? 0 : loai.MaLoai,
                    MaPhong = phong == null ? null : phong.MaPhong,
                    MaMay = may == null ? (int?)null : may.MaMay,
                    NgayNhap = dtpNgayNhap.Value
                };
                int maTB = thietBiBLL.Them(t);
                ThongBao("Đã thêm thiết bị " + ThietBiDTO.DinhDangMa(maTB) + ".", "Thêm thiết bị");
                txtTimKiem.Clear();
                cboLocLoai.SelectedIndex = 0;
                cboLocTrangThai.SelectedIndex = 0;
                LamMoiSauThayDoi(KhoaViTri(t.MaPhong, t.MaMay), maTB);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ThietBiDTO chon = ThietBiDangChon();
            if (chon == null)
                return;

            try
            {
                thietBiBLL.Sua(chon.MaTB, txtTenTB.Text, dtpNgayNhap.Value);
                ThongBao("Đã cập nhật thiết bị " + chon.MaHienThi + ".", "Sửa thiết bị");
                TaiDanhSach(chon.MaTB);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            ThietBiDTO chon = ThietBiDangChon();
            if (chon == null)
                return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa thiết bị " + chon.MaHienThi + " không?", "Xóa thiết bị",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                bool xoaMem = thietBiBLL.Xoa(chon.MaTB);
                ThongBao(xoaMem
                        ? "Đã xóa thiết bị " + chon.MaHienThi + ". Thiết bị đã có phiếu báo hỏng nên lịch sử vẫn được giữ lại."
                        : "Đã xóa thiết bị " + chon.MaHienThi + ".",
                    "Xóa thiết bị");
                LamMoiSauThayDoi(KhoaNutDangChon(), null);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnChuyen_Click(object sender, EventArgs e)
        {
            ThietBiDTO chon = ThietBiDangChon();
            if (chon == null)
                return;

            try
            {
                ThietBiDTO t = thietBiBLL.KiemTraChuyen(chon.MaTB);
                using (frmChuyenThietBi f = new frmChuyenThietBi(t))
                {
                    DialogResult kq = f.ShowDialog(this);
                    if (!PhienDangNhap.DaDangNhap)
                    {
                        Close();
                        return;
                    }
                    if (kq != DialogResult.OK)
                        return;

                    string khoa = KhoaNutDangChon();
                    if (khoa != null && (khoa.StartsWith("M:") || khoa.StartsWith("C:")))
                        khoa = KhoaViTri(t.MaPhong, f.MaMayMoi);
                    LamMoiSauThayDoi(khoa, t.MaTB);
                }
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }
    }
}
