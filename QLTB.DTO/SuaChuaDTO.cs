using System;

namespace QLTB.DTO
{
    public class SuaChuaDTO
    {
        public int MaSC { get; set; }
        public int MaPhieu { get; set; }
        public int MaKTV { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public string NoiDung { get; set; }
        public string KetQua { get; set; }

        public int LanThu { get; set; }
        public string TenKTV { get; set; }
    }
}
