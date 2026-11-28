|---|---|---|
| GET | /api/customers | Lấy danh sách khách hàng |
| GET | /api/customers/{id} | Lấy khách hàng theo ID |
| GET | /api/customers/search?keyword=... | Tìm kiếm khách hàng |
| POST | /api/customers | Thêm khách hàng |
| PUT | /api/customers/{id} | Cập nhật khách hàng |
| DELETE | /api/customers/{id} | Xóa khách hàng |

## 6. CƠ CHẾ HOẠT ĐỘNG

Hệ thống sử dụng mô hình Client - Server:

1. Người dùng thao tác trên giao diện Windows Forms.
2. WinForms sử dụng HttpClient gửi yêu cầu HTTP đến Backend API.
3. Backend tiếp nhận và xử lý yêu cầu thông qua các Controller.
4. Dữ liệu được trả về dưới định dạng JSON.
5. WinForms nhận dữ liệu và hiển thị lên DataGridView.

## 7. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH

### Yêu cầu môi trường

- Windows.
- Visual Studio hỗ trợ .NET 9.
- .NET 9 SDK.

### Các bước thực hiện

1. Clone repository từ GitHub về máy tính.
2. Mở file Mini-SuperMarket-lethanhdinh.sln bằng Visual Studio.
3. Restore NuGet Packages.
4. Build Solution để kiểm tra lỗi.
5. Cấu hình MiniSupermarket.API và MiniSupermarket.WinForms chạy đồng thời.
6. Nhấn F5 để khởi chạy chương trình.
7. Truy cập Swagger UI để kiểm tra các API.

### Địa chỉ API phát triển

- HTTPS: https://localhost:7256
- HTTP: http://localhost:5082
- Swagger UI: https://localhost:7256/swagger/index.html

Lưu ý: Cổng chạy thực tế phụ thuộc vào cấu hình trong Properties/launchSettings.json.

## 8. LƯU Ý VỀ DỮ LIỆU

Trong phiên bản thực hành hiện tại, dữ liệu được lưu tạm bằng In-Memory List ở phía Backend.

Do đó:
- Không yêu cầu cài đặt cơ sở dữ liệu để chạy phiên bản hiện tại.
- Dữ liệu được sử dụng phục vụ thực hành các thao tác CRUD và tìm kiếm.
- Dữ liệu có thể trở về trạng thái mẫu ban đầu khi khởi động lại API.

## 9. KẾT LUẬN

Dự án MiniSupermarket giúp vận dụng kiến thức lập trình C#, xây dựng ASP.NET Core Web API, thiết kế giao diện Windows Forms và kết nối Client - Server thông qua HttpClient.

Thông qua đề tài, sinh viên thực hành được các thao tác CRUD, tìm kiếm dữ liệu, kiểm thử API bằng Swagger UI và trao đổi dữ liệu JSON giữa Backend và Frontend.

## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Duy Phong
- MSSV:2124110212
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms
