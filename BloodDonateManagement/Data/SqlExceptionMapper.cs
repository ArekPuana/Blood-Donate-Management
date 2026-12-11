using System;
using Microsoft.Data.SqlClient;

namespace BloodDonateManagement.Data
{
    public static class SqlExceptionMapper
    {
        public static string GetFriendlyMessage(SqlException ex, string? entityName = null)
        {
            var entity = string.IsNullOrWhiteSpace(entityName) ? "bản ghi" : entityName;

            return ex.Number switch
            {
                2627 or 2601 => GetDuplicateKeyMessage(ex.Message, entity),
                547 => GetForeignKeyMessage(ex.Message, entity),
                4060 or 18456 => "Không thể đăng nhập vào máy chủ SQL Server. Vui lòng kiểm tra quyền truy cập hoặc tài khoản.",
                53 or -1 or 2 => "Không thể kết nối đến máy chủ SQL Server. Vui lòng kiểm tra dịch vụ SQL Server có đang chạy và connection string chính xác.",
                1205 => "Hệ thống xảy ra tình trạng khóa tài nguyên (Deadlock). Vui lòng thử lại sau giây lát.",
                _ => $"Lỗi cơ sở dữ liệu ({ex.Number}): {ex.Message}"
            };
        }

        private static string GetDuplicateKeyMessage(string message, string entity)
        {
            if (message.Contains("UQ_NguoiHien_SDT"))
                return "Số điện thoại người hiến này đã được đăng ký trong hệ thống.";
            if (message.Contains("UQ_NguoiHien_CCCD"))
                return "Số CCCD/CMND này đã được đăng ký bởi người hiến khác trong hệ thống.";
            if (message.Contains("UQ_CoSo_SDT"))
                return "Số điện thoại cơ sở tiếp nhận này đã tồn tại.";
            if (message.Contains("UQ_NhanVien_SDT"))
                return "Số điện thoại nhân viên y tế này đã tồn tại.";
            if (message.Contains("UQ_TaiKhoan_TenDangNhap"))
                return "Tên đăng nhập này đã tồn tại trong hệ thống. Vui lòng chọn tên khác.";
            if (message.Contains("UQ_DangKy_Nguoi_Dot"))
                return "Người hiến này đã đăng ký trong đợt hiến đã chọn. Không thể đăng ký trùng lặp.";
            if (message.Contains("UQ_KetQua_DangKy"))
                return "Lượt đăng ký này đã có kết quả khám sàng lọc trong hệ thống.";
            if (message.Contains("UQ_GCN_Nguoi_Dot"))
                return "Giấy chứng nhận cho người hiến trong đợt này đã được cấp.";
            if (message.Contains("PK_"))
                return $"Mã {entity} đã tồn tại trong hệ thống. Vui lòng nhập mã khác.";

            return $"Dữ liệu {entity} bị trùng lặp với bản ghi đã có trong hệ thống.";
        }

        private static string GetForeignKeyMessage(string message, string entity)
        {
            if (message.Contains("CK_NguoiHien_DoTuoi"))
                return "Độ tuổi người hiến máu không hợp lệ (phải từ đủ 18 tuổi đến tối đa 65 tuổi theo quy định Bộ Y tế).";
            if (message.Contains("CK_NguoiHien_NgaySinh"))
                return "Ngày sinh không được lớn hơn ngày hiện tại.";
            if (message.Contains("CK_DangKy_NgayHien"))
                return "Ngày giờ hiến máu không được lớn hơn thời điểm hiện tại.";
            if (message.Contains("CK_KetQua_NgayKham"))
                return "Ngày khám sàng lọc không được lớn hơn thời điểm hiện tại.";
            if (message.Contains("CK_KetQua_NhipTim"))
                return "Chỉ số nhịp tim không hợp lệ (phải nằm trong khoảng 40 - 200 lần/phút).";
            if (message.Contains("CK_KetQua_Hb"))
                return "Nồng độ huyết sắc tố Hb không hợp lệ (phải nằm trong khoảng 5.0 - 25.0 g/dL).";
            if (message.Contains("CK_TuiMau_HanSuDung"))
                return "Hạn sử dụng túi máu phải lớn hơn hoặc bằng ngày lấy máu.";
            if (message.Contains("CK_TuiMau_NgayLay"))
                return "Ngày lấy máu không được lớn hơn ngày hiện tại.";
            if (message.Contains("CK_GCN_NgayCap"))
                return "Ngày cấp giấy chứng nhận không được lớn hơn ngày hiện tại.";

            if (message.Contains("DELETE", StringComparison.OrdinalIgnoreCase) || message.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase))
            {
                return $"Không thể xóa {entity} này vì đang có dữ liệu liên quan ở các danh mục khác trong hệ thống.";
            }

            return $"Dữ liệu {entity} vi phạm ràng buộc toàn vẹn hoặc không hợp lệ theo quy định của hệ thống.";
        }
    }
}
