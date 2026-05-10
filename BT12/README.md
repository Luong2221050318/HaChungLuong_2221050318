# Hệ Thống Quản Lý Kho Thiết Bị Điện Tử

Một ứng dụng web để quản lý kho thiết bị điện tử được xây dựng bằng ASP.NET Core MVC và Entity Framework Core.

## Tính Năng

- **Quản Lý Nhà Cung Cấp**: Các thao tác CRUD cho nhà cung cấp.
- **Quản Lý Loại Thiết Bị**: Các thao tác CRUD với chức năng tìm kiếm cho loại thiết bị.
- **Quản Lý Thiết Bị**: Các thao tác CRUD với chức năng tìm kiếm cho thiết bị.
- **Quản Lý Phiếu Nhập**: Quản lý phiếu nhập với nhiều chi tiết thiết bị (đơn giá, số lượng, thành tiền).
- **Quản Lý Phiếu Xuất**: Quản lý phiếu xuất với nhiều chi tiết thiết bị (đơn giá, số lượng, thành tiền).

## Công Nghệ Sử Dụng

- ASP.NET Core 8.0
- Entity Framework Core
- SQL Server (LocalDB)
- Bootstrap for UI

## Bắt Đầu

1. Đảm bảo bạn đã cài đặt .NET 8.0 SDK.
2. Sao chép kho lưu trữ.
3. Điều hướng đến thư mục dự án.
4. Chạy `dotnet restore` để khôi phục các gói.
5. Chạy `dotnet ef database update` để áp dụng các migration.
6. Run `dotnet run` to start the application.

## Thiết Lập Cơ Sở Dữ Liệu

Ứng dụng sử dụng SQL Server LocalDB. Cập nhật chuỗi kết nối trong `appsettings.json` nếu cần.

Để tạo và áp dụng migration:
```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Cấu Trúc Dự Án

- `Controllers/`: Bộ điều khiển MVC để xử lý các yêu cầu.
- `Models/`: Các mô hình thực thể và mô hình xem.
- `Views/`: Các khung nhìn Razor cho giao diện người dùng.
- `Data/`: Ngữ cảnh cơ sở dữ liệu và cấu hình.
- `wwwroot/`: Các tệp tĩnh (CSS, JS).

## Cách Sử Dụng

Điều hướng qua menu để quản lý nhà cung cấp, loại thiết bị, thiết bị, phiếu nhập và phiếu xuất.