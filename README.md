## REST API chính

Các endpoint nghiệp vụ yêu cầu JWT Bearer, ngoại trừ đăng nhập.

| HTTP | Endpoint | Mô tả |
|---|---|---|
| POST | `/api/auth/login` | Đăng nhập, nhận JWT |
| GET, POST | `/api/categories` | Danh sách / tạo nhóm hàng |
| GET, PUT, DELETE | `/api/categories/{id}` | Xem / sửa / xóa nhóm hàng |
| GET | `/api/categories/search?keyword=...` | Tìm nhóm hàng |
| GET | `/api/products`, `/api/products/{id}` | Danh sách / xem sản phẩm |
| GET | `/api/products/barcode/{barcode}` | Tra cứu sản phẩm theo mã vạch |
| POST, PUT, DELETE | `/api/products[/{id}]` | Tạo / sửa / xóa sản phẩm |
| GET, POST | `/api/customers` | Danh sách / thêm khách hàng |
| GET, PUT, DELETE | `/api/customers/{id}` | Xem / sửa / xóa khách hàng |
| GET | `/api/customers/search?keyword=...` | Tìm khách hàng |
| GET, POST | `/api/orders`, `/api/orders/checkout` | Danh sách đơn hàng / thanh toán |
| GET | `/api/orders/{id}` | Xem đơn hàng và chi tiết |
| GET, POST, PUT, DELETE | `/api/users[/{id}]` | Quản lý tài khoản (Admin) |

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
- .NET 8 SDK và SQL Server.

### Các bước thực hiện

1. Clone repository từ GitHub về máy tính.
2. Mở file `Mini-Supmarket-leduyphong.sln` bằng Visual Studio.
3. Cấu hình `ConnectionStrings:DefaultConnection` trỏ đến SQL Server của bạn.
4. Restore NuGet Packages và chạy `dotnet ef database update --project MiniSupermarket.API --startup-project MiniSupermarket.API` để tạo/cập nhật schema.
5. Build Solution để kiểm tra lỗi.
6. Cấu hình MiniSupermarket.API và MiniSupermarket.WinForms chạy đồng thời.
7. Nhấn F5 để khởi chạy chương trình.
8. Truy cập Swagger UI để kiểm tra các API.

### Địa chỉ API phát triển

- HTTPS: https://localhost:7146
- HTTP: http://localhost:5035
- Swagger UI: https://localhost:7146/swagger/index.html

Lưu ý: Cổng chạy thực tế phụ thuộc vào cấu hình trong `MiniSupermarket.API/Properties/launchSettings.json`.

## 8. LƯU Ý VỀ DỮ LIỆU

Backend sử dụng SQL Server thông qua Entity Framework Core. Các thay đổi schema và dữ liệu mẫu được quản lý bằng EF Core migrations; cần chạy migration trước lần khởi động đầu tiên. Chuỗi kết nối được cấu hình tại `ConnectionStrings:DefaultConnection` (không đưa thông tin xác thực thật vào source control).

## 9. KẾT LUẬN

Đề tài vận dụng kiến trúc RESTful Web API trong ứng dụng quản lý bán hàng: tài nguyên được biểu diễn qua endpoint, thao tác bằng HTTP method, dữ liệu trao đổi JSON và được lưu trữ bằng SQL Server thông qua Entity Framework Core. WinForms đóng vai trò client tiêu thụ API; JWT và RBAC bảo vệ các nghiệp vụ theo vai trò.


## Buổi 4: Kiến trúc WinForms Shell & Phân quyền RBAC (Bách hóa Xanh An Phước)

### 1. Kiến trúc Single-Form Shell (`FormMainShell`)
- **`panelSidebar`** (`Dock = Left`, `Width = 230`): Thanh điều hướng chức năng bên trái, tự động ẩn/hiện nút theo vai trò đăng nhập và làm nổi bật nút đang chọn (`HighlightActiveButton`).
- **`panelTopHeader`** (`Dock = Top`, `Height = 60`): Hiển thị tiêu đề màn hình nghiệp vụ (`lblTitle`) và thông tin nhân viên/vai trò (`lblUserInfo`).
- **`panelMainContent`** (`Dock = Fill`): Vùng nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`).

### 2. Danh sách các Form con động (Child Forms)
- `FormPOS`: Màn hình bán hàng quầy thu ngân (quét mã vạch, giỏ hàng, tính tiền thừa, thanh toán).
- `FormCategoryManagement`: Quản lý danh mục nhóm hàng.
- `FormProductManagement`: Quản lý sản phẩm, giá bán & tồn kho.
- `FormCustomerManagement`: Quản lý khách hàng thành viên & tích điểm.
- `FormQuickReport`: Báo cáo doanh thu & hiệu suất ca bán (kèm kiểm tra phân quyền cấp Action).
- `FormUserManagement`: Quản trị tài khoản nhân viên & phân quyền hệ thống.

### 3. Bảng phân quyền 3 vai trò (RBAC)
| Vai trò (`Role`) | Form khởi chạy mặc định | Các Form được cấp phép mở |
|---|---|---|
| **Admin** | `FormCategoryManagement` | Toàn quyền (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` |

### 4. Tài khoản kiểm thử
Tất cả tài khoản mẫu đều sử dụng mật khẩu ban đầu `123456`.

| STT | Username | Họ và tên | Vai trò |
|---|---|---|---|
| 1 | `admin01` | Nguyễn Quản Trị | Admin |
| 2 | `admin02` | Trần Giám Đốc | Admin |
| 3 | `cashier01` | Lê Thu Ngân | Cashier |
| 4 | `cashier02` | Phạm Bán Hàng | Cashier |
| 5 | `cashier03` | Hoàng Thu Ngân | Cashier |
| 6 | `cashier04` | Vũ Thị Quầy | Cashier |
| 7 | `cashier05` | Đỗ Bán Lẻ | Cashier |
| 8 | `ware01` | Ngô Quản Kho | Warehouse |
| 9 | `ware02` | Bùi Kiểm Kê | Warehouse |
| 10 | `ware03` | Dương Thủ Kho | Warehouse |
| 11 | `ware04` | Lý Nhập Hàng | Warehouse |
| 12 | `admin_backup` | Đặng Hỗ Trợ | Admin |
| 13 | `cashier06` | Hồ Ca Chiều | Cashier |
| 14 | `ware05` | Trương Vận Chuyển | Warehouse |
| 15 | `supervisor` | Mai Giám Sát | Admin |

## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Duy Phong
- MSSV:2124110212
- Đề tài: Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng - Cửa hàng Bách hóa Xanh An Phước
- Công nghệ: ASP.NET Core Web API và Windows Forms