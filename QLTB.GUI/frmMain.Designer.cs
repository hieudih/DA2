namespace QLTB.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongTinTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLyKTV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNgan1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhongMay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMayTinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThietBi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSuCo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoHong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuSuaChua = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKiemKe = new System.Windows.Forms.ToolStripMenuItem();
            this.statusChinh = new System.Windows.Forms.StatusStrip();
            this.lblNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.menuChinh.SuspendLayout();
            this.statusChinh.SuspendLayout();
            this.SuspendLayout();
            this.menuChinh.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuChinh.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuSuCo,
            this.mnuBaoCao});
            this.menuChinh.Location = new System.Drawing.Point(0, 0);
            this.menuChinh.Name = "menuChinh";
            this.menuChinh.Size = new System.Drawing.Size(2000, 44);
            this.menuChinh.TabIndex = 0;
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThongTinTaiKhoan,
            this.mnuDoiMatKhau,
            this.mnuQuanLyKTV,
            this.mnuNgan1,
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(135, 36);
            this.mnuHeThong.Text = "Hệ thống";
            this.mnuThongTinTaiKhoan.Name = "mnuThongTinTaiKhoan";
            this.mnuThongTinTaiKhoan.Size = new System.Drawing.Size(376, 44);
            this.mnuThongTinTaiKhoan.Text = "Thông tin tài khoản";
            this.mnuThongTinTaiKhoan.Click += new System.EventHandler(this.mnuThongTinTaiKhoan_Click);
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(376, 44);
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            this.mnuQuanLyKTV.Name = "mnuQuanLyKTV";
            this.mnuQuanLyKTV.Size = new System.Drawing.Size(376, 44);
            this.mnuQuanLyKTV.Text = "Quản lý kỹ thuật viên";
            this.mnuQuanLyKTV.Click += new System.EventHandler(this.mnuQuanLyKTV_Click);
            this.mnuNgan1.Name = "mnuNgan1";
            this.mnuNgan1.Size = new System.Drawing.Size(373, 6);
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(376, 44);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(376, 44);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPhongMay,
            this.mnuMayTinh,
            this.mnuThietBi});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(144, 36);
            this.mnuDanhMuc.Text = "Danh mục";
            this.mnuPhongMay.Name = "mnuPhongMay";
            this.mnuPhongMay.Size = new System.Drawing.Size(268, 44);
            this.mnuPhongMay.Text = "Phòng máy";
            this.mnuPhongMay.Click += new System.EventHandler(this.mnuPhongMay_Click);
            this.mnuMayTinh.Name = "mnuMayTinh";
            this.mnuMayTinh.Size = new System.Drawing.Size(268, 44);
            this.mnuMayTinh.Text = "Máy tính";
            this.mnuMayTinh.Click += new System.EventHandler(this.mnuMayTinh_Click);
            this.mnuThietBi.Name = "mnuThietBi";
            this.mnuThietBi.Size = new System.Drawing.Size(268, 44);
            this.mnuThietBi.Text = "Thiết bị";
            this.mnuThietBi.Click += new System.EventHandler(this.mnuThietBi_Click);
            this.mnuSuCo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaoHong,
            this.mnuPhieuSuaChua,
            this.mnuTraCuu});
            this.mnuSuCo.Name = "mnuSuCo";
            this.mnuSuCo.Size = new System.Drawing.Size(93, 36);
            this.mnuSuCo.Text = "Sự cố";
            this.mnuBaoHong.Name = "mnuBaoHong";
            this.mnuBaoHong.Size = new System.Drawing.Size(449, 44);
            this.mnuBaoHong.Text = "Ghi nhận báo hỏng";
            this.mnuBaoHong.Click += new System.EventHandler(this.mnuBaoHong_Click);
            this.mnuPhieuSuaChua.Name = "mnuPhieuSuaChua";
            this.mnuPhieuSuaChua.Size = new System.Drawing.Size(449, 44);
            this.mnuPhieuSuaChua.Text = "Phiếu báo hỏng và sửa chữa";
            this.mnuPhieuSuaChua.Click += new System.EventHandler(this.mnuPhieuSuaChua_Click);
            this.mnuTraCuu.Name = "mnuTraCuu";
            this.mnuTraCuu.Size = new System.Drawing.Size(449, 44);
            this.mnuTraCuu.Text = "Tra cứu thiết bị (QR)";
            this.mnuTraCuu.Click += new System.EventHandler(this.mnuTraCuu_Click);
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThongKe,
            this.mnuKiemKe});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(118, 36);
            this.mnuBaoCao.Text = "Báo cáo";
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(441, 44);
            this.mnuThongKe.Text = "Thống kê trạng thái thiết bị";
            this.mnuThongKe.Click += new System.EventHandler(this.mnuThongKe_Click);
            this.mnuKiemKe.Name = "mnuKiemKe";
            this.mnuKiemKe.Size = new System.Drawing.Size(441, 44);
            this.mnuKiemKe.Text = "Biên bản kiểm kê";
            this.mnuKiemKe.Click += new System.EventHandler(this.mnuKiemKe_Click);
            this.statusChinh.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblNguoiDung});
            this.statusChinh.Location = new System.Drawing.Point(0, 1158);
            this.statusChinh.Name = "statusChinh";
            this.statusChinh.Padding = new System.Windows.Forms.Padding(2, 0, 28, 0);
            this.statusChinh.Size = new System.Drawing.Size(2000, 42);
            this.statusChinh.TabIndex = 1;
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Size = new System.Drawing.Size(148, 32);
            this.lblNguoiDung.Text = "Người dùng:";
            this.lblChaoMung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChaoMung.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblChaoMung.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblChaoMung.Location = new System.Drawing.Point(0, 44);
            this.lblChaoMung.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblChaoMung.Name = "lblChaoMung";
            this.lblChaoMung.Size = new System.Drawing.Size(2000, 1114);
            this.lblChaoMung.TabIndex = 2;
            this.lblChaoMung.Text = "HỆ THỐNG QUẢN LÝ THIẾT BỊ PHÒNG MÁY THỰC HÀNH";
            this.lblChaoMung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChaoMung.Click += new System.EventHandler(this.lblChaoMung_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2000, 1200);
            this.Controls.Add(this.lblChaoMung);
            this.Controls.Add(this.statusChinh);
            this.Controls.Add(this.menuChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MainMenuStrip = this.menuChinh;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thiết bị phòng máy thực hành";
            this.menuChinh.ResumeLayout(false);
            this.menuChinh.PerformLayout();
            this.statusChinh.ResumeLayout(false);
            this.statusChinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuThongTinTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyKTV;
        private System.Windows.Forms.ToolStripSeparator mnuNgan1;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuPhongMay;
        private System.Windows.Forms.ToolStripMenuItem mnuMayTinh;
        private System.Windows.Forms.ToolStripMenuItem mnuThietBi;
        private System.Windows.Forms.ToolStripMenuItem mnuSuCo;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoHong;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuSuaChua;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuu;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuKiemKe;
        private System.Windows.Forms.StatusStrip statusChinh;
        private System.Windows.Forms.ToolStripStatusLabel lblNguoiDung;
        private System.Windows.Forms.Label lblChaoMung;
    }
}
