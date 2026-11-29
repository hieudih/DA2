using System;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    public partial class frmChuyenThietBi : Form
    {
        private const string MucCapPhong = "(Cấp phòng / dự phòng)";

        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();
        private readonly MayTinhBLL mayBLL = new MayTinhBLL();
        private readonly ThietBiDTO thietBi;
        private readonly string tenLoai;

        public int? MaMayMoi { get; private set; }

        public frmChuyenThietBi(ThietBiDTO thietBi)
        {
            InitializeComponent();
            this.thietBi = thietBi;
            tenLoai = thietBi.TenLoai.ToLowerInvariant();
            lblThietBi.Text = "Thiết bị: " + thietBi.MaHienThi + " - " + thietBi.TenTB + " (" + thietBi.TenLoai + ", " + thietBi.TrangThai + ")";
            lblViTriHienTai.Text = "Đang ở: " + thietBi.ViTri + ", phòng " + thietBi.MaPhong;
        }

        private void frmChuyenThietBi_Shown(object sender, EventArgs e)
        {
            try
            {
                cboViTriMoi.Items.Clear();
                if (thietBi.MaMay.HasValue)
                    cboViTriMoi.Items.Add(MucCapPhong);
                if (thietBi.TrangThai != HangSo.ThietBiDangSua)
                {
                    foreach (MayTinhDTO m in mayBLL.TimKiem(thietBi.MaPhong, "", HangSo.MayDangSuDung))
                    {
                        if (m.MaMay != thietBi.MaMay)
                            cboViTriMoi.Items.Add(m);
                    }
                }

                if (cboViTriMoi.Items.Count == 0)
                {
                    btnChuyen.Enabled = false;
                    lblKetQua.Text = "Phòng không còn vị trí nào khác để chuyển đến.";
                    return;
                }
                cboViTriMoi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private int? ViTriDangChon()
        {
            MayTinhDTO m = cboViTriMoi.SelectedItem as MayTinhDTO;
            return m == null ? (int?)null : m.MaMay;
        }

        private void cboViTriMoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            MayTinhDTO may = cboViTriMoi.SelectedItem as MayTinhDTO;
            if (may == null)
            {
                lblKetQua.Text = "Thiết bị sẽ được chuyển về cấp phòng để dự phòng.";
                if (thietBi.TrangThai == HangSo.ThietBiDangSua)
                    lblKetQua.Text += " Thiết bị đang sửa chỉ chuyển được về cấp phòng.";
                return;
            }

            try
            {
                ThietBiDTO doi = thietBiBLL.LayThietBiCungLoai(may.MaMay, thietBi.MaLoai);
                if (doi == null)
                {
                    lblKetQua.Text = may + " chưa có " + tenLoai + ", thiết bị sẽ được chuyển thẳng vào.";
                    if (thietBi.MaMay.HasValue)
                        lblKetQua.Text += " " + thietBi.ViTri + " sẽ trống " + tenLoai + ".";
                }
                else
                {
                    string noiVe = thietBi.MaMay.HasValue ? thietBi.ViTri : "cấp phòng";
                    lblKetQua.Text = may + " đang có " + doi.MaHienThi + " - " + doi.TenTB + " (" + doi.TrangThai + "). "
                        + "Hai thiết bị sẽ được hoán đổi: " + doi.MaHienThi + " chuyển về " + noiVe + ".";
                }
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void btnChuyen_Click(object sender, EventArgs e)
        {
            if (cboViTriMoi.SelectedIndex < 0)
                return;

            try
            {
                int? viTriMoi = ViTriDangChon();
                ThietBiDTO doi = thietBiBLL.Chuyen(thietBi.MaTB, viTriMoi);
                MaMayMoi = viTriMoi;
                MessageBox.Show(doi == null
                        ? "Đã chuyển thiết bị " + thietBi.MaHienThi + "."
                        : "Đã hoán đổi " + thietBi.MaHienThi + " với " + doi.MaHienThi + ".",
                    "Chuyển thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XuLyLoiVaDong(ex);
            }
        }

        private void XuLyLoiVaDong(Exception ex)
        {
            if (XuLyLoi.HienThi(ex))
                DialogResult = DialogResult.Abort;
        }
    }
}
