namespace QLTB.DTO
{
    public class PhongMayDTO
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int SoMayToiDa { get; set; }
        public string TrangThai { get; set; }

        public int SoMayDangDung { get; set; }

        public override string ToString()
        {
            return MaPhong + " - " + TenPhong;
        }
    }
}
