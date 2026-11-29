# Phần mềm quản lý thiết bị phòng máy thực hành

Đồ án học phần 2, mã đề 8141551.

Ứng dụng Windows Forms giúp quản trị viên (QTV) và kỹ thuật viên (KTV) quản lý phòng máy thực hành, máy tính trong từng phòng và thiết bị gắn với từng máy, kèm lịch sử trạng thái và lịch sử điều chuyển của thiết bị.

## Công nghệ

- C# Windows Forms, .NET Framework 4.8 (C# 7.3)
- SQL Server 2017 trở lên, truy cập bằng ADO.NET
- Mô hình 3 lớp GUI – BLL – DAL, dùng chung các lớp DTO

## Chức năng

| Chức năng | Người dùng | Trạng thái |
|---|---|---|
| Đăng nhập, đăng xuất, phân quyền theo vai trò | QTV, KTV | Đã xong |
| Đổi mật khẩu, sửa họ tên | QTV, KTV | Đã xong |
| Quản lý tài khoản KTV: tạo, khóa, mở khóa, đặt lại mật khẩu, xóa tài khoản chưa có lịch sử | QTV | Đã xong |
| Quản lý phòng máy | QTV (KTV chỉ xem) | Đã xong |
| Quản lý máy tính và cấu hình | QTV (KTV chỉ xem) | Đã xong |
| Quản lý thiết bị; chuyển và hoán đổi thiết bị trong phòng; xem lịch sử | QTV (KTV xem và chuyển) | Đã xong |
| Ghi nhận báo hỏng | KTV, QTV | Chưa làm |
| Xử lý sửa chữa | KTV | Chưa làm |
| Thống kê trạng thái thiết bị bằng biểu đồ | QTV | Chưa làm |
| Xuất biên bản kiểm kê Excel/PDF | QTV | Chưa làm |
| Tra cứu và in tem mã QR | QTV, KTV | Chưa làm |

## Cấu trúc thư mục

```
QLThietBiPhongMay/
├── Database/
│   ├── QLThietBiPhongMay.sql    tạo CSDL và dữ liệu mẫu
│   ├── KiemTraRangBuoc.sql      kiểm thử ràng buộc, tự hoàn tác sau khi chạy
│   └── DatLaiMatKhauQTV.sql     đặt lại mật khẩu quản trị viên
├── QLTB.DTO/                    lớp dữ liệu, hằng số trạng thái và vai trò
├── QLTB.DAL/                    truy vấn SQL (nơi duy nhất chứa SQL)
├── QLTB.BLL/                    quy tắc nghiệp vụ, phiên đăng nhập, băm mật khẩu
├── QLTB.GUI/                    các form, project khởi động
└── QLThietBiPhongMay.sln
```

Tham chiếu giữa các project: GUI → BLL, DTO; BLL → DAL, DTO; DAL → DTO. GUI không tham chiếu DAL.

## Cài đặt và chạy

1. Chuẩn bị: Windows, Visual Studio 2019 hoặc 2022 có workload **.NET desktop development**, .NET Framework 4.8, SQL Server 2017 trở lên (bản Express dùng được) và SQL Server Management Studio.
2. Tạo CSDL: mở `Database/QLThietBiPhongMay.sql` trong SSMS rồi chạy. Script sẽ **xóa CSDL QLThietBiPhongMay cũ nếu đã có** rồi tạo lại kèm dữ liệu mẫu.
3. Kiểm tra chuỗi kết nối `QLTB` trong `QLTB.GUI/App.config`. Mặc định là `Data Source=.` (instance mặc định, đăng nhập bằng tài khoản Windows). Nếu dùng SQL Server Express thì sửa thành `Data Source=.\SQLEXPRESS`.
4. Mở `QLThietBiPhongMay.sln`, chọn Build → Rebuild Solution, rồi chạy (F5). Project khởi động là `QLTB.GUI`.

## Tài khoản mẫu

| Tên đăng nhập | Mật khẩu | Vai trò | Ghi chú |
|---|---|---|---|
| admin | Admin@123 | QTV | |
| ktv.binh | Ktv@12345 | KTV | |
| ktv.cuong | Ktv@12345 | KTV | Phải đổi mật khẩu ở lần đăng nhập đầu |
| ktv.dung | Ktv@12345 | KTV | Tài khoản bị khóa, dùng để thử chức năng khóa |

Các mật khẩu trên chỉ dùng cho dữ liệu mẫu. Nếu quên mật khẩu QTV, chạy `Database/DatLaiMatKhauQTV.sql`: mật khẩu tạm là `Reset@2026` và hệ thống bắt đổi ở lần đăng nhập tiếp theo.

Chạy lại `QLThietBiPhongMay.sql` sẽ đưa dữ liệu về trạng thái mẫu ban đầu.
