using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmPhieuSuaChua : Form
    {
        private const string LocDangMo = "Đang mở (chờ và đang xử lý)";
        private const string LocTatCa = "Tất cả";
        private const string DinhDangNgay = "dd/MM/yyyy HH:mm";

        private readonly SuCoBLL suCoBLL = new SuCoBLL();
        private bool dangNap;
        private int? maPhieuDangXem;
        private readonly int? maPhieuMoSan;

        public frmPhieuSuaChua(int maPhieu) : this()
        {
            maPhieuMoSan = maPhieu;
        }

        public frmPhieuSuaChua()
        {
            InitializeComponent();
            dgvPhieu.AutoGenerateColumns = false;
            dgvLanSua.AutoGenerateColumns = false;
            txtNoiDung.MaxLength = HangSo.DoDaiNoiDungSuaChuaToiDa;
            txtKetQua.MaxLength = HangSo.DoDaiNoiDungSuaChuaToiDa;

            dangNap = true;
            cboLoc.Items.AddRange(new object[]
            {
                LocDangMo, LocTatCa,
                HangSo.PhieuChoXuLy, HangSo.PhieuDangXuLy, HangSo.PhieuHoanThanh, HangSo.PhieuKhongSuaDuoc
            });
            cboLoc.SelectedIndex = 0;
            dangNap = false;
            HienThiPhieu();
        }

        private void frmPhieuSuaChua_Shown(object sender, EventArgs e)
        {
            TaiDanhSach(maPhieuMoSan);
        }

        private void TaiDanhSach(int? maPhieuChon)
        {
            try
            {
                string loc = (string)cboLoc.SelectedItem;
                bool chiDangMo = loc == LocDangMo;
                string trangThai = loc == LocDangMo || loc == LocTatCa ? null : loc;
                List<PhieuBaoHongDTO> ds = suCoBLL.TimPhieu(chiDangMo, trangThai);

                dangNap = true;
                dgvPhieu.DataSource = null;
                dgvPhieu.DataSource = ds;
                if (maPhieuChon.HasValue)
                {
                    foreach (DataGridViewRow row in dgvPhieu.Rows)
                    {
                        if (((PhieuBaoHongDTO)row.DataBoundItem).MaPhieu == maPhieuChon.Value)
                        {
                            dgvPhieu.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
                dangNap = false;

                lblSoPhieu.Text = ds.Count + " phiếu";
                HienThiPhieu();
            }
            catch (Exception ex)
            {
                dangNap = false;
                XuLyLoiVaDong(ex);
            }
        }

        private PhieuBaoHongDTO PhieuDangChon()
        {
            if (dgvPhieu.CurrentRow == null)
                return null;
            return dgvPhieu.CurrentRow.DataBoundItem as PhieuBaoHongDTO;
        }

        private void HienThiPhieu()
        {
            PhieuBaoHongDTO p = PhieuDangChon();
            if (p == null || p.MaPhieu != maPhieuDangXem)
            {
                txtNoiDung.Clear();
                txtKetQua.Clear();
                rdoChuaXong.Checked = false;
                rdoSuaXong.Checked = false;
                rdoKhongSuaDuoc.Checked = false;
            }
            maPhieuDangXem = p == null ? (int?)null : p.MaPhieu;

            if (p == null)
            {
                txtChiTiet.Clear();
                dgvLanSua.DataSource = null;
                btnNhan.Enabled = false;
                btnNhanLai.Enabled = false;
                BatTatCapNhat(false, "Chưa chọn phiếu");
                return;
            }

            txtChiTiet.Text = string.Join(Environment.NewLine, new[]
            {
                "Phiếu số " + p.MaPhieu + " - " + p.TrangThaiXuLy,
                "Thiết bị: " + p.ThietBiHienThi + " (" + p.TenLoai + "), " + p.ViTri + ", phòng " + p.MaPhong,
                "Trạng thái thiết bị: " + p.TrangThaiThietBi,
                "Mô tả lỗi: " + p.MoTa,
                "Người báo: " + (string.IsNullOrEmpty(p.NguoiBao) ? "(chính người ghi nhận)" : p.NguoiBao),
                "Người ghi nhận: " + p.TenNguoiGhiNhan + ", lúc " + p.NgayBao.ToString(DinhDangNgay),
                "KTV phụ trách: " + MoTaKTVPhuTrach(p)
            });

            try
            {
                dgvLanSua.DataSource = suCoBLL.LayLanSua(p.MaPhieu);
                dgvLanSua.ClearSelection();
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
                return;
            }

            btnNhan.Enabled = suCoBLL.CoTheNhan(p);
            btnNhanLai.Enabled = suCoBLL.CoTheNhanLai(p);

            if (suCoBLL.CoTheCapNhat(p))
                BatTatCapNhat(true, "Bạn đang phụ trách phiếu này");
            else if (p.TrangThaiXuLy != HangSo.PhieuDangXuLy)
                BatTatCapNhat(false, "Chỉ cập nhật được phiếu đang xử lý");
            else
                BatTatCapNhat(false, "Chỉ " + p.TenKTVXuLy + " được cập nhật phiếu này");
        }

        private static string MoTaKTVPhuTrach(PhieuBaoHongDTO p)
        {
            if (p.CoLanSuaDangMo)
                return p.TenKTVXuLy + (p.KTVPhuTrachBiKhoa ? " (tài khoản đã bị khóa)" : "");
            if (p.TrangThaiXuLy == HangSo.PhieuChoXuLy)
                return "chưa có";
            return "không còn (phiếu đã đóng, người sửa cuối: " + p.TenKTVXuLy + ")";
        }

        private void BatTatCapNhat(bool bat, string ghiChu)
        {
            txtNoiDung.Enabled = bat;
            txtKetQua.Enabled = bat;
            rdoChuaXong.Enabled = bat;
            rdoSuaXong.Enabled = bat;
            rdoKhongSuaDuoc.Enabled = bat;
            btnCapNhat.Enabled = bat;
            lblGhiChuCapNhat.Text = ghiChu;
        }

        private string TrangThaiPhieuDaChon()
        {
            if (rdoChuaXong.Checked)
                return HangSo.PhieuDangXuLy;
            if (rdoSuaXong.Checked)
                return HangSo.PhieuHoanThanh;
            if (rdoKhongSuaDuoc.Checked)
                return HangSo.PhieuKhongSuaDuoc;
            return null;
        }

        private void XuLyLoiVaDong(Exception ex)
        {
            if (XuLyLoi.HienThi(ex))
                BeginInvoke(new MethodInvoker(Close));
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                TaiDanhSach(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSach(maPhieuDangXem);
        }

        private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNap)
                HienThiPhieu();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            PhieuBaoHongDTO p = PhieuDangChon();
            if (p == null)
                return;

            try
            {
                suCoBLL.NhanXuLy(p.MaPhieu);
                MessageBox.Show("Đã nhận phiếu, thiết bị chuyển sang Đang sửa", "Nhận xử lý",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach(p.MaPhieu);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnNhanLai_Click(object sender, EventArgs e)
        {
            PhieuBaoHongDTO p = PhieuDangChon();
            if (p == null)
                return;

            DialogResult chon = MessageBox.Show(
                "Phiếu số " + p.MaPhieu + " đang do " + p.TenKTVXuLy + " phụ trách (tài khoản đã bị khóa). Nhận lại phiếu này?",
                "Nhận lại phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (chon != DialogResult.Yes)
                return;

            try
            {
                suCoBLL.NhanLai(p.MaPhieu);
                MessageBox.Show("Đã nhận lại phiếu", "Nhận lại phiếu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach(p.MaPhieu);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            PhieuBaoHongDTO p = PhieuDangChon();
            if (p == null)
                return;

            string trangThaiMoi = TrangThaiPhieuDaChon();
            string xacNhan = null;
            if (trangThaiMoi == HangSo.PhieuHoanThanh)
                xacNhan = "Đóng phiếu với kết quả Sửa xong? Thiết bị sẽ trở lại trạng thái Tốt.";
            else if (trangThaiMoi == HangSo.PhieuKhongSuaDuoc)
                xacNhan = "Đóng phiếu với kết quả Không sửa được? Thiết bị sẽ ở trạng thái Hỏng và chỉ còn cách xóa.";
            if (xacNhan != null && MessageBox.Show(xacNhan, "Đóng phiếu",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                suCoBLL.CapNhatLanSua(p.MaPhieu, txtNoiDung.Text, txtKetQua.Text, trangThaiMoi);
                string thongBao;
                if (trangThaiMoi == HangSo.PhieuHoanThanh)
                    thongBao = "Đã đóng phiếu: Hoàn thành, thiết bị trở lại Tốt";
                else if (trangThaiMoi == HangSo.PhieuKhongSuaDuoc)
                    thongBao = "Đã đóng phiếu: Không sửa được, thiết bị ở trạng thái Hỏng";
                else
                    thongBao = "Đã lưu lần sửa, phiếu vẫn đang xử lý";
                MessageBox.Show(thongBao, "Cập nhật lần sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                maPhieuDangXem = null;
                TaiDanhSach(p.MaPhieu);
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }
    }
}
