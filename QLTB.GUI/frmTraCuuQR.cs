using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Windows.Forms;
using QLTB.BLL;
using QLTB.DTO;
using ZXing;
using ZXing.QrCode;

namespace QLTB.GUI
{
    internal class frmTraCuuQR : CuaSoSuCo
    {
        private readonly ComboBox ma=new ComboBox {Width=170,AutoCompleteMode=AutoCompleteMode.SuggestAppend,
            AutoCompleteSource=AutoCompleteSource.ListItems};
        private readonly PictureBox tem=new PictureBox {Width=178,Height=178,SizeMode=PictureBoxSizeMode.Zoom};
        private readonly Label thongTin=Nhan("");
        private readonly DataGridView dsPhieu=Bang(), lichSu=Bang();
        private readonly Button luu,inTem;
        private ThietBiDTO hienTai;

        public frmTraCuuQR() : base("Tra thiết bị (QR)",980,680)
        {
            var tim=Nut("Tra cứu",()=>Tra(ma.Text));
            luu=Nut("Lưu tem PNG",Luu);inTem=Nut("In tem",In);
            Hang(Thanh(Nhan("Mã thiết bị"),ma,tim,Nut("Đọc ảnh QR",DocAnh),luu,inTem));
            Hang(Thanh(tem,thongTin));
            Hang(Nhan("Phiếu báo hỏng"));Hang(dsPhieu,true);
            Hang(Nhan("Lịch sử sửa chữa"));Hang(lichSu,true);
            ThemCot(dsPhieu,"MaPhieu","Phiếu");
            ThemCot(dsPhieu,"NgayBao","Ngày báo","dd/MM/yyyy HH:mm");
            ThemCot(dsPhieu,"TrangThaiXuLy","Trạng thái");
            ThemCot(dsPhieu,"NguoiBao","Người báo");
            ThemCot(dsPhieu,"TenNguoiGhiNhan","Người ghi nhận");
            ThemCot(dsPhieu,"TenKTVXuLy","KTV xử lý");
            ThemCot(dsPhieu,"MoTa","Mô tả");
            ThemCot(lichSu,"MaPhieu","Phiếu");
            ThemCot(lichSu,"LanThu","Lần");
            ThemCot(lichSu,"TenKTV","Kỹ thuật viên");
            ThemCot(lichSu,"NgayBatDau","Bắt đầu","dd/MM/yyyy HH:mm");
            ThemCot(lichSu,"NgayHoanThanh","Hoàn thành","dd/MM/yyyy HH:mm");
            ThemCot(lichSu,"NoiDung","Nội dung");
            ThemCot(lichSu,"KetQua","Kết quả");
            AcceptButton=tim;
            ma.TextChanged+=(s,e)=> { if(hienTai!=null && ma.Text!=hienTai.MaHienThi) Xoa(); };
            Shown+=(s,e)=>Thu(()=> {
                Xoa(); PhienDangNhap.KiemTra();
                foreach(var t in new ThietBiBLL().TimKiem("",null,null,null,false,null)) ma.Items.Add(t.MaHienThi);
                ma.Focus();
            });
            FormClosed+=(s,e)=>tem.Image?.Dispose();
        }

        private void Xoa()
        {
            hienTai=null;thongTin.Text="";dsPhieu.DataSource=null;lichSu.DataSource=null;
            var cu=tem.Image;tem.Image=null;cu?.Dispose();
            luu.Enabled=inTem.Enabled=false;
        }

        private void Tra(string text)
        {
            Xoa();
            var t=suCo.TraCuuThietBi(text);
            var phieu=suCo.LayPhieuCuaThietBi(t.MaTB);
            var sua=suCo.LayLanSuaCuaThietBi(t.MaTB);
            ma.Text=t.MaHienThi;
            tem.Image=new BarcodeWriter {Format=BarcodeFormat.QR_CODE,
                Options=new QrCodeEncodingOptions {Width=320,Height=320,Margin=4}}.Write(t.MaHienThi);
            thongTin.Text=t.MaHienThi+" — "+t.TenTB+Environment.NewLine+"Loại: "+t.TenLoai+
                Environment.NewLine+"Phòng: "+t.MaPhong+" · "+t.ViTri+Environment.NewLine+
                "Trạng thái: "+t.TrangThai+Environment.NewLine+"Ngày nhập: "+t.NgayNhap.ToString("dd/MM/yyyy");
            NapBang(dsPhieu,phieu);NapBang(lichSu,sua);
            hienTai=t;luu.Enabled=inTem.Enabled=true;
        }

        private void DocAnh()
        {
            using(var f=new OpenFileDialog {Filter="Ảnh QR|*.png;*.jpg;*.jpeg;*.bmp"})
            {
                if(f.ShowDialog(this)!=DialogResult.OK) return;
                using(var bmp=new Bitmap(f.FileName))
                {
                    var reader=new BarcodeReader {AutoRotate=true};
                    reader.Options.PossibleFormats=new[]{BarcodeFormat.QR_CODE};
                    var result=reader.Decode(bmp);
                    if(result==null) throw new NghiepVuException("Không đọc được mã QR trong ảnh.");
                    Tra(result.Text);
                }
            }
        }

        private void Luu()
        {
            using(var f=new SaveFileDialog {Filter="Ảnh PNG|*.png",FileName=hienTai.MaHienThi+".png"})
                if(f.ShowDialog(this)==DialogResult.OK) tem.Image.Save(f.FileName,ImageFormat.Png);
        }

        private void In()
        {
            using(var doc=new PrintDocument())
            using(var dialog=new PrintDialog {Document=doc,UseEXDialog=true})
            {
                doc.DocumentName="Tem "+hienTai.MaHienThi;
                doc.PrintPage+=(s,e)=> {
                    var r=e.MarginBounds;
                    int size=Math.Min(150,Math.Min(r.Width,r.Height));
                    e.Graphics.DrawImage(tem.Image,r.X,r.Y,size,size);
                    e.Graphics.DrawString(hienTai.MaHienThi+" — "+hienTai.TenTB,Font,Brushes.Black,r.X,r.Y+size);
                };
                if(dialog.ShowDialog(this)==DialogResult.OK) doc.Print();
            }
        }
    }
}
