using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    internal sealed class frmBaoCao : Form
    {
        private readonly bool thongKe;
        private readonly ComboBox phong = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly Label tong = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Chart bieuDo = new Chart { Dock = DockStyle.Fill };
        private readonly DataGridView bang = new DataGridView {
            Dock = DockStyle.Fill, ReadOnly = true, RowHeadersVisible = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None, MultiSelect = false
        };
        private readonly Button xuat = new Button { Text = "Xuất biên bản…", AutoSize = true, Enabled = false };
        private BienBan bienBan;

        public frmBaoCao(bool xemThongKe)
        {
            thongKe = xemThongKe;
            Text = thongKe ? "Thống kê trạng thái thiết bị" : "Biên bản kiểm kê";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 628);
            MinimumSize = new Size(760, 520);
            Font = new Font("Segoe UI", 10);
            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1 };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            var tai = new Button { Text = "Tải lại", AutoSize = true };
            var thanh = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            thanh.Controls.Add(new Label { Text = "Phòng máy", AutoSize = true, Margin = new Padding(3, 7, 8, 3) });
            thanh.Controls.AddRange(new Control[] { phong, tai });
            khung.Controls.Add(thanh, 0, 0);
            khung.Controls.Add(tong, 0, 1);
            if (thongKe)
            {
                khung.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
                khung.Controls.Add(bieuDo, 0, 2);
                var vung = new ChartArea();
                vung.AxisX.Interval = 1;
                vung.AxisX.MajorGrid.Enabled = false;
                vung.AxisY.Minimum = 0;
                vung.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                vung.AxisY.Title = "Số thiết bị";
                bieuDo.ChartAreas.Add(vung);
                bieuDo.Legends.Add(new Legend { Docking = Docking.Top, Alignment = StringAlignment.Center });
            }
            else
            {
                thanh.Controls.Add(xuat);
                xuat.Click += (s, e) => ThucHien(Xuat);
            }
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, thongKe ? 42 : 100));
            khung.Controls.Add(bang, 0, thongKe ? 3 : 2);
            Controls.Add(khung);
            Shown += (s, e) => ThucHien(TaiPhong);
            tai.Click += (s, e) => ThucHien(TaiPhong);
            phong.SelectionChangeCommitted += (s, e) => ThucHien(Nap);
        }

        private void ThucHien(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                if (XuLyLoi.HienThi(ex) || !PhienDangNhap.LaQTV) Close();
            }
        }

        private void TaiPhong()
        {
            PhienDangNhap.KiemTraQTV();
            string cu = (phong.SelectedItem as PhongMayDTO)?.MaPhong;
            var ds = new PhongMayBLL().TimKiem("", null);
            phong.Items.Clear();
            phong.Items.Add("Tất cả phòng");
            phong.Items.AddRange(ds.ToArray());
            phong.SelectedIndex = ds.FindIndex(p => p.MaPhong == cu) + 1;
            Nap();
        }

        private void Nap()
        {
            xuat.Enabled = false;
            bang.DataSource = null;
            bieuDo.Series.Clear();
            tong.Text = "";
            var chon = phong.SelectedItem as PhongMayDTO;
            var ds = new ThietBiBLL().KiemKe(chon?.MaPhong);
            bienBan = new BienBan(phong.Text, ds, PhienDangNhap.NguoiDung.HoTen);
            tong.Text = bienBan.TongHop + "     |     " + bienBan.LucLap.ToString("dd/MM/yyyy HH:mm");
            if (thongKe)
            {
                var nhom = ds.ToLookup(t => t.MaPhong);
                var rows = phong.Items.OfType<PhongMayDTO>().Where(p => chon == null || p == chon)
                    .Select(p => new {
                        Phong = p.MaPhong, Ten = p.TenPhong,
                        Tot = nhom[p.MaPhong].Count(t => t.TrangThai == HangSo.ThietBiTot),
                        Hong = nhom[p.MaPhong].Count(t => t.TrangThai == HangSo.ThietBiHong),
                        Sua = nhom[p.MaPhong].Count(t => t.TrangThai == HangSo.ThietBiDangSua),
                        Tong = nhom[p.MaPhong].Count()
                    }).ToList();
                bang.DataSource = rows;
                DatTen("Phòng", "Tên phòng", "Tốt", "Hỏng", "Đang sửa", "Tổng");
                var ma = rows.Select(r => r.Phong).ToArray();
                Ve(HangSo.ThietBiTot, Color.Teal, ma, rows.Select(r => r.Tot));
                Ve(HangSo.ThietBiHong, Color.Firebrick, ma, rows.Select(r => r.Hong));
                Ve(HangSo.ThietBiDangSua, Color.DarkOrange, ma, rows.Select(r => r.Sua));
                bieuDo.ChartAreas[0].AxisY.Interval = ds.Count < 10 ? 1 : 0;
                bieuDo.ChartAreas[0].RecalculateAxesScale();
            }
            else
            {
                bang.DataSource = ds.Select(t => new { t.MaHienThi, t.TenTB, t.TenLoai, t.MaPhong,
                    t.ViTri, Ngay = t.NgayNhap.ToString("dd/MM/yyyy"), t.TrangThai }).ToList();
                DatTen("Mã", "Tên thiết bị", "Loại", "Phòng", "Vị trí", "Ngày nhập", "Tình trạng");
                if (bang.Columns.Count > 1) bang.Columns[1].FillWeight = 225;
                xuat.Enabled = true;
            }
            bang.ClearSelection();
        }

        private void DatTen(params string[] ten)
        {
            for (int i = 0; i < bang.Columns.Count; i++) bang.Columns[i].HeaderText = ten[i];
        }

        private void Ve(string ten, Color mau, string[] ma, IEnumerable<int> soLuong)
        {
            var cot = bieuDo.Series.Add(ten);
            cot.ChartType = SeriesChartType.Column;
            cot.Color = mau;
            cot.IsValueShownAsLabel = true;
            cot.Points.DataBindXY(ma, soLuong.ToArray());
        }

        private void Xuat()
        {
            using (var dialog = new SaveFileDialog {
                FileName = "KiemKe_" + ((phong.SelectedItem as PhongMayDTO)?.MaPhong ?? "TatCa") + "_" + DateTime.Now.ToString("yyyyMMdd"),
                Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf", AddExtension = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                bienBan.Xuat(dialog.FileName);
                MessageBox.Show(this, "Đã lưu biên bản tại " + dialog.FileName, Text);
            }
        }
    }
}
