# Blood Donate Management System (Hệ Thống Quản Lý Hoạt Động Hiến Máu)

Ứng dụng desktop quản lý toàn diện quy trình tiếp nhận, khám sàng lọc, lưu trữ kho túi máu và cấp phát giấy chứng nhận hiến máu tình nguyện, xây dựng trên nền tảng **C# / WPF (.NET 8)** và **Microsoft SQL Server**.

---

## Tính năng chính

- **Dashboard & Thống kê trực quan:** Hiển thị các chỉ số KPI tổng quan (người hiến, đợt hiến, lượt đăng ký, túi máu lưu trữ, túi máu sắp hết hạn ≤ 7 ngày / đã hết hạn), cơ cấu nhóm máu và xu hướng theo tháng; hỗ trợ điều hướng nhanh từ thẻ KPI.
- **Quản lý Người hiến máu:** Thêm, sửa, xóa, tìm kiếm đa tiêu chí (họ tên, CCCD, SĐT, email, địa chỉ), lọc theo nhóm máu/Rh/giới tính, lưu trữ ảnh chân dung (`VARBINARY(MAX)`), xem lịch sử hiến máu.
- **Quản lý Đợt hiến máu & Đăng ký hiến máu:** Theo dõi chiến dịch theo cơ sở tiếp nhận và trạng thái (`Sắp diễn ra`, `Đang diễn ra`, `Đã kết thúc`, `Đã hủy`); tự động kiểm tra điều kiện độ tuổi (18–65) và khoảng cách tối thiểu 12 tuần (84 ngày) giữa các lần hiến.
- **Khám sàng lọc thể lực:** Ghi nhận huyết áp, nhịp tim, nồng độ Hemoglobin (Hb) và kiểm tra ngưỡng an toàn y tế trước khi kết luận đủ/không đủ điều kiện.
- **Quản lý Kho túi máu & Nhật ký kho:** Quản lý chế phẩm máu (Máu toàn phần, Khối hồng cầu, Khối tiểu cầu, Huyết tương đông lạnh), thể tích, hạn sử dụng, cảnh báo túi máu sắp hết hạn và ghi nhận nhật ký biến động kho (`NhatKyKhoMau`).
- **Cấp phát & In Giấy chứng nhận:** Tự động đếm số lần hiến máu lũy kế, xem trước mẫu giấy chứng nhận và hỗ trợ in trực tiếp qua `PrintDialog`.
- **Quản trị & Phân quyền (RBAC):** Phân quyền `Admin` và `NhanVien` (bác sĩ, điều dưỡng, kỹ thuật viên) cho các danh mục Cơ sở tiếp nhận, Nhân viên y tế và Tài khoản.

---

## Kiến trúc & Kỹ thuật áp dụng

- **Nền tảng & UI:** C# 12, .NET 8 (`net8.0-windows`), **WPF** với mô hình **MVVM** (`BaseViewModel`, `RelayCommand`, `AsyncRelayCommand`), custom `ResourceDictionary` (`Colors.xaml`, `Icons.xaml`, `Styles.xaml`) và hệ thống `IValueConverter` (`StatusToBrushConverter`, `RoleToVisibilityConverter`, `ByteArrayToImageConverter`, ...).
- **Kiến trúc phân tầng:** `Views` (XAML) → `ViewModels` → `Services` (nghiệp vụ & validate) → `Data/Dao` (`IDao` interfaces + `BloodDonateDbContext`).
- **Truy xuất dữ liệu:** **Entity Framework Core 8** (`Microsoft.EntityFrameworkCore.SqlServer`) kết hợp ánh xạ SQL Server Scalar Functions (`[DbFunction]`), cấu hình trigger-aware (`HasTrigger`, `UseSqlOutputClause(false)`), và `Microsoft.Data.SqlClient`.
- **Cơ sở dữ liệu SQL Server:**
  - 10 bảng quan hệ (`CoSoTiepNhan`, `NguoiHienMau`, `NhanVienYTe`, `TaiKhoan`, `DotHienMau`, `DangKyHien`, `KetQuaKham`, `TuiMau`, `GiayChungNhan`, `NhatKyKhoMau`) với đầy đủ ràng buộc `PK`, `FK`, `UNIQUE`, `CHECK`.
  - 7 Non-clustered Indexes tối ưu truy vấn, 7 Scalar Functions (`fn_*`), 7 Views (`vw_*`), 5 Triggers (`trg_*` đồng bộ trạng thái & bảo vệ tài khoản Admin), và 7 Stored Procedures (`sp_*`).
