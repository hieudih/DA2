using System;
using System.Drawing;
using System.Windows.Forms;
using QLTB.BLL;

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
            return new DataGridView {AutoGenerateColumns=false,Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,
                AllowUserToDeleteRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,RowHeadersVisible=false};
        }

        protected static void ThemCot(DataGridView grid, string thuocTinh, string tieuDe, string dinhDang=null)
        {
            var cot=new DataGridViewTextBoxColumn {DataPropertyName=thuocTinh,Name=thuocTinh,HeaderText=tieuDe};
            if(dinhDang!=null) cot.DefaultCellStyle.Format=dinhDang;
            grid.Columns.Add(cot);
        }

        protected static void NapBang(DataGridView grid, object ds)
        {
            grid.DataSource=ds;
            grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
    }
}
