using System;

namespace QLTB.DTO
{
    public class LichSuDieuChuyenDTO
    {
        public int MaLSDC { get; set; }
        public int MaTB { get; set; }
        public int? MaMayCu { get; set; }
        public int? MaMayMoi { get; set; }
        public DateTime ThoiGian { get; set; }
        public int MaND { get; set; }

        public int? SoMayCu { get; set; }
        public int? SoMayMoi { get; set; }
        public string HoTen { get; set; }

        public string ViTriCu
        {
            get { return SoMayCu.HasValue ? "Máy " + SoMayCu.Value : ThietBiDTO.CapPhong; }
        }

        public string ViTriMoi
        {
            get { return SoMayMoi.HasValue ? "Máy " + SoMayMoi.Value : ThietBiDTO.CapPhong; }
        }
    }
}
