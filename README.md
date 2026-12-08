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
- Visual Studio hỗ trợ .NET 8.
- .NET 8 SDK.

### Các bước thực hiện

1. Clone repository từ GitHub về máy tính.
2. Mở file Mini-Supmarket-leduyphong.sln bằng Visual Studio.
3. Restore NuGet Packages.
4. Build Solution để kiểm tra lỗi.
5. Cấu hình MiniSupermarket.API và MiniSupermarket.WinForms chạy đồng thời.
6. Nhấn F5 để khởi chạy chương trình.
7. Truy cập Swagger UI để kiểm tra các API.

### Địa chỉ API phát triển

- HTTPS: https://localhost:7146
- HTTP: http://localhost:5035
- Swagger UI: https://localhost:7146/swagger/index.html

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

## 11. LAB 2 – ĐĂNG NHẬP JWT VÀ PHÂN QUYỀN

- API dùng `AuthController` để xác thực tại `POST /api/auth/login` và cấp JWT có thời hạn 2 giờ.
- WinForms mở `FormLogin` khi khởi động. `SessionManager` giữ token và vai trò trong bộ nhớ. `ApiClientService` gắn Bearer token cho các yêu cầu CRUD và tìm kiếm.
- Admin và Cashier đều có thể xem, tìm, thêm và sửa nhóm hàng, khách hàng. Chỉ Admin được xóa. WinForms vô hiệu hóa các nút xóa với Cashier.
- API kiểm tra tên, số điện thoại, địa chỉ và điểm tích lũy của khách hàng khi thêm hoặc cập nhật.

### Chạy tại máy phát triển

1. Chạy `dotnet dev-certs https --trust` nếu Windows chưa tin cậy chứng chỉ phát triển.
2. Chạy `dotnet run --project MiniSupermarket.API --launch-profile https`.
3. Mở [Swagger UI](https://localhost:7146/swagger) hoặc chạy `dotnet run --project MiniSupermarket.WinForms` trong cửa sổ khác.
4. Đăng nhập bằng `admin` hoặc `cashier` với mật khẩu mẫu `123456`. Trên WinForms, mở **Khách hàng** từ màn hình quản lý nhóm hàng. Bấm **Đăng xuất** để đổi tài khoản.

Tài khoản mẫu chỉ hoạt động trong môi trường `Development`. Mặc định môi trường này tạo khóa ký mới mỗi khi API khởi động, nên cần đăng nhập lại sau khi khởi động lại API. Có thể cấu hình khóa riêng qua `JwtSettings__Secret` với ít nhất 32 byte UTF-8.

### Kiểm tra bằng Swagger

Dùng `POST /api/auth/login` để lấy trường `token`, sau đó bấm **Authorize** và dán JWT. Swagger tự thêm tiền tố `Bearer`.

| Thao tác | Tài khoản | Kết quả |
|---|---|---|
| GET /api/categories hoặc /api/customers | Chưa đăng nhập | 401 |
| GET /api/categories/staff-pos | Cashier hoặc Admin | 200 |
| GET /api/categories/admin-dashboard | Cashier | 403 |
| GET /api/categories/admin-dashboard | Admin | 200 |
| POST /api/customers với số điện thoại sai hoặc điểm âm | Cashier hoặc Admin | 400 |
| DELETE /api/customers/1 | Cashier | 403 |
| DELETE /api/customers/1 | Admin | 204 nếu khách hàng còn tồn tại |
