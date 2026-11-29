namespace QLTB.DTO
{
    public class LoaiThietBiDTO
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }

        public override string ToString()
        {
            return TenLoai;
        }
    }
}
