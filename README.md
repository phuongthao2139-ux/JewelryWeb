# LUMIERE Jewelry

Website bán trang sức online viết bằng ASP.NET MVC 5, gồm trang mua hàng cho khách và trang quản trị cho nhân viên.

## Tính năng

**Khách hàng**

- Xem sản phẩm theo 8 danh mục: nhẫn, dây chuyền, bông tai, vòng tay, đồng hồ, charm, lắc chân, trang sức nam
- Tìm kiếm theo từ khóa, lọc theo loại, chất liệu, thương hiệu
- Xem chi tiết sản phẩm, đánh giá sao và bình luận
- Đăng ký, đăng nhập, đăng xuất
- Giỏ hàng: thêm, sửa số lượng, xóa
- Đặt hàng, thanh toán khi nhận hàng (COD) hoặc chuyển khoản qua mã QR

**Quản trị**

- Thêm, sửa, ẩn sản phẩm; tìm theo tên, loại hoặc mã SKU
- Xem đơn hàng; duyệt, đánh dấu đã giao hoặc hủy nhiều đơn cùng lúc
- Thống kê doanh thu và số hóa đơn theo tháng

## Công nghệ

| Phần | Sử dụng |
|---|---|
| Backend | ASP.NET MVC 5.2.9, .NET Framework 4.7.2, C# |
| Dữ liệu | Entity Framework 6 (Database First), SQL Server |
| Giao diện | Razor, Bootstrap 5, jQuery 3.7, Font Awesome, Chart.js |
| Kiểm thử | NUnit (project `WebBanTS.Tests`) |

## Yêu cầu

- Visual Studio 2019 hoặc 2022, có workload **ASP.NET and web development**
- .NET Framework 4.7.2 Developer Pack
- SQL Server (bản Express là đủ) và SQL Server Management Studio

## Cài đặt và chạy

1. Mở `WebBanTS.sln` bằng Visual Studio.
2. Chuột phải vào Solution, chọn **Restore NuGet Packages**.
3. Chuẩn bị database tên `QL_BanTrangSuc`. Source code **chưa kèm script SQL**, cần restore từ file backup hoặc chạy script của nhóm.
4. Mở `Web.config`, tìm chuỗi kết nối `QL_BanTrangSucEntities` và đổi `data source` thành tên SQL Server trên máy bạn, ví dụ `.` hoặc `.\SQLEXPRESS`.
5. Đặt `WebBanTS` làm Startup Project, chọn **Rebuild** rồi nhấn **F5**.

Giao diện cần Internet để tải font và một số thư viện từ CDN.

## Đăng nhập

Cả nhân viên và khách dùng chung trang `/Account/Login`.

- **Quản trị:** tài khoản nằm trong bảng `tblNhanVien`
- **Khách hàng:** đăng ký tại `/Account/Register`, lưu trong bảng `tblKhachHang`

## Đường dẫn chính

| Đường dẫn | Trang |
|---|---|
| `/` | Trang chủ |
| `/Main/ProductDetails/{id}` | Chi tiết sản phẩm |
| `/GioHang` | Giỏ hàng |
| `/QuanLy` | Trang quản trị |
| `/QuanLy/QLSP` | Quản lý sản phẩm |
| `/QuanLyDH` | Quản lý đơn hàng |
| `/QuanLyDH/ThongkeDT` | Thống kê doanh thu |

## Trạng thái đơn hàng

```
Chờ xác nhận  ->  Đang xử lý  ->  Đã giao
      |                |
      +----> Đã hủy <--+
```

## Cấu trúc thư mục

```
WebBanTS.sln
WebBanTS/
├── Controllers/     Xử lý yêu cầu (Main, Account, GioHang, QuanLy, QuanLyDH)
├── Models/          Lớp dữ liệu cho giỏ hàng, đơn hàng, sản phẩm, thống kê
├── Views/           Giao diện Razor
├── Content/
│   ├── Css/         lumiere.css (trang khách), lumiere-admin.css (quản trị)
│   └── HinhAnh/     Logo, ảnh sản phẩm, mã QR
├── Scripts/         jQuery và thư viện JavaScript
├── BanTS.edmx       Mô hình Entity Framework
└── Web.config       Cấu hình và chuỗi kết nối
WebBanTS.Tests/      Unit test
```

## Hạn chế hiện tại

- Trang quản trị chưa kiểm tra quyền đăng nhập.
- Mật khẩu đang lưu dạng chữ thường, chưa mã hóa.
- Chưa có chức năng đánh dấu đơn đã thanh toán, nên thống kê doanh thu không tính các đơn đặt từ website.
- Thanh toán chuyển khoản dùng ảnh QR cố định, không tự xác nhận.
- Sửa sản phẩm chưa lưu thương hiệu, số lượng và mô tả.
- Thêm sản phẩm chưa hỗ trợ tải ảnh và chọn chất liệu.
- "Xem thêm" và bộ lọc vẫn hiển thị cả sản phẩm đã ẩn.
