# 🩸 HỆ THỐNG QUẢN LÝ HOẠT ĐỘNG HIẾN MÁU NHÂN ĐẠO (BLOOD DONATE MANAGEMENT SYSTEM)

Ứng dụng Desktop chuyên nghiệp xây dựng trên nền tảng **C# / WPF / .NET 8**, áp dụng chuẩn kiến trúc **MVVM (Model - View - ViewModel)** kết hợp với tầng truy xuất dữ liệu **100% ADO.NET thuần** kết nối trực tiếp đến **Microsoft SQL Server**.

Tài liệu này được biên soạn chi tiết và dễ hiểu nhất, giúp bất kỳ ai (kể cả người mới bắt đầu học lập trình hoặc người dùng thông thường) cũng có thể hiểu rõ toàn bộ cấu trúc chương trình, cơ chế liên kết dữ liệu, các tiêu chuẩn y tế và cách vận hành hệ thống từ A đến Z.

---

## 📑 MỤC LỤC

1. [Giới thiệu tổng quan về chương trình](#1-giới-thiệu-tổng-quan-về-chương-trình)
2. [Các quy chuẩn y tế thực tế áp dụng trong phần mềm](#2-các-quy-chuẩn-y-tế-thực-tế-áp-dụng-trong-phần-mềm)
3. [Sơ đồ luồng dữ liệu & Kiến trúc phần mềm](#3-sơ-đồ-luồng-dữ-liệu--kiến-trúc-phần-mềm)
4. [Giải thích chi tiết cấu trúc thư mục & Từng thành phần Code](#4-giải-thích-chi-tiết-cấu-trúc-thư-mục--từng-thành-phần-code)
5. [Hướng dẫn cài đặt & Chạy chương trình từ A - Z](#5-hướng-dẫn-cài-đặt--chạy-chương-trình-từ-a---z)
6. [Danh sách tài khoản & Phân quyền hệ thống](#6-danh-sách-tài-khoản--phân-quyền-hệ-thống)
7. [Hướng dẫn chi tiết từng chức năng nghiệp vụ](#7-hướng-dẫn-chi-tiết-từng-chức-năng-nghiệp-vụ)
8. [Các biện pháp xử lý ngoại lệ & Bảo vệ hệ thống](#8-các-biện-pháp-xử-lý-ngoại-lệ--bảo-vệ-hệ-thống)
9. [Giải đáp thắc mắc & Xử lý lỗi thường gặp (FAQ)](#9-giải-đáp-thắc-mắc--xử-lý-lỗi-thường-gặp-faq)

---

## 1. GIỚI THIỆU TỔNG QUAN VỀ CHƯƠNG TRÌNH

Phần mềm **Quản Lý Hoạt Động Hiến Máu** là giải pháp số hóa toàn diện quy trình tiếp nhận, sàng lọc, quản lý kho máu và tôn vinh người hiến máu tình nguyện tại các Viện Huyết học, Bệnh viện đa khoa và Trung tâm truyền máu trên toàn quốc.

### Mục tiêu chính:
* **Tự động hóa quy trình nghiệp vụ:** Từ khâu tiếp nhận thông tin người hiến $\rightarrow$ Khám sàng lọc sinh hiệu $\rightarrow$ Thu nhận túi máu vào kho lưu trữ $\rightarrow$ Cấp phát giấy chứng nhận.
* **Bảo mật và toàn vẹn dữ liệu:** Sử dụng cơ chế Transaction của SQL Server để đảm bảo tính đồng bộ (ví dụ: khi nhận túi máu thì hồ sơ đăng ký tự động chuyển sang trạng thái "Đã hiến").
* **Giao diện hiện đại (Modern Healthcare UI):** Thiết kế trực quan, dễ thao tác cho nhân viên y tế, có thông báo trạng thái tự tắt sau 3 giây và điều hướng thông minh.

---

## 2. CÁC QUY CHUẨN Y TẾ THỰC TẾ ÁP DỤNG TRONG PHẦN MỀM

Hệ thống được thiết kế tuân thủ nghiêm ngặt theo **Thông tư 26/2013/TT-BYT** của Bộ Y tế Việt Nam về hướng dẫn hoạt động truyền máu:

| Tiêu chuẩn / Nghiệp vụ | Quy định Bộ Y tế (Thông tư 26/2013/TT-BYT) | Xử lý trong phần mềm |
| :--- | :--- | :--- |
| **Độ tuổi người hiến** | Từ **đủ 18 tuổi đến tối đa 65 tuổi**. | Hệ thống tính chính xác tuổi theo ngày sinh; chặn đăng ký nếu `< 18` hoặc `> 65` tuổi. |
| **Khoảng cách hiến máu** | Tối thiểu **12 tuần (84 ngày)** giữa 2 lần hiến máu toàn phần. | Tự động kiểm tra lịch sử hiến trước đó; từ chối và báo rõ số ngày cần đợi thêm. |
| **Giấy tờ tùy thân** | Bắt buộc CCCD (12 số) hoặc CMND (9 số). | Kiểm tra định dạng số CCCD và không cho phép trùng lặp giữa 2 người khác nhau. |
| **Huyết áp lâm sàng** | • Huyết áp tâm thu: **$100 - 159\text{ mmHg}$**<br>• Huyết áp tâm trương: **$60 - 99\text{ mmHg}$** | Bác sĩ nhập sinh hiệu; nếu huyết áp ngoài ngưỡng mà chọn "Đủ điều kiện", phần mềm sẽ cảnh báo và chặn lại. |
| **Nhịp tim** | Nhịp tim đều, tần số trong khoảng **$60 - 90\text{ lần/phút}$**. | Chặn các giá trị bất thường ngoài ngưỡng sinh lý an toàn. |
| **Huyết sắc tố (Hb)** | Nồng độ Hemoglobin tối thiểu **$\ge 12.0\text{ g/dL}$** ($120\text{ g/L}$). | Ngăn chặn nguy cơ thiếu máu; bắt buộc kết luận "Không đủ điều kiện" nếu $Hb < 12.0\text{ g/dL}$. |
| **Hạn sử dụng túi máu** | • Máu toàn phần / Hồng cầu: **35 - 42 ngày**<br>• Tiểu cầu: **5 ngày**<br>• Huyết tương đông lạnh: **1 năm** | Tự động tính hạn sử dụng và cảnh báo nổi bật các túi máu sắp hết hạn ($\le 7$ ngày). |

---

## 3. SƠ ĐỒ LUỒNG DỮ LIỆU & KIẾN TRÚC PHẦN MỀM

### 3.1. Mô hình kiến trúc 4 tầng (Clean MVVM + Pure ADO.NET)

```
┌─────────────────────────────────────────────────────────────┐
│                    VIEWS (Giao diện XAML)                   │
│      MainWindow, DashboardView, NguoiHienMauView, ...       │
└──────────────────────────────┬──────────────────────────────┘
                               │ Data Binding & Commands
┌──────────────────────────────▼──────────────────────────────┐
│                  VIEWMODELS (Tầng logic UI)                 │
│   BaseViewModel, MainViewModel, NguoiHienMauViewModel, ...  │
└──────────────────────────────┬──────────────────────────────┘
                               │ Gọi hàm xử lý nghiệp vụ
┌──────────────────────────────▼──────────────────────────────┐
│                 SERVICES (Tầng quy tắc nghiệp vụ)           │
│   NguoiHienMauService, KhamService, TuiMauService, ...      │
│   (Kiểm tra tuổi 18+, Khoảng cách 84 ngày, Transactions)    │
└──────────────────────────────┬──────────────────────────────┘
                               │ Gọi thực thi SQL
┌──────────────────────────────▼──────────────────────────────┐
│           DATA ACCESS LAYER (Tầng DAO & ADO.NET thuần)      │
│   DbConnectionFactory, DbHelper, NguoiHienMauDao, ...       │
│   (SqlCommand, SqlDataReader, Parameters chống SQL Injection)│
└──────────────────────────────┬──────────────────────────────┘
                               │ Kết nối Connection String
┌──────────────────────────────▼──────────────────────────────┐
│                DATABASE (Microsoft SQL Server)              │
│       Database BloodDonate: 9 bảng dữ liệu quan hệ          │
└─────────────────────────────────────────────────────────────┘
```

### 3.2. Luồng nghiệp vụ cốt lõi (Core Workflow)

1. **Đăng ký đợt hiến:** Người hiến đăng ký tham gia một đợt hiến máu $\rightarrow$ Trạng thái: `Đã đăng ký`.
2. **Khám sàng lọc:** Bác sĩ đo huyết áp, mạch, nồng độ Hb và tiền sử bệnh $\rightarrow$ Kết luận: `Đủ điều kiện` hoặc `Không đủ điều kiện`.
3. **Tiếp nhận túi máu:** Nhân viên y tế lấy máu vào túi chứa dung dịch chống đông $\rightarrow$ Hệ thống tự động tạo mã túi máu, chuyển trạng thái hồ sơ thành `Đã hiến` và cập nhật thể tích.
4. **Cấp giấy chứng nhận:** Hệ thống tự động tính số lần hiến tích lũy $\rightarrow$ In giấy chứng nhận hiến máu tình nguyện.

---

## 4. GIẢI THÍCH CHI TIẾT CẤU TRÚC THƯ MỤC & TỪNG THÀNH PHẦN CODE

```
BloodDonateManagement/
├── App.xaml / App.xaml.cs          # Khởi động ứng dụng, nạp theme màu sắc, bộ chuyển đổi (Converters)
├── appsettings.json                # Chứa chuỗi kết nối (Connection String) đến máy chủ SQL Server
├── AssemblyInfo.cs                 # Thông tin phiên bản và quyền hệ thống
├── BloodDonateManagement.csproj    # File cấu hình dự án .NET 8 và các thư viện NuGet (BCrypt, SqlClient)
│
├── Converters/                     # CÁC BỘ CHUYỂN ĐỔI DỮ LIỆU CHO GIAO DIỆN (WPF VALUE CONVERTERS)
│   ├── BooleanToVisibilityConverter.cs  # Chuyển đổi True/False thành Ẩn/Hiện trên giao diện
│   ├── ByteArrayToImageConverter.cs     # Chuyển đổi mảng byte VARBINARY từ SQL Server thành ảnh hiển thị
│   ├── ComparisonToBooleanConverter.cs  # So sánh chuỗi để làm sáng nút menu tương ứng
│   ├── InverseBooleanConverter.cs       # Đảo ngược giá trị True <-> False
│   ├── NullToVisibilityConverter.cs     # Ẩn hiện phần tử khi dữ liệu rỗng (Null)
│   ├── RoleToVisibilityConverter.cs     # Ẩn các menu quản trị nếu người dùng không phải là Admin
│   └── StatusToBrushConverter.cs        # Tự động tô màu badge trạng thái (Xanh lá: Đã hiến, Đỏ: Hết hạn, Vàng: Sắp hết hạn)
│
├── Data/                           # TẦNG TRUY XUẤT DỮ LIỆU (DATA ACCESS LAYER - DAO)
│   ├── DbConnectionFactory.cs      # Đọc chuỗi kết nối từ appsettings.json và mở kết nối SqlConnection
│   ├── DbHelper.cs                 # Xử lý an toàn dữ liệu Null và Parameter tránh lỗi SQL Injection
│   ├── SqlExceptionMapper.cs       # Chuyển mã lỗi khô khan của SQL Server thành thông báo tiếng Việt dễ hiểu
│   ├── Dao/                        # Chứa các lớp thực thi câu lệnh SQL qua ADO.NET thuần
│   │   ├── INguoiHienMauDao.cs / NguoiHienMauDao.cs     # Thêm, sửa, xóa, tìm kiếm người hiến máu
│   │   ├── IDangKyHienDao.cs / DangKyHienDao.cs         # Thao tác đăng ký hiến máu
│   │   ├── IKetQuaKhamDao.cs / KetQuaKhamDao.cs         # Lưu trữ kết quả khám thể lực
│   │   ├── ITuiMauDao.cs / TuiMauDao.cs                 # Quản lý kho túi máu
│   │   ├── IGiayChungNhanDao.cs / GiayChungNhanDao.cs   # Quản lý cấp giấy chứng nhận
│   │   ├── ICoSoTiepNhanDao.cs / CoSoTiepNhanDao.cs     # Quản lý danh mục bệnh viện/cơ sở
│   │   ├── INhanVienYTeDao.cs / NhanVienYTeDao.cs       # Quản lý bác sĩ / nhân viên y tế
│   │   └── ITaiKhoanDao.cs / TaiKhoanDao.cs             # Quản lý tài khoản đăng nhập
│   └── SqlQueries/                 # Chứa toàn bộ các câu lệnh SQL tĩnh (Parameterized Queries)
│       ├── NguoiHienMauQueries.cs
│       ├── DangKyQueries.cs
│       ├── KhamQueries.cs
│       ├── TuiMauQueries.cs
│       └── ...
│
├── Database/                       # SCRIPT CƠ SỞ DỮ LIỆU SQL SERVER
│   ├── BloodDonate.sql             # Script tạo database, 9 bảng và toàn bộ ràng buộc CHECK, UNIQUE, FOREIGN KEY
│   ├── SeedData.sql                # Dữ liệu mẫu cơ bản (Chỉ Admin Nguyễn Phúc Sang và 15 cơ sở)
│   └── SeedData1.sql               # Dữ liệu mẫu nâng cao đầy đủ mọi đợt hiến, hồ sơ khám, kho túi máu để test
│
├── Models/                         # CÁC LỚP ĐỐI TƯỢNG (DATA MODELS - ÁNH XẠ 1:1 BẢNG SQL)
│   ├── CoSoTiepNhan.cs             # Thông tin cơ sở tiếp nhận máu
│   ├── NguoiHienMau.cs             # Hồ sơ người hiến (Họ tên, CCCD, Ngày sinh, Nhóm máu, Rh, Hình ảnh)
│   ├── NhanVienYTe.cs              # Hồ sơ nhân viên y tế / Bác sĩ
│   ├── TaiKhoan.cs                 # Tài khoản, mật khẩu băm, vai trò (Admin / NhanVien)
│   ├── DotHienMau.cs               # Đợt hiến máu (Tên đợt, ngày bắt đầu, ngày kết thúc)
│   ├── DangKyHien.cs               # Hồ sơ đăng ký hiến máu
│   ├── KetQuaKham.cs               # Kết quả khám (Huyết áp, nhịp tim, nồng độ Hb, kết luận)
│   ├── TuiMau.cs                   # Túi máu (Mã túi, thể tích, ngày lấy, hạn sử dụng, trạng thái)
│   ├── GiayChungNhan.cs            # Giấy chứng nhận hiến máu tình nguyện
│   ├── DashboardSummary.cs         # Thống kê tổng hợp số liệu cho Dashboard
│   └── CurrentUserSession.cs       # Lưu thông tin phiên đăng nhập của người dùng hiện tại
│
├── Resources/                      # TÀI NGUYÊN GIAO DIỆN (THEME, ICONS, STYLES)
│   ├── Colors.xaml                 # Bảng màu chuẩn Y tế: Đỏ máu (#DC2626), Xanh dương (#0284C7), Xám hiện đại
│   ├── Icons.xaml                  # Các biểu tượng vector (Path Geometry) sắc nét không bị vỡ hình
│   └── Styles.xaml                 # Style tùy biến cho Button, TextBox, ComboBox, DataGrid, Card
│
├── Services/                       # TẦNG XỬ LÝ QUY TẮC NGHIỆP VỤ & GIAO DỊCH (BUSINESS LOGIC)
│   ├── AuthenticationService.cs    # Xử lý đăng nhập, kiểm tra mật khẩu và ghi nhận phiên làm việc
│   ├── PasswordHasher.cs           # Mã hóa mật khẩu bảo mật cao bằng thuật toán BCrypt
│   ├── NguoiHienMauService.cs      # Kiểm tra tuổi từ 18-65, định dạng CCCD, số điện thoại
│   ├── DangKyHienService.cs        # Kiểm tra khoảng cách an toàn 12 tuần (84 ngày), đợt kết thúc/hủy
│   ├── KhamService.cs              # Kiểm tra huyết áp/mạch/Hb và chạy SQL Transaction đồng bộ trạng thái
│   ├── TuiMauService.cs            # Kiểm tra hạn dùng túi máu và chạy SQL Transaction sang trạng thái Đã hiến
│   ├── GiayChungNhanService.cs     # Đếm số lần hiến máu lũy kế để in giấy chứng nhận
│   ├── DashboardService.cs         # Tổng hợp các chỉ số KPI phục vụ báo cáo trực quan
│   └── AppLogger.cs                # Tự động ghi nhật ký hoạt động và lỗi vào thư mục Logs/
│
├── ViewModels/                     # TẦNG VIEWMODEL (ĐIỀU KHIỂN VÀ XỬ LÝ DỮ LIỆU GIAO DIỆN)
│   ├── Common/                     # Các lớp nền tảng MVVM
│   │   ├── ObservableObject.cs     # Hỗ trợ thông báo cập nhật dữ liệu lên giao diện (INotifyPropertyChanged)
│   │   ├── BaseViewModel.cs        # Quản lý trạng thái tải (Loading), thông báo tự tắt sau 3 giây
│   │   ├── RelayCommand.cs         # Xử lý các sự kiện bấm nút đồng bộ
│   │   └── AsyncRelayCommand.cs    # Xử lý các sự kiện bấm nút bất đồng bộ (async/await) không đơ máy
│   ├── LoginViewModel.cs           # Xử lý logic màn hình đăng nhập
│   ├── MainViewModel.cs            # Điều phối chuyển đổi menu, phân quyền giao diện và cảnh báo túi máu
│   ├── DashboardViewModel.cs       # Xử lý dữ liệu bảng điều khiển tổng quan và click vào thẻ KPI
│   ├── NguoiHienMauViewModel.cs    # Quản lý người hiến, tải ảnh đại diện, tìm kiếm theo CCCD/tên
│   ├── DotHienMauViewModel.cs      # Quản lý danh sách đợt hiến máu
│   ├── DangKyHienViewModel.cs      # Quản lý đăng ký, lọc trạng thái, chuyển tiếp sang khám nhanh
│   ├── KetQuaKhamViewModel.cs      # Quản lý khám thể lực, nhập sinh hiệu
│   ├── TuiMauViewModel.cs          # Quản lý kho túi máu, lọc túi máu sắp hết hạn
│   ├── GiayChungNhanViewModel.cs   # Quản lý và in ấn giấy chứng nhận
│   ├── CoSoTiepNhanViewModel.cs    # Quản lý danh mục 15 cơ sở tiếp nhận máu
│   ├── NhanVienYTeViewModel.cs     # Quản lý danh sách bác sĩ/nhân viên y tế, tải ảnh đại diện
│   └── TaiKhoanViewModel.cs        # Quản lý tài khoản, phân quyền Admin/Nhân viên, đổi mật khẩu
│
└── Views/                          # TẦNG GIAO DIỆN NGƯỜI DÙNG (WPF XAML USER CONTROLS)
    ├── LoginWindow.xaml / .cs      # Cửa sổ đăng nhập sang trọng, bảo mật
    ├── MainWindow.xaml / .cs       # Giao diện chính chứa Sidebar bên trái và nội dung linh hoạt bên phải
    ├── Dashboard/DashboardView.xaml           # Bảng điều khiển KPI, biểu đồ cơ cấu máu, cảnh báo
    ├── NguoiHienMau/NguoiHienMauView.xaml     # Bảng dữ liệu người hiến, xem ảnh, lịch sử hiến máu
    ├── DotHienMau/DotHienMauView.xaml         # Bảng quản lý đợt hiến
    ├── DangKyHien/DangKyHienView.xaml         # Bảng danh sách đăng ký hiến máu
    ├── KetQuaKham/KetQuaKhamView.xaml         # Bảng kết quả khám sàng lọc
    ├── TuiMau/TuiMauView.xaml                 # Bảng quản lý kho túi máu
    ├── GiayChungNhan/GiayChungNhanView.xaml   # Bảng quản lý và xem trước mẫu in giấy chứng nhận
    ├── CoSoTiepNhan/CoSoTiepNhanView.xaml     # Danh mục bệnh viện / trung tâm huyết học
    ├── NhanVienYTe/NhanVienYTeView.xaml       # Danh mục bác sĩ / nhân viên y tế
    └── TaiKhoan/TaiKhoanView.xaml             # Quản lý danh sách tài khoản & phân quyền
```

---

## 5. HƯỚNG DẪN CÀI ĐẶT & CHẠY CHƯƠNG TRÌNH TỪ A - Z

Dù bạn là người chưa từng lập trình, chỉ cần thực hiện đúng theo các bước dưới đây là có thể chạy phần mềm thành công 100%:

### Bước 1: Chuẩn bị môi trường
1. Cài đặt **.NET 8.0 SDK** (Tải miễn phí từ trang chủ Microsoft).
2. Cài đặt **Microsoft SQL Server** (Bản Developer hoặc Express) và công cụ **SQL Server Management Studio (SSMS)**.
3. Cài đặt **Visual Studio 2022** (Chọn khối lượng công việc *.NET Desktop Development*).

---

### Bước 2: Tạo Cơ sở dữ liệu trong SQL Server
1. Mở phần mềm **SSMS** $\rightarrow$ Kết nối vào SQL Server của bạn.
2. Chọn **File $\rightarrow$ Open $\rightarrow$ File...** $\rightarrow$ Chọn file [`Database/BloodDonate.sql`](file:///c:/Users/hd.dat/Desktop/BloodDonateManagement/BloodDonateManagement/Database/BloodDonate.sql) $\rightarrow$ Nhấn **Execute (F5)** để tạo toàn bộ Database và 9 bảng.
3. Chọn tiếp file [`Database/SeedData1.sql`](file:///c:/Users/hd.dat/Desktop/BloodDonateManagement/BloodDonateManagement/Database/SeedData1.sql) $\rightarrow$ Nhấn **Execute (F5)** để nạp toàn bộ dữ liệu mẫu đầy đủ để kiểm tra hệ thống.

---

### Bước 3: Cấu hình kết nối Database trong phần mềm
Mở file `appsettings.json` trong thư mục `BloodDonateManagement` và kiểm tra dòng cấu hình:
```json
{
  "ConnectionStrings": {
    "BloodDonate": "Server=.;Database=BloodDonate;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
* Nếu máy bạn dùng tên Server riêng: Thay dấu chấm `.` bằng tên Server của bạn (ví dụ `DESKTOP-ABC\SQLEXPRESS` hoặc `localhost`).
* Nếu bạn dùng tài khoản SQL: `Server=.;Database=BloodDonate;User Id=sa;Password=MatKhauCuaBan;TrustServerCertificate=True;`

---

### Bước 4: Chạy phần mềm
* **Cách 1 (Bằng Visual Studio):** Mở file `BloodDonateManagement.slnx` $\rightarrow$ Nhấn phím **F5** (hoặc nút tam giác màu xanh **Start**).
* **Cách 2 (Bằng Terminal / Dòng lệnh):**
  ```powershell
  cd BloodDonateManagement
  dotnet run
  ```

---

## 6. DANH SÁCH TÀI KHOẢN & PHÂN QUYỀN HỆ THỐNG

Hệ thống cung cấp sẵn các tài khoản mẫu để bạn kiểm tra từng vai trò:

| Tên đăng nhập | Mật khẩu mặc định | Nhân viên / Bác sĩ đại diện | Vai trò | Quyền hạn |
| :--- | :--- | :--- | :--- | :--- |
| **`admin`** | `123456` | **Nguyễn Phúc Sang** | **Admin (Quản trị viên)** | **Toàn quyền:** Quản lý cơ sở tiếp nhận, quản lý bác sĩ/nhân sự, phân quyền tài khoản, thống kê toàn bộ và mọi nghiệp vụ y tế. |
| **`bs_tuan`** | `123456` | **BS.CKII. Trần Thanh Tuấn** | **NhanVien (Bác sĩ/Y tế)** | Thực hiện quy trình nghiệp vụ: Đăng ký hiến, Khám sàng lọc thể lực, Tiếp nhận kho túi máu, Cấp giấy chứng nhận. *(Ẩn các mục quản trị hệ thống)* |
| **`bs_lan`** | `123456` | **ThS.BS. Lê Thị Mai Lan** | **NhanVien** | Tương tự quyền nhân viên y tế. |
| **`dd_hang`** | `123456` | **CN. Đỗ Thị Thu Hằng** | **NhanVien** | Tương tự quyền nhân viên y tế. |
| **`ktv_dat`** | `123456` | **KTV. Vũ Quốc Đạt** | **NhanVien** | Tương tự quyền nhân viên y tế. |

> **Cơ chế bảo mật:** Mật khẩu được mã hóa một chiều bằng thuật toán **BCrypt** với Salt ngẫu nhiên. Không ai (kể cả quản trị viên Database) có thể giải mã xem được mật khẩu gốc.

---

## 7. HƯỚNG DẪN CHI TIẾT TỪNG CHỨC NĂNG NGHIỆP VỤ

### 1. Bảng điều khiển Tổng quan (Dashboard)
* **Thống kê 8 thẻ KPI quan trọng:** Tổng người hiến, tổng đợt hiến, tổng đăng ký, số người đã hiến thành công, số người đủ điều kiện khám, túi máu đang lưu trữ, túi máu sắp hết hạn ($\le 7$ ngày), túi máu đã hết hạn.
* **Điều hướng nhanh:** Bạn có thể nhấp trực tiếp vào bất kỳ thẻ KPI nào để chuyển ngay sang màn hình quản lý chi tiết tương ứng.
* **Biểu đồ cơ cấu nhóm máu:** Phân tích trực quan tỷ lệ % người hiến theo các nhóm máu O, A, B, AB.
* **Bảng cảnh báo hạn dùng túi máu:** Hiển thị tức thì các túi máu cần ưu tiên sử dụng trước.

### 2. Quản lý Người hiến máu (Donors)
* **Tra cứu thông minh:** Tìm kiếm nhanh theo Họ tên, Số CCCD/CMND (12 số), Số điện thoại, Email hoặc Địa chỉ.
* **Lọc đa tiêu chí:** Lọc theo nhóm máu (A, B, AB, O), yếu tố Rh (+, -), Giới tính.
* **Ảnh chân dung (Avatar):** Cho phép tải ảnh trực tiếp từ máy tính lên (lưu dạng nhị phân `VARBINARY(MAX)` vào SQL Server) và xem trước trực quan.
* **Lịch sử hiến máu:** Bấm icon *"Khám/Lịch sử"* để xem toàn bộ các lần hiến máu tình nguyện trước đây của người đó.

### 3. Quản lý Đợt hiến máu (Campaigns)
* Quản lý các chiến dịch hiến máu tình nguyện lớn (Lễ hội Xuân Hồng, Hành trình Đỏ,...).
* Theo dõi ngày bắt đầu, ngày kết thúc, cơ sở tổ chức và trạng thái (`Đang diễn ra`, `Sắp diễn ra`, `Đã kết thúc`, `Đã hủy`).

### 4. Quản lý Đăng ký hiến máu (Registrations)
* Tiếp nhận thông tin người đăng ký hiến máu theo từng đợt.
* **Tự động kiểm tra khoảng cách 12 tuần (84 ngày):** Ngăn chặn người hiến đăng ký quá sớm so với lần hiến gần nhất để đảm bảo an toàn sức khỏe.
* Nút thao tác nhanh: Chuyển thẳng hồ sơ sang bước Khám sàng lọc hoặc bước Nhận túi máu mà không cần nhập lại thông tin.

### 5. Quản lý Khám sàng lọc (Health Screening)
* Bác sĩ nhập các chỉ số sinh hiệu: Huyết áp tâm thu/tâm trương, Nhịp tim, Nồng độ huyết sắc tố Hb ($g/dL$).
* **Kiểm tra chuẩn Y tế:** Nếu các chỉ số vượt ngưỡng an toàn của Bộ Y tế, phần mềm sẽ không cho phép xác nhận "Đủ điều kiện" nhằm bảo vệ an toàn cho cả người hiến và người nhận máu.
* Khi lưu kết quả, hệ thống tự động cập nhật trạng thái hồ sơ đăng ký thành `Đủ điều kiện` hoặc `Không đủ điều kiện`.

### 6. Quản lý Kho túi máu (Blood Storage)
* Quản lý chi tiết từng túi máu trong kho: Mã túi, Nhóm máu, Yếu tố Rh, Loại chế phẩm (Máu toàn phần, Khối hồng cầu, Khối tiểu cầu, Huyết tương đông lạnh), Thể tích ($250\text{ml}, 350\text{ml}, 450\text{ml}$), Ngày lấy và Hạn sử dụng.
* Khi tạo túi máu thành công, hồ sơ đăng ký của người hiến sẽ tự động hoàn tất sang trạng thái `Đã hiến`.
* Bộ lọc túi máu sắp hết hạn ($\le 7$ ngày) và đã hết hạn giúp nhân viên kho xử lý kịp thời.

### 7. Quản lý Giấy chứng nhận (Certificates)
* Tự động đếm tổng số lần hiến máu lũy kế của người hiến để ghi nhận tôn vinh (lần 1, lần 2, lần 5, lần 10,...).
* **Tính năng In ấn chuyên nghiệp:** Hỗ trợ xem trước mẫu giấy chứng nhận trang trọng và gửi lệnh in trực tiếp ra máy in vật lý hoặc xuất file PDF.

### 8. Quản lý Cơ sở tiếp nhận (Facilities - Dành cho Admin)
* Quản lý danh mục các Viện, Bệnh viện tuyến Trung ương và Tỉnh/Thành phố tiếp nhận máu trên toàn quốc.

### 9. Quản lý Nhân viên y tế (Staff - Dành cho Admin)
* Quản lý hồ sơ bác sĩ, cử nhân xét nghiệm, điều dưỡng trưởng kèm ảnh thẻ chân dung.

### 10. Quản lý Tài khoản & Quyền (User Accounts - Dành cho Admin)
* Cấp phát tài khoản cho nhân viên y tế mới, phân quyền Admin hoặc Nhân viên, khóa/kích hoạt tài khoản và đổi mật khẩu an toàn.

---

## 8. CÁC BIỆN PHÁP XỬ LÝ NGOẠI LỆ & BẢO VỆ HỆ THỐNG

1. **Thông báo tự động ẩn sau 3 giây:** Mọi thông báo thành công hoặc thông báo tải dữ liệu ở thanh đáy giao diện sẽ tự động biến mất sau đúng 3 giây, kèm nút `X` để người dùng đóng nhanh bất cứ lúc nào.
2. **Chống lỗi trùng lặp (Unique Constraints):** Chặn hoàn toàn việc nhập trùng Số CCCD, Số điện thoại, Tên đăng nhập hoặc một người đăng ký 2 lần trong 1 đợt hiến.
3. **Bảo vệ toàn vẹn khóa ngoại (Foreign Key Protection):** Khi xóa một bản ghi đang có dữ liệu ràng buộc liên quan (ví dụ xóa Người hiến đã có lịch sử túi máu), hệ thống sẽ chặn lại và giải thích bằng tiếng Việt rõ ràng, không gây sập ứng dụng.
4. **Xử lý giao dịch nguyên tử (SQL Transactions):** Toàn bộ các quy trình liên chuỗi (Khám $\rightarrow$ Cập nhật đăng ký, Lấy máu $\rightarrow$ Nhập kho $\rightarrow$ Hoàn tất đăng ký) đều được đóng gói trong Transaction; nếu có sự cố mất điện hay lỗi mạng giữa chừng, toàn bộ thao tác sẽ tự động Rollback an toàn 100%.

---

## 9. GIẢI ĐÁP THẮC MẮC & XỬ LÝ LỖI THƯỜNG GẶP (FAQ)

### ❓ Lỗi 1: Không thể kết nối đến máy chủ SQL Server khi khởi động ứng dụng
* **Nguyên nhân:** Tên máy chủ trong file `appsettings.json` chưa đúng hoặc dịch vụ SQL Server trên máy bạn chưa được bật.
* **Cách khắc phục:** 
  1. Nhấn `Windows + R`, gõ `services.msc`, tìm dịch vụ `SQL Server (MSSQLSERVER)` hoặc `SQL Server (SQLEXPRESS)` và chọn **Start**.
  2. Mở file `appsettings.json` và sửa lại `Server=Tên_Server_Của_Bạn`.

### ❓ Lỗi 2: Báo lỗi "Người hiến máu chưa đủ 18 tuổi" hoặc "Chưa đủ khoảng cách 12 tuần"
* **Giải thích:** Đây là tính năng bảo vệ y tế theo đúng Thông tư 26/2013/TT-BYT của Bộ Y tế nhằm bảo vệ sức khỏe cộng đồng, không phải lỗi phần mềm. Vui lòng kiểm tra lại ngày sinh của người hiến hoặc ngày của lần hiến trước đó.

### ❓ Lỗi 3: Làm thế nào để đặt lại mật khẩu của tài khoản Admin?
* **Cách khắc phục:** Mở SSMS và chạy lệnh sau để đặt lại mật khẩu về `123456`:
  ```sql
  USE BloodDonate;
  UPDATE TaiKhoan SET MatKhau = '123456' WHERE TenDangNhap = 'admin';
  ```
  *(Khi bạn đăng nhập vào ứng dụng, hệ thống sẽ tự động băm lại mật khẩu thành mã BCrypt bảo mật).*

---

**© 2026 Blood Donate Management System - Phát triển trên nền tảng .NET 8 WPF & Microsoft SQL Server.**
