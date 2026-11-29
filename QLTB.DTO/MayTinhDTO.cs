namespace QLTB.DTO
{
    public class MayTinhDTO
    {
        public int MaMay { get; set; }
        public string MaPhong { get; set; }
        public int SoMay { get; set; }
        public string CPU { get; set; }
        public string RAM { get; set; }
        public string OCung { get; set; }
        public string HeDieuHanh { get; set; }
        public string TrangThai { get; set; }

        public int SoThietBi { get; set; }

        public override string ToString()
        {
            return "Máy " + SoMay;
        }
    }
}
