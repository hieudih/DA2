using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    internal class CuaSoSuCo : Form
    {
        protected readonly SuCoBLL suCo = new SuCoBLL();
        protected readonly TableLayoutPanel khung = new TableLayoutPanel {
            Dock=DockStyle.Fill, ColumnCount=1, Padding=new Padding(12), AutoScroll=true
        };

        protected CuaSoSuCo(string title, int width, int height)
        {
            Text=title;
            ClientSize=new Size(width,height);
            MinimumSize=new Size(Math.Min(width,680),Math.Min(height,460));
            StartPosition=FormStartPosition.CenterParent;
            Controls.Add(khung);
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        }

        protected void Hang(Control c, bool gian=false)
        {
            int row=khung.RowStyles.Count;
            khung.RowCount=row+1;
            khung.RowStyles.Add(gian ? new RowStyle(SizeType.Percent,100) : new RowStyle(SizeType.AutoSize));
            khung.Controls.Add(c,0,row);
        }

        protected static Label Nhan(string text)
        {
            return new Label {Text=text,AutoSize=true,Margin=new Padding(4,6,4,3)};
        }

        protected Button Nut(string text, Action click)
        {
            var b=new Button {Text=text,AutoSize=true,MinimumSize=new Size(90,28)};
            b.Click+=(s,e)=>Thu(click);
            return b;
        }

        protected void Thu(Action action)
        {
            try { action(); }
            catch(Exception ex) { if(XuLyLoi.HienThi(ex)) Close(); }
        }

        protected static FlowLayoutPanel Thanh(params Control[] controls)
        {
            var panel=new FlowLayoutPanel {Dock=DockStyle.Fill,AutoSize=true};
            panel.Controls.AddRange(controls);
            return panel;
        }

        protected static DataGridView Bang()
        {
            return new DataGridView {Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,
                AllowUserToDeleteRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,RowHeadersVisible=false};
        }

        protected static void NapBang(DataGridView grid, DataTable rows)
        {
            grid.DataSource=rows;
            string[] cot={"MaPhieu","MaTB","TenTB","MaPhong","NgayBao","TrangThaiXuLy","NguoiBao","NguoiGhiNhan",
                "MoTa","MaSC","KyThuatVien","NgayBatDau","NgayHoanThanh","NoiDung","KetQua"};
            string[] ten={"Phiếu","Mã thiết bị","Tên thiết bị","Phòng","Ngày báo","Trạng thái","Người báo","Người ghi nhận",
                "Mô tả","Lần sửa","Kỹ thuật viên","Bắt đầu","Hoàn thành","Nội dung","Kết quả"};
            for(int i=0;i<cot.Length;i++)
                if(grid.Columns.Contains(cot[i])) grid.Columns[cot[i]].HeaderText=ten[i];
            if(grid.Columns.Contains("LanDangMo")) grid.Columns["LanDangMo"].Visible=false;
            if(grid.Columns.Contains("MaTB")) grid.Columns["MaTB"].DefaultCellStyle.Format="'TB'0000";
        }
    }

    internal class frmBaoHong : CuaSoSuCo
    {
        private readonly ComboBox thietBi=new ComboBox {Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList};
        private readonly TextBox nguoiBao=new TextBox {Dock=DockStyle.Top,MaxLength=50};
        private readonly TextBox moTa=new TextBox {Dock=DockStyle.Fill,Multiline=true,MaxLength=500,ScrollBars=ScrollBars.Vertical};

        public frmBaoHong() : base("Ghi nhận báo hỏng",680,350)
        {
            Hang(Nhan("Thiết bị")); Hang(thietBi);
            Hang(Nhan("Người báo (nếu có)")); Hang(nguoiBao);
            Hang(Nhan("Mô tả sự cố")); Hang(moTa,true);
            Hang(Thanh(Nut("Lập phiếu",Luu)));
            thietBi.Format+=(s,e)=> {
                var t=e.ListItem as ThietBiDTO;
                if(t!=null) e.Value=t.MaHienThi+" — "+t.TenTB+" · "+t.MaPhong+" · "+t.ViTri+" · "+t.TrangThai;
            };
            thietBi.FormattingEnabled=true;
            Shown+=(s,e)=>Thu(()=> {
                PhienDangNhap.KiemTra();
                thietBi.DataSource=new ThietBiBLL().TimKiem("",null,null,null,false,null);
                thietBi.SelectedIndex=-1;
            });
        }

        private void Luu()
        {
            var t=thietBi.SelectedItem as ThietBiDTO;
            if(t==null) throw new NghiepVuException("Vui lòng chọn thiết bị.");
            int id=suCo.BaoHong(t.MaTB,nguoiBao.Text,moTa.Text);
            MessageBox.Show(this,"Đã lập phiếu số "+id+" cho "+t.MaHienThi+".",Text);
            Close();
        }
    }

    internal class frmPhieuSuaChua : CuaSoSuCo
    {
        private readonly DataGridView phieu=Bang(), lichSu=Bang();
        private readonly TextBox noiDung=new TextBox {Width=270,MaxLength=500};
        private readonly TextBox ketQua=new TextBox {Width=270,MaxLength=500};
        private readonly ComboBox trangThai=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Width=155};
        private readonly Button nhan,luu;
        private bool dangNap;
        private DataRowView Chon { get { return phieu.CurrentRow?.DataBoundItem as DataRowView; } }

        public frmPhieuSuaChua() : base("Phiếu báo hỏng và sửa chữa",1040,610)
        {
            nhan=Nut("Tiếp nhận sửa",TiepNhan); luu=Nut("Ghi kết quả",GhiKetQua);
            Hang(Thanh(Nut("Tải lại",()=>Nap(null)),nhan));
            Hang(phieu,true); Hang(Nhan("Các lần sửa của phiếu đang chọn")); Hang(lichSu,true);
            trangThai.Items.AddRange(new object[]{HangSo.PhieuHoanThanh,HangSo.PhieuKhongSuaDuoc,HangSo.PhieuDangXuLy});
            trangThai.SelectedIndex=0;
            if(!PhienDangNhap.LaQTV)
            {
                Hang(Thanh(Nhan("Nội dung sửa"),noiDung,Nhan("Kết quả thực tế"),ketQua));
                Hang(Thanh(Nhan("Trạng thái sau lần sửa"),trangThai,luu));
            }
            nhan.Visible=!PhienDangNhap.LaQTV;
            phieu.SelectionChanged+=(s,e)=> { if(!dangNap) Thu(ChiTiet); };
            Shown+=(s,e)=>Thu(()=>Nap(null));
        }

        private void Nap(int? id)
        {
            dangNap=true;
            try {
                NapBang(phieu,suCo.DanhSach());
                if(id.HasValue)
                    foreach(DataGridViewRow r in phieu.Rows)
                        if((int)r.Cells["MaPhieu"].Value==id.Value) { phieu.CurrentCell=r.Cells[0];break; }
            } finally { dangNap=false; }
            ChiTiet();
        }

        private void ChiTiet()
        {
            var r=Chon;
            nhan.Enabled=false;luu.Enabled=false;
            noiDung.Clear();ketQua.Clear();trangThai.SelectedIndex=0;lichSu.DataSource=null;
            if(r==null) return;
            NapBang(lichSu,suCo.LichSu((int)r["MaPhieu"],null));
            nhan.Enabled=(string)r["TrangThaiXuLy"]==HangSo.PhieuChoXuLy;
            luu.Enabled=(string)r["TrangThaiXuLy"]==HangSo.PhieuDangXuLy && r["LanDangMo"]!=DBNull.Value;
        }

        private void TiepNhan()
        {
            int id=(int)Chon["MaPhieu"];
            suCo.TiepNhan(id); Nap(id);
        }

        private void GhiKetQua()
        {
            var r=Chon;
            int id=(int)r["MaPhieu"];
            suCo.GhiKetQua(id,(int)r["LanDangMo"],noiDung.Text,ketQua.Text,(string)trangThai.SelectedItem);
            Nap(id);
        }
    }
}
