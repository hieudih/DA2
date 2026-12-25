using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using QLTB.BLL;
using QLTB.DTO;

namespace QLTB.GUI
{
    internal sealed class BienBan
    {
        private readonly string[] tieuDe = { "STT", "Mã", "Tên thiết bị", "Loại", "Phòng", "Vị trí", "Ngày nhập", "Tình trạng", "Ghi chú" };
        private readonly List<ThietBiDTO> ds;
        private readonly string nguoiLap;
        private readonly string phamVi;
        public DateTime LucLap { get; } = DateTime.Now;
        public string TongHop { get; }
        private const string Ten = "BIÊN BẢN KIỂM KÊ THIẾT BỊ PHÒNG MÁY";

        public BienBan(string phong, List<ThietBiDTO> thietBi, string nguoi)
        {
            ds = thietBi;
            nguoiLap = nguoi;
            phamVi = phong + "    |    " + LucLap.ToString("dd/MM/yyyy HH:mm") + "    |    Người lập: " + nguoi;
            TongHop = string.Format("Tổng: {0} thiết bị     •     Tốt: {1}     •     Hỏng: {2}     •     Đang sửa: {3}",
                ds.Count, ds.Count(t => t.TrangThai == HangSo.ThietBiTot),
                ds.Count(t => t.TrangThai == HangSo.ThietBiHong), ds.Count(t => t.TrangThai == HangSo.ThietBiDangSua));
        }

        public void Xuat(string path)
        {
            PhienDangNhap.KiemTraQTV();
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".pdf") throw new NghiepVuException("Chọn tệp .xlsx hoặc .pdf.");
            string tam = Path.Combine(Path.GetDirectoryName(path), Guid.NewGuid().ToString("N") + ext);
            try
            {
                if (ext == ".xlsx") Excel(tam);
                else Pdf(tam);
                if (File.Exists(path)) File.Replace(tam, path, null);
                else File.Move(tam, path);
            }
            finally { if (File.Exists(tam)) File.Delete(tam); }
        }

        private string[] Dong(int i)
        {
            var t = ds[i];
            return new[] { (i + 1).ToString(), t.MaHienThi, t.TenTB, t.TenLoai, t.MaPhong, t.ViTri,
                t.NgayNhap.ToString("dd/MM/yyyy"), t.TrangThai, "" };
        }

