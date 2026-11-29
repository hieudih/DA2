namespace QLTB.GUI
{
    partial class frmQuanLyKTV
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
            this.dgvKTV = new System.Windows.Forms.DataGridView();
            this.colTenDangNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhaiDoiMatKhau = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.grpTaoMoi = new System.Windows.Forms.GroupBox();
            this.lblHoTenMoi = new System.Windows.Forms.Label();
            this.txtHoTenMoi = new System.Windows.Forms.TextBox();
            this.lblTenDangNhapMoi = new System.Windows.Forms.Label();
            this.txtTenDangNhapMoi = new System.Windows.Forms.TextBox();
            this.btnTao = new System.Windows.Forms.Button();
            this.btnKhoa = new System.Windows.Forms.Button();
            this.btnMoKhoa = new System.Windows.Forms.Button();
            this.btnDatLaiMatKhau = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKTV)).BeginInit();
            this.grpTaoMoi.SuspendLayout();
            this.SuspendLayout();
            this.dgvKTV.AllowUserToAddRows = false;
            this.dgvKTV.AllowUserToDeleteRows = false;
            this.dgvKTV.AllowUserToResizeRows = false;
            this.dgvKTV.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvKTV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKTV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDangNhap,
            this.colHoTen,
            this.colTrangThai,
            this.colPhaiDoiMatKhau});
            this.dgvKTV.Location = new System.Drawing.Point(16, 16);
            this.dgvKTV.MultiSelect = false;
            this.dgvKTV.Name = "dgvKTV";
            this.dgvKTV.ReadOnly = true;
            this.dgvKTV.RowHeadersVisible = false;
            this.dgvKTV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKTV.Size = new System.Drawing.Size(580, 388);
            this.dgvKTV.TabIndex = 0;
            this.dgvKTV.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKTV_CellFormatting);
            this.dgvKTV.SelectionChanged += new System.EventHandler(this.dgvKTV_SelectionChanged);
            this.colTenDangNhap.DataPropertyName = "TenDangNhap";
            this.colTenDangNhap.HeaderText = "Tên đăng nhập";
            this.colTenDangNhap.Name = "colTenDangNhap";
            this.colTenDangNhap.ReadOnly = true;
            this.colTenDangNhap.Width = 130;
            this.colHoTen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.Width = 100;
            this.colPhaiDoiMatKhau.DataPropertyName = "PhaiDoiMatKhau";
            this.colPhaiDoiMatKhau.HeaderText = "Phải đổi mật khẩu";
            this.colPhaiDoiMatKhau.Name = "colPhaiDoiMatKhau";
            this.colPhaiDoiMatKhau.ReadOnly = true;
            this.colPhaiDoiMatKhau.Width = 90;
            this.grpTaoMoi.Controls.Add(this.lblHoTenMoi);
            this.grpTaoMoi.Controls.Add(this.txtHoTenMoi);
            this.grpTaoMoi.Controls.Add(this.lblTenDangNhapMoi);
            this.grpTaoMoi.Controls.Add(this.txtTenDangNhapMoi);
            this.grpTaoMoi.Controls.Add(this.btnTao);
            this.grpTaoMoi.Location = new System.Drawing.Point(612, 10);
            this.grpTaoMoi.Name = "grpTaoMoi";
            this.grpTaoMoi.Size = new System.Drawing.Size(220, 190);
            this.grpTaoMoi.TabIndex = 1;
            this.grpTaoMoi.TabStop = false;
            this.grpTaoMoi.Text = "Tạo tài khoản KTV";
            this.lblHoTenMoi.AutoSize = true;
            this.lblHoTenMoi.Location = new System.Drawing.Point(12, 28);
            this.lblHoTenMoi.Name = "lblHoTenMoi";
            this.lblHoTenMoi.Size = new System.Drawing.Size(51, 19);
            this.lblHoTenMoi.TabIndex = 3;
            this.lblHoTenMoi.Text = "Họ tên";
            this.txtHoTenMoi.Location = new System.Drawing.Point(12, 50);
            this.txtHoTenMoi.MaxLength = 50;
            this.txtHoTenMoi.Name = "txtHoTenMoi";
            this.txtHoTenMoi.Size = new System.Drawing.Size(196, 25);
            this.txtHoTenMoi.TabIndex = 0;
            this.lblTenDangNhapMoi.AutoSize = true;
            this.lblTenDangNhapMoi.Location = new System.Drawing.Point(12, 84);
            this.lblTenDangNhapMoi.Name = "lblTenDangNhapMoi";
            this.lblTenDangNhapMoi.Size = new System.Drawing.Size(98, 19);
            this.lblTenDangNhapMoi.TabIndex = 4;
            this.lblTenDangNhapMoi.Text = "Tên đăng nhập";
            this.txtTenDangNhapMoi.Location = new System.Drawing.Point(12, 106);
            this.txtTenDangNhapMoi.MaxLength = 30;
            this.txtTenDangNhapMoi.Name = "txtTenDangNhapMoi";
            this.txtTenDangNhapMoi.Size = new System.Drawing.Size(196, 25);
            this.txtTenDangNhapMoi.TabIndex = 1;
            this.btnTao.Location = new System.Drawing.Point(12, 145);
            this.btnTao.Name = "btnTao";
            this.btnTao.Size = new System.Drawing.Size(196, 32);
            this.btnTao.TabIndex = 2;
            this.btnTao.Text = "Tạo tài khoản";
            this.btnTao.UseVisualStyleBackColor = true;
            this.btnTao.Click += new System.EventHandler(this.btnTao_Click);
            this.btnKhoa.Location = new System.Drawing.Point(612, 212);
            this.btnKhoa.Name = "btnKhoa";
            this.btnKhoa.Size = new System.Drawing.Size(220, 32);
            this.btnKhoa.TabIndex = 2;
            this.btnKhoa.Text = "Khóa tài khoản";
            this.btnKhoa.UseVisualStyleBackColor = true;
            this.btnKhoa.Click += new System.EventHandler(this.btnKhoa_Click);
            this.btnMoKhoa.Location = new System.Drawing.Point(612, 252);
            this.btnMoKhoa.Name = "btnMoKhoa";
            this.btnMoKhoa.Size = new System.Drawing.Size(220, 32);
            this.btnMoKhoa.TabIndex = 3;
            this.btnMoKhoa.Text = "Mở khóa tài khoản";
            this.btnMoKhoa.UseVisualStyleBackColor = true;
            this.btnMoKhoa.Click += new System.EventHandler(this.btnMoKhoa_Click);
            this.btnDatLaiMatKhau.Location = new System.Drawing.Point(612, 292);
            this.btnDatLaiMatKhau.Name = "btnDatLaiMatKhau";
            this.btnDatLaiMatKhau.Size = new System.Drawing.Size(220, 32);
            this.btnDatLaiMatKhau.TabIndex = 4;
            this.btnDatLaiMatKhau.Text = "Đặt lại mật khẩu";
            this.btnDatLaiMatKhau.UseVisualStyleBackColor = true;
            this.btnDatLaiMatKhau.Click += new System.EventHandler(this.btnDatLaiMatKhau_Click);
            this.btnXoa.Location = new System.Drawing.Point(612, 332);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(220, 32);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa tài khoản";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(612, 372);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(220, 32);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(848, 420);
            this.Controls.Add(this.dgvKTV);
            this.Controls.Add(this.grpTaoMoi);
            this.Controls.Add(this.btnKhoa);
            this.Controls.Add(this.btnMoKhoa);
            this.Controls.Add(this.btnDatLaiMatKhau);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmQuanLyKTV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý tài khoản kỹ thuật viên";
            this.Load += new System.EventHandler(this.frmQuanLyKTV_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKTV)).EndInit();
            this.grpTaoMoi.ResumeLayout(false);
            this.grpTaoMoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKTV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDangNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colPhaiDoiMatKhau;
        private System.Windows.Forms.GroupBox grpTaoMoi;
        private System.Windows.Forms.Label lblHoTenMoi;
        private System.Windows.Forms.TextBox txtHoTenMoi;
        private System.Windows.Forms.Label lblTenDangNhapMoi;
        private System.Windows.Forms.TextBox txtTenDangNhapMoi;
        private System.Windows.Forms.Button btnTao;
        private System.Windows.Forms.Button btnKhoa;
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.Button btnDatLaiMatKhau;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnDong;
    }
}
