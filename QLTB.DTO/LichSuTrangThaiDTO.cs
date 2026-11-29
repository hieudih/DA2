using System;

namespace QLTB.DTO
{
    public class LichSuTrangThaiDTO
    {
        public int MaLS { get; set; }
        public int MaTB { get; set; }
        public string TrangThaiCu { get; set; }
        public string TrangThaiMoi { get; set; }
        public DateTime ThoiGian { get; set; }
        public int MaND { get; set; }

        public string HoTen { get; set; }
    }
}