        private void Excel(string path)
        {
            using (var book = new XLWorkbook())
            {
                var sheet = book.AddWorksheet("Kiểm kê");
                sheet.Style.Font.FontName = "Calibri";
                sheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("A1:I1").Merge().Value = Ten;
                sheet.Range("A2:I2").Merge().Value = phamVi;
                sheet.Range("A3:I3").Merge().Value = TongHop;
                sheet.Range("A1:I3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("A1").Style.Font.SetBold().Font.SetFontSize(16);
                sheet.Rows(1, 4).Height = 24;
                int[] rong = { 6, 13, 34, 19, 10, 15, 16, 16, 22 };
                for (int i = 0; i < tieuDe.Length; i++)
                {
                    sheet.Column(i + 1).Width = rong[i];
                    sheet.Cell(4, i + 1).Value = tieuDe[i];
                }
                var header = sheet.Range("A4:I4");
                header.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9EAF1");
                header.Style.Font.Bold = true;
                for (int i = 0; i < ds.Count; i++)
                {
                    int r = i + 5;
                    var values = Dong(i);
                    for (int c = 0; c < values.Length; c++) sheet.Cell(r, c + 1).Value = values[c];
                    sheet.Cell(r, 1).Value = i + 1;
                    sheet.Cell(r, 7).Value = ds[i].NgayNhap;
                    sheet.Cell(r, 7).Style.DateFormat.Format = "dd/MM/yyyy";
                    sheet.Row(r).Height = 21 * Math.Max(1, Math.Max((ds[i].TenTB.Length + 25) / 26, (ds[i].TenLoai.Length + 12) / 13));
                }
                int last = ds.Count + 4;
                var table = sheet.Range(4, 1, last, 9);
                table.Style.Alignment.WrapText = true;
                table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                table.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                if (ds.Count == 0) sheet.Range("A5:I5").Merge().Value = "Không có thiết bị trong phạm vi kiểm kê.";
                sheet.Range(last + 2, 1, last + 2, 4).Merge().Value = "Người lập biên bản";
                sheet.Range(last + 2, 6, last + 2, 9).Merge().Value = "Đại diện phòng máy";
                sheet.Range(last + 6, 1, last + 6, 4).Merge().Value = nguoiLap;
                sheet.Range(last + 2, 1, last + 6, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.SheetView.FreezeRows(4);
                sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                sheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
                sheet.PageSetup.FitToPages(1, 0);
                sheet.PageSetup.SetRowsToRepeatAtTop(1, 4);
                book.SaveAs(path);
            }
        }

        private void Pdf(string path)
        {
            using (var doc = new PrintDocument())
            using (var font = new Font("Arial", 9))
            using (var bold = new Font(font, FontStyle.Bold))
            using (var title = new Font("Arial", 14, FontStyle.Bold))
            using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!doc.PrinterSettings.IsValid)
                    throw new NghiepVuException("Cần bật Microsoft Print to PDF trên Windows để xuất PDF.");
                doc.PrinterSettings.PrintToFile = true;
                doc.PrinterSettings.PrintFileName = path;
                doc.PrintController = new StandardPrintController();
                doc.DefaultPageSettings.Landscape = true;
                doc.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
                var a4 = doc.PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p => p.Kind == PaperKind.A4);
                if (a4 != null) doc.DefaultPageSettings.PaperSize = a4;
                int index = 0, page = 0;
                doc.PrintPage += (s, e) =>
                {
                    var g = e.Graphics;
                    var r = e.MarginBounds;
                    int y = r.Top;
                    g.DrawString(Ten, title, Brushes.Black, new Rectangle(r.Left, y, r.Width, 30), center);
                    g.DrawString(phamVi, font, Brushes.Black, r.Left, y + 36);
                    g.DrawString(TongHop, bold, Brushes.Black, r.Left, y + 58);
                    g.DrawString("Trang " + (++page), font, Brushes.Black, r.Right - 80, y + 58);
                    y += 82;
                    int[] widths = { 5, 10, 23, 13, 7, 10, 11, 10, 11 };
                    for (int row = index - 1; row < ds.Count; row++)
                    {
                        bool heading = row < index;
                        var values = heading ? tieuDe : Dong(row);
                        var face = heading ? bold : font;
                        int h = 27;
                        for (int c = 0; c < values.Length; c++)
                            h = Math.Max(h, (int)Math.Ceiling(g.MeasureString(values[c], face, r.Width * widths[c] / 100 - 8).Height) + 10);
                        if (y + h > r.Bottom - 105) break;
                        int x = r.Left;
                        for (int c = 0; c < values.Length; c++)
                        {
                            int width = r.Width * widths[c] / 100;
                            if (heading) g.FillRectangle(Brushes.AliceBlue, x, y, width, h);
                            g.DrawRectangle(Pens.Gray, x, y, width, h);
                            g.DrawString(values[c], face, Brushes.Black, new Rectangle(x + 3, y, width - 6, h), center);
                            x += width;
                        }
                        y += h;
                        if (!heading) index++;
                    }
                    e.HasMorePages = index < ds.Count;
                    if (e.HasMorePages) return;
                    if (ds.Count == 0) g.DrawString("Không có thiết bị trong phạm vi kiểm kê.", font, Brushes.Black, r.Left, y + 2);
                    g.DrawString("Người lập biên bản", bold, Brushes.Black, r.Left + 95, y + 26);
                    g.DrawString("Đại diện phòng máy", bold, Brushes.Black, r.Right - 260, y + 26);
                    g.DrawString(nguoiLap, font, Brushes.Black, r.Left + 95, y + 84);
                };
                doc.Print();
            }
        }
    }
}
