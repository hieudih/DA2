# Quản lý thiết bị phòng máy thực hành

Đồ án học phần 2 · Mã đề **8141551** · Lớp **K4718-CNTT1**  
Khoa Công nghệ Thông tin, Trường Đại học Công nghiệp Việt – Hung  
Giảng viên hướng dẫn **Ngô Thị Lan**

Ứng dụng Windows Forms giúp quản trị viên và kỹ thuật viên theo dõi từng thiết bị theo mã tài sản, phòng và vị trí lắp đặt. Khi một thiết bị được chuyển máy hoặc đưa đi sửa, người dùng có thể tra lại lịch sử bằng mã QR.

**[Báo cáo Word](BaoCao/Bao_cao_DAHP2_8141551.docx)** · [Bảng ca kiểm thử](Test%20case%20phòng%20máy.xlsx) · [Cài đặt](#cài-đặt) · [Chạy thử](#chạy-thử)

![Biểu đồ trạng thái thiết bị theo phòng trên dữ liệu mẫu](docs/anh/thong-ke.png)

## Chức năng và phân quyền

| Chức năng | Quản trị viên (QTV) | Kỹ thuật viên (KTV) |
| --- | --- | --- |
| Đăng nhập, đăng xuất và đổi mật khẩu | Có | Có |
| Màn hình tổng quan | Số thiết bị tốt, hỏng, đang sửa và phiếu đang mở | Phiếu chờ xử lý, đang sửa, cần nhận lại và phiếu đang mở |
| Tạo, khóa, mở khóa và đặt lại mật khẩu tài khoản KTV | Có | Không |
| Quản lý phòng, máy tính và hồ sơ thiết bị | Xem, thêm, sửa, xóa theo điều kiện | Xem |
| Chuyển hoặc hoán đổi thiết bị trong cùng phòng, xem lịch sử | Có | Có |
| Lập phiếu báo hỏng và tra cứu phiếu | Có | Có |
| Tiếp nhận sửa chữa và ghi kết quả | Chỉ theo dõi | Thực hiện |
| Tra cứu bằng mã, máy quét hoặc ảnh QR, lưu và in tem | Có | Có |
| Thống kê theo phòng, xuất biên bản Excel hoặc PDF | Có | Không |

## Cài đặt

Chuẩn bị Windows, Visual Studio 2022 với **.NET desktop development**, .NET Framework 4.8 Developer Pack, SQL Server 2017 trở lên và SQL Server Management Studio (SSMS). SQL Server Express cũng dùng được.

> [!WARNING]
> [Script khởi tạo](Database/QLThietBiPhongMay.sql) **xóa cơ sở dữ liệu QLThietBiPhongMay nếu đã tồn tại** rồi tạo lại dữ liệu mẫu. Chỉ chạy trên máy chủ thử nghiệm mới. Nếu đã có cơ sở dữ liệu của nhóm, bỏ qua bước 1.

1. Trong SSMS, kết nối máy chủ thử nghiệm, mở `Database/QLThietBiPhongMay.sql` và chạy bằng **F5**.
2. Kiểm tra kết nối `QLTB` trong [App.config](QLTB.GUI/App.config). Mặc định ứng dụng dùng tài khoản Windows và SQL Server trên máy cục bộ. Với SQL Server Express, đổi `Data Source=.` thành `Data Source=.\SQLEXPRESS`.
3. Mở [QLThietBiPhongMay.sln](QLThietBiPhongMay.sln) bằng Visual Studio. Chọn **Restore NuGet Packages** để tải ClosedXML 0.104.2 và ZXing.Net 0.16.11 cùng các thư viện phụ thuộc.
4. Nhấp chuột phải vào **QLTB.GUI**, chọn **Set as Startup Project**, sau đó chọn **Build → Rebuild Solution** và nhấn **F5**.

### Chạy không cần Visual Studio

Sau khi build, chạy [DongGoi/DongGoi.bat](DongGoi/DongGoi.bat) để tạo tệp `DongGoi/QLTB_ChayThu.zip`. Trên máy cần chạy thử, giải nén tệp này và mở `ChayThu.bat`. Tệp `.bat` tự tìm SQL Server (2016 trở lên, bản Express hoặc LocalDB đều được), tạo cơ sở dữ liệu riêng `QLThietBiPhongMay_Demo` rồi mở phần mềm.

Để xuất PDF, bật **Microsoft Print to PDF** trong Windows. Xuất Excel dùng ClosedXML và không yêu cầu cài Microsoft Excel.

## Chạy thử

Các tài khoản dưới đây chỉ dùng với dữ liệu mẫu trên máy thử nghiệm. Hãy thay mật khẩu trước khi sử dụng với dữ liệu thực.

| Tài khoản | Mật khẩu mẫu | Vai trò và trạng thái |
| --- | --- | --- |
| `admin` | `Admin@123` | QTV |
| `ktv.binh` | `Ktv@12345` | KTV |
| `ktv.cuong` | `Ktv@12345` | KTV, phải đổi mật khẩu lần đầu |
| `ktv.dung` | `Ktv@12345` | KTV đã bị khóa |

1. Đăng nhập bằng tài khoản QTV và mở **Báo cáo → Thống kê trạng thái thiết bị**. Dữ liệu mẫu ban đầu có 6 phòng, 59 thiết bị tốt, 2 hỏng và 2 đang sửa.
2. Mở **Báo cáo → Biên bản kiểm kê**, chọn A101 rồi xuất Excel hoặc PDF. Cả hai tệp phải có 16 thiết bị. Thử lại với C302 để kiểm tra trường hợp phòng trống.
3. Đăng nhập bằng `ktv.binh` và mở **Sự cố → Tra cứu thiết bị (QR)**. Nhập mã `TB0006` để xem hồ sơ. Tài khoản này không có menu Báo cáo.

![Danh sách kiểm kê phòng A101 trước khi xuất tệp](docs/anh/kiem-ke.png)

## Cấu trúc dự án

Ứng dụng dùng C# và ADO.NET theo mô hình ba lớp. Giao diện gọi tầng nghiệp vụ, tầng nghiệp vụ truy cập SQL Server qua tầng dữ liệu. Các lớp dùng chung đối tượng truyền dữ liệu trong QLTB.DTO.

| Thư mục | Nội dung |
| --- | --- |
| [QLTB.GUI](QLTB.GUI/) | Giao diện Windows Forms, biểu đồ, mã QR và xuất biên bản |
| [QLTB.BLL](QLTB.BLL/) | Phân quyền, phiên đăng nhập và quy tắc nghiệp vụ |
| [QLTB.DAL](QLTB.DAL/) | Truy vấn tham số và giao dịch SQL |
| [QLTB.DTO](QLTB.DTO/) | Đối tượng dữ liệu và hằng số |
| [Database](Database/) | Khởi tạo 9 bảng, tạo dữ liệu mẫu, kiểm tra ràng buộc và đặt lại mật khẩu QTV |
| [DongGoi](DongGoi/) | Tạo bản chạy thử không cần Visual Studio |
| [BaoCao](BaoCao/) | Báo cáo Word |

## Kiểm thử

[Script kiểm tra ràng buộc](Database/KiemTraRangBuoc.sql) thử 13 tình huống vi phạm rồi hoàn tác giao dịch. [Bảng ca kiểm thử](Test%20case%20phòng%20máy.xlsx) liệt kê 124 ca kiểm thử chức năng: 123 ca đạt, 1 ca chưa chạy là in tem QR ra giấy rồi quét lại, vì cần máy in.

## Nhóm thực hiện

| Sinh viên | Mã sinh viên | Phần mềm |
| --- | --- | --- |
| Phạm Trung Hiếu | 2300352 | Khung chương trình 3 lớp; đăng nhập, tài khoản, phân quyền; báo hỏng và sửa chữa |
| Trần Đình Hiếu | 2300968 | Cơ sở dữ liệu và dữ liệu mẫu; phòng máy, máy tính; thống kê, biên bản kiểm kê |
| Hoàng Trung Hiếu | 2300632 | Quản lý, chuyển và hoán đổi thiết bị; tra cứu, in tem mã QR |
