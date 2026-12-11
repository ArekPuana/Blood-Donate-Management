using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class DangKyHienService
    {
        private readonly IDangKyHienDao _dangKyDao;
        private readonly IDotHienMauDao _dotHienDao;
        private readonly INguoiHienMauDao _nguoiHienDao;
        private readonly IKetQuaKhamDao _khamDao;
        private readonly ITuiMauDao _tuiMauDao;

        public DangKyHienService(
            IDangKyHienDao? dangKyDao = null, 
            IDotHienMauDao? dotHienDao = null, 
            INguoiHienMauDao? nguoiHienDao = null,
            IKetQuaKhamDao? khamDao = null,
            ITuiMauDao? tuiMauDao = null)
        {
            _dangKyDao = dangKyDao ?? new DangKyHienDao();
            _dotHienDao = dotHienDao ?? new DotHienMauDao();
            _nguoiHienDao = nguoiHienDao ?? new NguoiHienMauDao();
            _khamDao = khamDao ?? new KetQuaKhamDao();
            _tuiMauDao = tuiMauDao ?? new TuiMauDao();
        }

        public async Task<List<DangKyHien>> GetAllAsync()
        {
            try
            {
                return await _dangKyDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<DangKyHien>> SearchAndFilterAsync(string? keyword, string? maDot, string? trangThai, string? nhomMau, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                return await _dangKyDao.SearchAndFilterAsync(keyword, maDot, trangThai, nhomMau, fromDate, toDate);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.SearchAndFilterAsync");
                throw;
            }
        }

        public async Task<List<DangKyHien>> GetEligibleForScreeningAsync()
        {
            try
            {
                return await _dangKyDao.GetEligibleForScreeningAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.GetEligibleForScreeningAsync");
                throw;
            }
        }

        public async Task<List<DangKyHien>> GetEligibleForDonationAsync()
        {
            try
            {
                return await _dangKyDao.GetEligibleForDonationAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.GetEligibleForDonationAsync");
                throw;
            }
        }

        public async Task<(bool Success, string Message, int Id)> SaveAsync(DangKyHien dangKy, bool isEdit)
        {
            if (string.IsNullOrWhiteSpace(dangKy.MaNguoiHien))
                return (false, "Vui lòng chọn người hiến máu.", 0);

            if (string.IsNullOrWhiteSpace(dangKy.MaDot))
                return (false, "Vui lòng chọn đợt hiến máu.", 0);

            if (dangKy.NgayDangKy > DateTime.Today)
                return (false, "Ngày đăng ký không được lớn hơn ngày hiện tại.", 0);

            if (dangKy.NgayHien.HasValue && dangKy.NgayHien.Value > DateTime.Now)
                return (false, "Ngày giờ hiến máu thực tế không được lớn hơn thời điểm hiện tại.", 0);

            try
            {
                // Business rule: Check campaign status
                var dotHien = await _dotHienDao.GetByIdAsync(dangKy.MaDot);
                if (dotHien != null)
                {
                    if (string.Equals(dotHien.TrangThai, "Đã hủy", StringComparison.OrdinalIgnoreCase))
                        return (false, "Đợt hiến máu này đã bị hủy, không thể đăng ký thêm.", 0);

                    if (string.Equals(dotHien.TrangThai, "Đã kết thúc", StringComparison.OrdinalIgnoreCase))
                        return (false, "Đợt hiến máu này đã kết thúc, không thể đăng ký thêm.", 0);
                }

                // Business rule: Check donor age (18 - 65 years old according to TT 26/2013/TT-BYT)
                var nguoiHien = await _nguoiHienDao.GetByIdAsync(dangKy.MaNguoiHien);
                if (nguoiHien == null)
                    return (false, "Không tìm thấy hồ sơ người hiến máu.", 0);

                if (nguoiHien.NgaySinh.HasValue)
                {
                    var birthDate = nguoiHien.NgaySinh.Value.Date;
                    var today = DateTime.Today;
                    var age = today.Year - birthDate.Year;
                    if (birthDate > today.AddYears(-age)) age--;

                    if (age < 18 || age > 65)
                    {
                        return (false, $"Người hiến máu không đủ điều kiện độ tuổi ({age} tuổi, quy định từ đủ 18 đến 65 tuổi theo Thông tư 26/2013/TT-BYT).", 0);
                    }
                }

                // Business rule: Minimum 84 days (12 weeks) safe interval between donations (TT 26/2013/TT-BYT)
                if (!isEdit)
                {
                    var history = await _nguoiHienDao.GetHistoryByNguoiHienAsync(dangKy.MaNguoiHien);
                    var lastDonation = history
                        .FindAll(h => string.Equals(h.TrangThai, "Đã hiến", StringComparison.OrdinalIgnoreCase) && h.NgayHien.HasValue);

                    lastDonation.Sort((a, b) => b.NgayHien!.Value.CompareTo(a.NgayHien!.Value));

                    if (lastDonation.Count > 0 && lastDonation[0].NgayHien.HasValue)
                    {
                        var lastDate = lastDonation[0].NgayHien!.Value.Date;
                        var daysPassed = (DateTime.Today - lastDate).TotalDays;
                        if (daysPassed < 84)
                        {
                            var daysRemaining = 84 - (int)daysPassed;
                            return (false, $"Người hiến chưa đủ khoảng cách an toàn 12 tuần (84 ngày) theo Thông tư 26/2013/TT-BYT của Bộ Y tế. Lần hiến gần nhất: {lastDate:dd/MM/yyyy} (cần đợi thêm {daysRemaining} ngày nữa mới được đăng ký hiến lại).", 0);
                        }
                    }

                    // Khi tạo mới tờ đăng ký, bắt buộc trạng thái khởi tạo là 'Đã đăng ký'
                    // Không được phép tự đặt 'Đủ điều kiện' hay 'Đã hiến' khi chưa qua Khám sàng lọc
                    dangKy.TrangThai = "Đã đăng ký";
                }
                else
                {
                    // Kiểm tra luồng trạng thái chặt chẽ theo Khám sàng lọc và Tiếp nhận túi máu
                    var existingReg = await _dangKyDao.GetByIdAsync(dangKy.MaDangKy);
                    if (existingReg == null)
                        return (false, "Hồ sơ đăng ký không tồn tại.", 0);

                    var requestedStatus = string.IsNullOrWhiteSpace(dangKy.TrangThai) ? "Đã đăng ký" : dangKy.TrangThai.Trim();
                    var examResult = await _khamDao.GetByDangKyIdAsync(dangKy.MaDangKy);
                    var hasBloodBag = await _tuiMauDao.HasBloodBagForRegistrationAsync(dangKy.MaDangKy);

                    if (requestedStatus == "Đủ điều kiện" || requestedStatus == "Không đủ điều kiện" || requestedStatus == "Đã khám")
                    {
                        if (examResult == null)
                        {
                            return (false, $"Không thể chuyển trạng thái tờ đăng ký sang '{requestedStatus}' vì người hiến chưa thực hiện Khám sàng lọc! Vui lòng chuyển sang bước Khám sàng lọc để bác sĩ nhập chỉ số sinh hiệu và kết luận.", 0);
                        }

                        if ((requestedStatus == "Đủ điều kiện" || requestedStatus == "Không đủ điều kiện") &&
                            !string.Equals(examResult.KetLuan, requestedStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, $"Trạng thái '{requestedStatus}' không khớp với kết luận Khám sàng lọc hiện tại của bác sĩ ('{examResult.KetLuan}'). Vui lòng cập nhật tại chức năng Khám sàng lọc.", 0);
                        }
                    }
                    else if (requestedStatus == "Đã hiến")
                    {
                        if (examResult == null || !string.Equals(examResult.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, "Không thể chuyển trạng thái sang 'Đã hiến' khi hồ sơ chưa có kết quả Khám sàng lọc 'Đủ điều kiện'.", 0);
                        }

                        if (!hasBloodBag)
                        {
                            return (false, "Không thể tự chuyển trạng thái trên tờ đăng ký sang 'Đã hiến' khi chưa tiếp nhận túi máu vào kho! Vui lòng thực hiện bước Lấy máu (Tiếp nhận túi máu).", 0);
                        }
                    }
                    else if (requestedStatus == "Đã hủy" && hasBloodBag)
                    {
                        return (false, "Hồ sơ này đã hoàn tất lấy máu và nhập kho túi máu, không thể hủy tờ đăng ký.", 0);
                    }
                }

                // Business rule: Duplicate registration check
                var isDuplicate = await _dangKyDao.CheckRegistrationExistsAsync(
                    dangKy.MaNguoiHien, 
                    dangKy.MaDot, 
                    isEdit ? dangKy.MaDangKy : null);

                if (isDuplicate)
                {
                    return (false, "Người hiến này đã đăng ký trong đợt hiến đã chọn. Vui lòng kiểm tra lại danh sách đăng ký.", 0);
                }

                if (!isEdit)
                {
                    var newId = await _dangKyDao.InsertAsync(dangKy);
                    if (newId > 0)
                    {
                        AppLogger.LogAction("CREATE", "DangKyHien", $"ĐK#{newId}", $"Người hiến: {dangKy.MaNguoiHien}, Đợt: {dangKy.MaDot}");
                        return (true, "Đăng ký hiến máu thành công.", newId);
                    }
                }
                else
                {
                    var updated = await _dangKyDao.UpdateAsync(dangKy);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE", "DangKyHien", $"ĐK#{dangKy.MaDangKy}", $"Trạng thái: {dangKy.TrangThai}");
                        return (true, "Cập nhật thông tin đăng ký thành công.", dangKy.MaDangKy);
                    }
                }

                return (false, "Không thể lưu thông tin đăng ký.", 0);
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "đăng ký hiến"), 0);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message, 0);
            }
        }

        public async Task<(bool Success, string Message)> UpdateStatusAsync(int maDangKy, string trangThai)
        {
            try
            {
                var updated = await _dangKyDao.UpdateStatusAsync(maDangKy, trangThai);
                if (updated)
                {
                    AppLogger.LogAction("UPDATE_STATUS", "DangKyHien", $"ĐK#{maDangKy}", $"Trạng thái mới: {trangThai}");
                    return (true, "Cập nhật trạng thái thành công.");
                }

                return (false, "Không thể cập nhật trạng thái.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.UpdateStatusAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "đăng ký hiến"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.UpdateStatusAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int maDangKy, string donorInfo)
        {
            try
            {
                var deleted = await _dangKyDao.DeleteAsync(maDangKy);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "DangKyHien", $"ĐK#{maDangKy}", donorInfo);
                    return (true, $"Đã xóa đăng ký \"{donorInfo}\" thành công.");
                }

                return (false, "Không tìm thấy đăng ký cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "đăng ký hiến"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DangKyHienService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
