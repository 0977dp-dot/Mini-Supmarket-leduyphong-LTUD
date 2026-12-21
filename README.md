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
4. Restore NuGet Packages và chạy `dotnet ef database update --project MiniSupermarket.API -- --environment Development` để tạo/cập nhật schema.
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

Mật khẩu mẫu là `123456`.

- Admin: `admin`, `admin02`.
- Cashier: `cashier`, `cashier02` đến `cashier08`.
- Warehouse: `warehouse01` đến `warehouse05` (tài khoản `warehouse05` được seed ở trạng thái khóa, Admin có thể kích hoạt).
## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Duy Phong
- MSSV:2124110212
- Đề tài: Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng - Cửa hàng Bách hóa Xanh An Phước
- Công nghệ: ASP.NET Core Web API và Windows Forms

## Buổi 5 – ADO.NET, Stored Procedure và SqlTransaction

Migration Lab 5 tiếp tục schema và dữ liệu mẫu của Buổi 3, bao gồm 15 dòng mẫu mỗi bảng. Cột giá bán của Products là `SellingPrice`. Với khách vãng lai, `Orders.CustomerId` được phép NULL và không cộng điểm thưởng.

### API thực hành

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/ado-products/count` | Đếm sản phẩm bằng ExecuteScalar |
| PUT | `/api/ado-products/{id}/stock` | Cập nhật tồn kho bằng ExecuteNonQuery, body có stockQuantity |
| GET | `/api/ado-products` | Đọc danh sách bằng SqlDataReader |
| GET | `/api/ado-products/barcode/{barcode}` | Tra cứu mã vạch bằng SqlParameter |
| GET | `/api/ado-products/disconnected-cache` | Tải danh sách qua SqlDataAdapter và DataTable |
| GET | `/api/ado-products/filter-stock?minStock=50` | Lọc tồn kho dưới ngưỡng |
| GET | `/api/ado-products/category-counts` | Thống kê theo nhóm hàng bằng DataTable |
| POST | `/api/ado-products/rollback-demo/{id}` | Thử trừ kho rồi rollback |
| GET | `/api/reports/revenue-by-cashier` | Báo cáo doanh thu theo thu ngân |
| GET | `/api/reports/revenue-by-date-range?fromDate=2026-06-07&toDate=2026-06-07` | Doanh thu theo khoảng ngày, bao gồm ngày kết thúc |
| GET | `/api/reports/top-selling-products` | Top 5 mặt hàng bán chạy |
| POST | `/api/checkout` | Thanh toán, trừ kho và cộng điểm trong SqlTransaction |
| DELETE | `/api/checkout/cancel/{orderId}` | Hủy hóa đơn và hoàn trả tồn kho, điểm thưởng (Admin) |

Các stored procedure `dbo.sp_GetRevenueByCashier`, `dbo.sp_GetRevenueByDateRange` và `dbo.sp_GetTop5SellingProducts` được tạo khi áp dụng migration. API báo cáo dành cho Admin. Admin và Cashier có thể thực hiện thanh toán; tên thu ngân lấy từ JWT và đơn giá lấy trực tiếp từ SQL Server.

Ví dụ thanh toán với dữ liệu mẫu:

```json
{
  "customerId": 1,
  "items": [
    { "productId": 101, "quantity": 2 },
    { "productId": 105, "quantity": 3 }
  ]
}
```

Đăng nhập Admin hoặc Cashier, nhập JWT vào Swagger rồi gọi POST. Thử số lượng lớn hơn tồn kho (ví dụ 999) ở món thứ hai để kiểm tra rollback. Hóa đơn thành công có thể hủy qua API Admin để hoàn trả tồn kho và điểm thưởng. WinForms POS dùng API ADO.NET; màn hình báo cáo hiển thị dữ liệu từ stored procedure.

### Chạy bài tập Console ADO.NET

```powershell
dotnet run --project MiniSupermarket.AdoNetDemo -- count
dotnet run --project MiniSupermarket.AdoNetDemo -- list
dotnet run --project MiniSupermarket.AdoNetDemo -- stock 101 90
dotnet run --project MiniSupermarket.AdoNetDemo -- rollback 101
```

Lệnh stock ghi số lượng tồn kho được nhập; kiểm tra số lượng hiện tại trước khi chạy. Lệnh rollback chỉ mô phỏng giao dịch và hoàn tác.