- **Bảo mật & Độ tin cậy:**
  - Băm mật khẩu bằng **BCrypt** (`BCrypt.Net-Next`), tự động nâng cấp mật khẩu plaintext lên BCrypt hash khi đăng nhập (`AuthenticationService`).
  - Xử lý ngoại lệ toàn cục (`DispatcherUnhandledException`, `AppDomain.UnhandledException`), ánh xạ lỗi SQL sang thông báo tiếng Việt thân thiện (`SqlExceptionMapper`), và ghi log hệ thống (`AppLogger`).

---

## Cấu trúc thư mục

```text
BloodDonateManagement/
├── BloodDonateManagement.slnx
└── BloodDonateManagement/
    ├── App.xaml / App.xaml.cs          # Khởi tạo cấu hình, logger và global exception handler
    ├── appsettings.json                # Cấu hình chuỗi kết nối SQL Server & AppSettings
    ├── BloodDonateManagement.csproj    # Cấu hình .NET 8 WPF & NuGet packages
    ├── Converters/                     # WPF Value Converters (Visibility, Brush, Image, Role...)
    ├── Data/
    │   ├── BloodDonateDbContext.cs     # EF Core DbContext, Fluent API & DbFunction mappings
    │   ├── DbConnectionFactory.cs      # Đọc appsettings.json & khởi tạo kết nối
    │   ├── SqlExceptionMapper.cs       # Chuẩn hóa thông báo lỗi SQL Server
    │   └── Dao/                        # Các lớp DAO & Interfaces truy xuất dữ liệu
    ├── Database/
    │   ├── BloodDonate.sql             # Script tạo CSDL và 10 bảng quan hệ
    │   ├── StoredProcedures_Functions_Triggers.sql  # Index, Function, View, Trigger, SP
    │   └── SeedData.sql                # Dữ liệu mẫu (cơ sở, nhân viên, tài khoản, đợt hiến...)
    ├── Models/                         # Các entity & session models
    ├── Resources/                      # Colors, Vector Icons và Styles XAML
    ├── Services/                       # Tầng xử lý nghiệp vụ, BCrypt, logging
    ├── ViewModels/                     # ViewModels & Common MVVM helpers
    └── Views/                          # Cửa sổ & UserControls theo từng phân hệ
```

---

## Hướng dẫn cài đặt & Chạy dự án

### 1. Yêu cầu môi trường
- **.NET 8.0 SDK**
- **Microsoft SQL Server** (Developer hoặc Express) & **SSMS**
- **Visual Studio 2022** (workload *.NET Desktop Development*) hoặc .NET CLI

### 2. Khởi tạo Cơ sở dữ liệu
Mở **SSMS** và thực thi lần lượt các script trong thư mục `BloodDonateManagement/Database/`:
1. `BloodDonate.sql` — Tạo database `BloodDonate` và 10 bảng dữ liệu.
2. `StoredProcedures_Functions_Triggers.sql` — Tạo Indexes, Functions, Views, Triggers và Stored Procedures.
3. `SeedData.sql` — Nạp dữ liệu mẫu ban đầu.

### 3. Cấu hình chuỗi kết nối
Cập nhật chuỗi kết nối trong `BloodDonateManagement/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "BloodDonate": "Server=.;Database=BloodDonate;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Chạy ứng dụng
- **Visual Studio:** Mở `BloodDonateManagement.slnx` và nhấn `F5`.
- **CLI:**
  ```powershell
  cd BloodDonateManagement
  dotnet run
  ```

### Tài khoản mẫu
| Tên đăng nhập | Mật khẩu | Vai trò |
| :--- | :--- | :--- |
| `admin` | `123456` | `Admin` |
| `bs_tuan`, `bs_lan`, `dd_hang`, `ktv_dat` | `123456` | `NhanVien` |

*(Mật khẩu mẫu sẽ được tự động băm sang BCrypt ở lần đăng nhập đầu tiên.)*
