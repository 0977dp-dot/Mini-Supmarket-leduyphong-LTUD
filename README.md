# MiniSupermarket System (Client - Server)

Hệ thống quản lý bán lẻ & tồn kho siêu thị mini xây dựng theo kiến trúc **ASP.NET Core Web API** (`MiniSupermarket.API`) và **Windows Forms .NET** (`MiniSupermarket.WinForms`) giao tiếp qua `HttpClient` và JSON.

## Cấu trúc dự án
- `MiniSupermarket.API`: Backend RESTful API (`CategoriesController`, `CustomersController`) lưu dữ liệu tạm In-Memory và kiểm thử trên Swagger UI.
- `MiniSupermarket.WinForms`: Ứng dụng desktop (`FormCategoryManagement`, `FormCustomerManagement`) gọi API bất đồng bộ (`async/await`) với `System.Net.Http.Json`.

## Chức năng đã hoàn thành
- **Quản lý Nhóm hàng (`Categories`)**: Xem danh sách, thêm, sửa, xóa, tìm kiếm theo từ khóa.
- **Quản lý Khách hàng (`Customers`)**: Xem danh sách, thêm mới (kiểm tra trùng số điện thoại trả `409 Conflict`), cập nhật điểm tích lũy & hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`), xóa, tìm kiếm theo tên hoặc số điện thoại.

## Hướng dẫn chạy
1. Mở file `Mini-Supmarket-leduyphong.sln` bằng Visual Studio.
2. Chuột phải vào Solution → **Configure Startup Projects...** → chọn **Multiple startup projects** → đặt cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start**.
3. Đảm bảo `BaseAddress` trong WinForms khớp port HTTPS của `MiniSupermarket.API` rồi nhấn `F5`.
