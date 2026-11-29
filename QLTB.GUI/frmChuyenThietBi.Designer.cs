namespace QLTB.GUI
{
    partial class frmChuyenThietBi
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
            this.lblThietBi = new System.Windows.Forms.Label();
            this.lblViTriHienTai = new System.Windows.Forms.Label();
            this.lblViTriMoi = new System.Windows.Forms.Label();
            this.cboViTriMoi = new System.Windows.Forms.ComboBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.btnChuyen = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblThietBi.AutoSize = true;
            this.lblThietBi.Location = new System.Drawing.Point(16, 16);
            this.lblThietBi.Name = "lblThietBi";
            this.lblThietBi.Size = new System.Drawing.Size(60, 19);
            this.lblThietBi.TabIndex = 10;
            this.lblThietBi.Text = "Thiết bị:";
            this.lblViTriHienTai.AutoSize = true;
            this.lblViTriHienTai.Location = new System.Drawing.Point(16, 42);
            this.lblViTriHienTai.Name = "lblViTriHienTai";
            this.lblViTriHienTai.Size = new System.Drawing.Size(60, 19);
            this.lblViTriHienTai.TabIndex = 11;
            this.lblViTriHienTai.Text = "Đang ở:";
            this.lblViTriMoi.AutoSize = true;
            this.lblViTriMoi.Location = new System.Drawing.Point(16, 76);
            this.lblViTriMoi.Name = "lblViTriMoi";
            this.lblViTriMoi.Size = new System.Drawing.Size(76, 19);
            this.lblViTriMoi.TabIndex = 12;
            this.lblViTriMoi.Text = "Chuyển đến";
            this.cboViTriMoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboViTriMoi.FormattingEnabled = true;
            this.cboViTriMoi.Location = new System.Drawing.Point(16, 98);
            this.cboViTriMoi.Name = "cboViTriMoi";
            this.cboViTriMoi.Size = new System.Drawing.Size(428, 25);
            this.cboViTriMoi.TabIndex = 0;
            this.cboViTriMoi.SelectedIndexChanged += new System.EventHandler(this.cboViTriMoi_SelectedIndexChanged);
            this.lblKetQua.Location = new System.Drawing.Point(16, 134);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(428, 62);
            this.lblKetQua.TabIndex = 13;
            this.lblKetQua.Text = "";
            this.btnChuyen.Location = new System.Drawing.Point(232, 206);
            this.btnChuyen.Name = "btnChuyen";
            this.btnChuyen.Size = new System.Drawing.Size(100, 32);
            this.btnChuyen.TabIndex = 1;
            this.btnChuyen.Text = "Chuyển";
            this.btnChuyen.UseVisualStyleBackColor = true;
            this.btnChuyen.Click += new System.EventHandler(this.btnChuyen_Click);
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(344, 206);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 32);
            this.btnHuy.TabIndex = 2;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(460, 254);
            this.Controls.Add(this.lblThietBi);
            this.Controls.Add(this.lblViTriHienTai);
            this.Controls.Add(this.lblViTriMoi);
            this.Controls.Add(this.cboViTriMoi);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnChuyen);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChuyenThietBi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chuyển thiết bị trong phòng";
            this.Shown += new System.EventHandler(this.frmChuyenThietBi_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblThietBi;
        private System.Windows.Forms.Label lblViTriHienTai;
        private System.Windows.Forms.Label lblViTriMoi;
        private System.Windows.Forms.ComboBox cboViTriMoi;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Button btnChuyen;
        private System.Windows.Forms.Button btnHuy;
    }
}
