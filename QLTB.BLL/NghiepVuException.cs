using System;

namespace QLTB.BLL
{
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string thongBao) : base(thongBao) { }
    }

    public class TaiKhoanBiKhoaException : NghiepVuException
    {
        public TaiKhoanBiKhoaException() : base("Tài khoản đã bị khóa") { }

        public TaiKhoanBiKhoaException(string thongBao) : base(thongBao) { }
    }
}
