using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class TuiMauService
    {
        private readonly ITuiMauDao _tuiMauDao;
        private readonly IDangKyHienDao _dangKyDao;
        private readonly IKetQuaKhamDao _khamDao;
        private readonly INhatKyKhoMauDao _nhatKyDao;

        public TuiMauService(
            ITuiMauDao? tuiMauDao = null, 
            IDangKyHienDao? dangKyDao = null, 
            IKetQuaKhamDao? khamDao = null,
            INhatKyKhoMauDao? nhatKyDao = null)
        {
            _tuiMauDao = tuiMauDao ?? new TuiMauDao();
            _dangKyDao = dangKyDao ?? new DangKyHienDao();
            _khamDao = khamDao ?? new KetQuaKhamDao();
            _nhatKyDao = nhatKyDao ?? new NhatKyKhoMauDao();
        }

        public async Task<List<TuiMau>> GetAllAsync()
        {
            try
            {
                return await _tuiMauDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<TuiMau>> SearchAndFilterAsync(string? keyword, string? nhomMau, string? rhFactor, string? trangThai, DateTime? fromDate, DateTime? toDate, bool? isExpiringSoon)
        {
            try
            {
                return await _tuiMauDao.SearchAndFilterAsync(keyword, nhomMau, rhFactor, trangThai, fromDate, toDate, isExpiringSoon);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.SearchAndFilterAsync");
                throw;
            }
        }

        public async Task<List<TuiMau>> GetExpiringSoonAsync()
        {
            try
            {
                return await _tuiMauDao.GetExpiringSoonAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.GetExpiringSoonAsync");
                throw;
            }
        }

        /// <summary>
        /// Tự động quét và chuyển trạng thái các túi máu quá hạn trong kho sang 'Hết hạn'
        /// </summary>
        public async Task<int> AutoSyncExpiredBloodBagsAsync()
        {
            try
            {
                return await _tuiMauDao.AutoSyncExpiredBloodBagsAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.AutoSyncExpiredBloodBagsAsync");
                return 0;
            }
        }

        // ====================================================================
        // NHẬT KÝ KHO MÁU (LOGS: Nhập kho, Xuất dùng, Quá hạn, Tiêu hủy)
        // ====================================================================
        public async Task<List<NhatKyKhoMau>> GetAllLogsAsync()
        {
            try
            {
                return await _nhatKyDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.GetAllLogsAsync");
                throw;
            }
        }

        public async Task<List<NhatKyKhoMau>> SearchLogsAsync(string? keyword, string? loaiNhatKy, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                return await _nhatKyDao.SearchAndFilterAsync(keyword, loaiNhatKy, fromDate, toDate);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.SearchLogsAsync");
                throw;
            }
        }

        /// <summary>
        /// Tiếp nhận túi máu vào kho (bắt buộc dựa trên kết quả Khám sàng lọc Đủ điều kiện) và tự động ghi log 'Nhập kho'
        /// </summary>
        public async Task<(bool Success, string Message)> CreateBloodBagWithTransactionAsync(TuiMau tuiMau)
        {
            if (string.IsNullOrWhiteSpace(tuiMau.MaTui))
                return (false, "Mã túi máu không được để trống.");

            if (!tuiMau.MaDangKy.HasValue || tuiMau.MaDangKy.Value <= 0)
                return (false, "Bắt buộc phải chọn hồ sơ người hiến đã qua Khám sàng lọc 'Đủ điều kiện' để tiếp nhận túi máu.");

            if (string.IsNullOrWhiteSpace(tuiMau.NhomMau) || string.IsNullOrWhiteSpace(tuiMau.RhFactor))
                return (false, "Vui lòng chọn đầy đủ Nhóm máu (ABO) và Yếu tố Rh.");

            if (tuiMau.TheTich.HasValue && tuiMau.TheTich.Value <= 0)
                return (false, "Thể tích túi máu phải lớn hơn 0 ml.");

            if (tuiMau.NgayLay.Date > DateTime.Today)
                return (false, "Ngày lấy máu không được lớn hơn ngày hiện tại.");

            if (!tuiMau.HanSuDung.HasValue)
            {
                tuiMau.HanSuDung = TuiMau.ComputeExpiryDate(tuiMau.TheLoaiMau, tuiMau.NgayLay);
            }

            if (tuiMau.HanSuDung.Value.Date < tuiMau.NgayLay.Date)
                return (false, "Hạn sử dụng không được nhỏ hơn ngày lấy máu.");

            // 1. Kiểm tra hồ sơ đăng ký
            var registration = await _dangKyDao.GetByIdAsync(tuiMau.MaDangKy.Value);
            if (registration == null)
                return (false, "Hồ sơ đăng ký hiến máu không tồn tại.");

            // 2. Kiểm tra bắt buộc phải có phiếu Khám sàng lọc (KetQuaKham) và Kết luận = 'Đủ điều kiện'
            var examResult = await _khamDao.GetByDangKyIdAsync(tuiMau.MaDangKy.Value);
            if (examResult == null)
            {
                return (false, $"Hồ sơ đăng ký #{tuiMau.MaDangKy.Value} ({registration.HoTenNguoiHien}) chưa thực hiện Khám sàng lọc! Bắt buộc phải qua bước Khám sàng lọc đạt tiêu chuẩn trước khi lấy máu.");
            }

            if (!string.Equals(examResult.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Không thể lấy máu vì kết quả Khám sàng lọc của người hiến là '{examResult.KetLuan}'. Chỉ tiếp nhận túi máu khi bác sĩ kết luận 'Đủ điều kiện'.");
            }

            if (registration.TrangThai != "Đủ điều kiện" && registration.TrangThai != "Đã khám")
            {
                return (false, $"Chỉ có thể lấy máu cho hồ sơ đang ở trạng thái chờ lấy máu sau khám sàng lọc ('Đủ điều kiện'). Trạng thái hiện tại: '{registration.TrangThai}'.");
            }

            // 3. Kiểm tra mỗi hồ sơ khám sàng lọc chỉ tạo túi máu 1 lần
            if (await _tuiMauDao.HasBloodBagForRegistrationAsync(tuiMau.MaDangKy.Value))
            {
                return (false, $"Hồ sơ đăng ký #{tuiMau.MaDangKy.Value} ({registration.HoTenNguoiHien}) đã được lấy máu và tạo túi máu trong đợt này.");
            }

            try
            {
                await using var context = new BloodDonateDbContext();

                var exists = await context.TuiMaus.AnyAsync(t => t.MaTui == tuiMau.MaTui);
                if (exists)
                {
                    return (false, $"Mã túi máu '{tuiMau.MaTui}' đã tồn tại trong kho.");
                }

                // Tự động tính trạng thái túi máu theo hạn sử dụng
                var autoStatus = TuiMau.ComputeAutoStatus(tuiMau.HanSuDung, "Đang lưu trữ");
                tuiMau.RawTrangThai = autoStatus;

                var maTuiParam = new SqlParameter("@MaTui", tuiMau.MaTui);
                var maDangKyParam = new SqlParameter("@MaDangKy", (object?)tuiMau.MaDangKy ?? DBNull.Value);
                var nhomMauParam = new SqlParameter("@NhomMau", (object?)tuiMau.NhomMau ?? DBNull.Value);
                var rhParam = new SqlParameter("@RhFactor", (object?)tuiMau.RhFactor ?? DBNull.Value);
                var theLoaiMauParam = new SqlParameter("@TheLoaiMau", (object?)tuiMau.TheLoaiMau ?? "Máu toàn phần");
                var theTichParam = new SqlParameter("@TheTich", (object?)tuiMau.TheTich ?? 350);
                var ngayLayParam = new SqlParameter("@NgayLay", tuiMau.NgayLay.Date);
                var hanSuDungParam = new SqlParameter("@HanSuDung", (object?)tuiMau.HanSuDung?.Date ?? DBNull.Value);
                var trangThaiParam = new SqlParameter("@TrangThai", autoStatus);

                await context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_TiepNhanTuiMau @MaTui, @MaDangKy, @NhomMau, @RhFactor, @TheLoaiMau, @TheTich, @NgayLay, @HanSuDung, @TrangThai",
                    maTuiParam, maDangKyParam, nhomMauParam, rhParam, theLoaiMauParam, theTichParam, ngayLayParam, hanSuDungParam, trangThaiParam);

                // Đồng bộ nhóm máu đã xét nghiệm lên hồ sơ Người hiến máu nếu chưa có
                if (!string.IsNullOrWhiteSpace(registration.MaNguoiHien))
                {
                    var donor = await context.NguoiHienMaus.FirstOrDefaultAsync(n => n.MaNguoiHien == registration.MaNguoiHien);
                    if (donor != null && (string.IsNullOrWhiteSpace(donor.NhomMau) || string.IsNullOrWhiteSpace(donor.RhFactor)))
                    {
                        donor.NhomMau = tuiMau.NhomMau;
                        donor.RhFactor = tuiMau.RhFactor;
                        await context.SaveChangesAsync();
                    }
                }

                // Ghi nhật ký Nhập kho
                var currentUser = CurrentUserSession.Instance?.HoTenNhanVien ?? CurrentUserSession.Instance?.TenDangNhap ?? "Nhân viên kho máu";
                await _nhatKyDao.InsertAsync(new NhatKyKhoMau
                {
                    MaTui = tuiMau.MaTui,
                    LoaiNhatKy = "Nhập kho",
                    NhomMau = tuiMau.NhomMauDayDu,
                    TheTich = tuiMau.TheTich,
                    NguoiThucHien = currentUser,
                    NgayThucHien = DateTime.Now,
                    LyDo = $"Tiếp nhận máu từ người hiến {registration.HoTenNguoiHien} (KQ Khám #{examResult.MaKetQua}: Đủ điều kiện)",
                    GhiChu = $"Chế phẩm: {tuiMau.TheLoaiMau}, Hạn dùng: {tuiMau.HanSuDung:dd/MM/yyyy}, Trạng thái: {autoStatus}"
                });

                if (autoStatus == "Hết hạn")
                {
                    await _nhatKyDao.InsertAsync(new NhatKyKhoMau
                    {
                        MaTui = tuiMau.MaTui,
                        LoaiNhatKy = "Quá hạn",
                        NhomMau = tuiMau.NhomMauDayDu,
                        TheTich = tuiMau.TheTich,
                        NguoiThucHien = currentUser,
                        NgayThucHien = DateTime.Now,
                        LyDo = "Tự động chuyển trạng thái sang 'Hết hạn' do hạn sử dụng nhỏ hơn ngày hiện tại",
                        GhiChu = $"Hạn dùng: {tuiMau.HanSuDung:dd/MM/yyyy}"
                    });
                }

                AppLogger.LogAction("CREATE_BLOOD_BAG", "TuiMau", tuiMau.MaTui, $"Nhóm: {tuiMau.NhomMauDayDu}, Thể tích: {tuiMau.TheTich}ml, ĐK: #{tuiMau.MaDangKy}, KQ Khám: #{examResult.MaKetQua}");
                return (true, "Tiếp nhận túi máu theo kết quả khám sàng lọc thành công và đã ghi nhận vào nhật ký kho.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TuiMauService.CreateBloodBagWithTransactionAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "túi máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.CreateBloodBagWithTransactionAsync");
                return (false, "Lỗi khi lưu túi máu: " + ex.Message);
            }
        }

        /// <summary>
        /// Xuất sử dụng túi máu cho điều trị/cấp cứu và tự động chuyển trạng thái sang 'Đã sử dụng'
        /// </summary>
        public async Task<(bool Success, string Message)> UseBloodBagAsync(string maTui, string lyDo, string? ghiChu = null)
        {
            try
            {
                await _tuiMauDao.AutoSyncExpiredBloodBagsAsync();

                var bag = await _tuiMauDao.GetByIdAsync(maTui);
                if (bag == null) return (false, "Không tìm thấy túi máu cần xuất.");

                if (bag.TrangThai == "Đã sử dụng")
                    return (false, "Túi máu này đã được xuất sử dụng trước đó, không thể xuất sử dụng lại!");

                if (bag.TrangThai == "Hết hạn" || bag.IsExpired)
                    return (false, "Túi máu đã quá hạn sử dụng (hệ thống đã tự động chuyển sang 'Hết hạn'), tuyệt đối không được phép xuất sử dụng cho người bệnh!");

                if (bag.TrangThai == "Đã hủy")
                    return (false, "Túi máu đã bị tiêu hủy, không thể xuất sử dụng.");

                var updated = await _tuiMauDao.UpdateStatusAsync(maTui, "Đã sử dụng");
                if (updated)
                {
                    var currentUser = CurrentUserSession.Instance?.HoTenNhanVien ?? CurrentUserSession.Instance?.TenDangNhap ?? "Bác sĩ điều trị";
                    await _nhatKyDao.InsertAsync(new NhatKyKhoMau
                    {
                        MaTui = maTui,
                        LoaiNhatKy = "Xuất sử dụng",
                        NhomMau = bag.NhomMauDayDu,
                        TheTich = bag.TheTich,
                        NguoiThucHien = currentUser,
                        NgayThucHien = DateTime.Now,
                        LyDo = string.IsNullOrWhiteSpace(lyDo) ? "Cấp phát cho bệnh nhân phẫu thuật / cấp cứu" : lyDo,
                        GhiChu = ghiChu ?? "Tự động chuyển trạng thái túi máu sang 'Đã sử dụng'"
                    });

                    AppLogger.LogAction("USE_BLOOD_BAG", "TuiMau", maTui, lyDo);
                    return (true, $"Đã xuất sử dụng và tự động chuyển trạng thái túi máu \"{maTui}\" sang 'Đã sử dụng'.");
                }

                return (false, "Không thể cập nhật trạng thái xuất máu.");
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.UseBloodBagAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        /// <summary>
        /// Tiêu hủy túi máu (quá hạn, hỏng, xét nghiệm bất thường) và tự động chuyển trạng thái sang 'Đã hủy'
        /// </summary>
        public async Task<(bool Success, string Message)> DisposeBloodBagAsync(string maTui, string lyDo, string? ghiChu = null)
        {
            try
            {
                await _tuiMauDao.AutoSyncExpiredBloodBagsAsync();

                var bag = await _tuiMauDao.GetByIdAsync(maTui);
                if (bag == null) return (false, "Không tìm thấy túi máu cần tiêu hủy.");

                if (bag.TrangThai == "Đã sử dụng")
                    return (false, "Túi máu này đã được xuất sử dụng cho bệnh nhân, không thể chuyển sang trạng thái tiêu hủy!");

                if (bag.TrangThai == "Đã hủy")
                    return (false, "Túi máu này đã được tiêu hủy trước đó.");

                var updated = await _tuiMauDao.UpdateStatusAsync(maTui, "Đã hủy");
                if (updated)
                {
                    var currentUser = CurrentUserSession.Instance?.HoTenNhanVien ?? CurrentUserSession.Instance?.TenDangNhap ?? "Kỹ thuật viên kho";
                    await _nhatKyDao.InsertAsync(new NhatKyKhoMau
                    {
                        MaTui = maTui,
                        LoaiNhatKy = "Tiêu hủy",
                        NhomMau = bag.NhomMauDayDu,
                        TheTich = bag.TheTich,
                        NguoiThucHien = currentUser,
                        NgayThucHien = DateTime.Now,
                        LyDo = string.IsNullOrWhiteSpace(lyDo) ? "Tiêu hủy theo quy chuẩn y tế Bộ Y tế" : lyDo,
                        GhiChu = ghiChu ?? "Đã niêm phong và tự động chuyển trạng thái túi máu sang 'Đã hủy'"
                    });

                    AppLogger.LogAction("DISPOSE_BLOOD_BAG", "TuiMau", maTui, lyDo);
                    return (true, $"Đã ghi nhận tiêu hủy và tự động chuyển trạng thái túi máu \"{maTui}\" sang 'Đã hủy'.");
                }

                return (false, "Không thể tiêu hủy túi máu.");
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.DisposeBloodBagAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(TuiMau tuiMau)
        {
            if (string.IsNullOrWhiteSpace(tuiMau.MaTui))
                return (false, "Mã túi máu không được để trống.");

            if (tuiMau.TheTich.HasValue && tuiMau.TheTich.Value <= 0)
                return (false, "Thể tích túi máu phải lớn hơn 0 ml.");

            if (tuiMau.NgayLay.Date > DateTime.Today)
                return (false, "Ngày lấy máu không được lớn hơn ngày hiện tại.");

            if (!tuiMau.HanSuDung.HasValue)
            {
                tuiMau.HanSuDung = TuiMau.ComputeExpiryDate(tuiMau.TheLoaiMau, tuiMau.NgayLay);
            }

            if (tuiMau.HanSuDung.Value.Date < tuiMau.NgayLay.Date)
                return (false, "Hạn sử dụng không được nhỏ hơn ngày lấy máu.");

            try
            {
                var existing = await _tuiMauDao.GetByIdAsync(tuiMau.MaTui);
                if (existing == null)
                    return (false, "Không tìm thấy túi máu cần cập nhật.");

                var oldStatus = existing.RawTrangThai ?? existing.TrangThai;

                // Tự động đồng bộ trạng thái túi máu dựa trên hạn sử dụng và trạng thái yêu cầu
                var targetStatus = TuiMau.ComputeAutoStatus(tuiMau.HanSuDung, tuiMau.RawTrangThai);
                tuiMau.RawTrangThai = targetStatus;

                var updated = await _tuiMauDao.UpdateAsync(tuiMau);
                if (updated)
                {
                    if (!string.Equals(oldStatus, targetStatus, StringComparison.OrdinalIgnoreCase))
                    {
                        var currentUser = CurrentUserSession.Instance?.HoTenNhanVien ?? CurrentUserSession.Instance?.TenDangNhap ?? "Nhân viên kho máu";
                        var logType = targetStatus switch
                        {
                            "Đã sử dụng" => "Xuất sử dụng",
                            "Đã hủy" => "Tiêu hủy",
                            "Hết hạn" => "Quá hạn",
                            _ => "Nhập kho"
                        };

                        await _nhatKyDao.InsertAsync(new NhatKyKhoMau
                        {
                            MaTui = tuiMau.MaTui,
                            LoaiNhatKy = logType,
                            NhomMau = tuiMau.NhomMauDayDu,
                            TheTich = tuiMau.TheTich,
                            NguoiThucHien = currentUser,
                            NgayThucHien = DateTime.Now,
                            LyDo = $"Chuyển trạng thái túi máu từ '{oldStatus}' sang '{targetStatus}'",
                            GhiChu = $"Chế phẩm: {tuiMau.TheLoaiMau}, Hạn dùng: {tuiMau.HanSuDung:dd/MM/yyyy}"
                        });
                    }

                    AppLogger.LogAction("UPDATE", "TuiMau", tuiMau.MaTui, $"Trạng thái: {targetStatus}");
                    return (true, $"Cập nhật thông tin túi máu thành công (Trạng thái: {targetStatus}).");
                }

                return (false, "Không thể cập nhật túi máu.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TuiMauService.UpdateAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "túi máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.UpdateAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> UpdateStatusAsync(string maTui, string trangThai)
        {
            try
            {
                var updated = await _tuiMauDao.UpdateStatusAsync(maTui, trangThai);
                if (updated)
                {
                    AppLogger.LogAction("UPDATE_STATUS", "TuiMau", maTui, $"Trạng thái: {trangThai}");
                    return (true, "Cập nhật trạng thái túi máu thành công.");
                }

                return (false, "Không thể cập nhật trạng thái.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TuiMauService.UpdateStatusAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "túi máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.UpdateStatusAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(string maTui)
        {
            try
            {
                var deleted = await _tuiMauDao.DeleteAsync(maTui);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "TuiMau", maTui);
                    return (true, $"Đã xóa túi máu \"{maTui}\" thành công.");
                }

                return (false, "Không tìm thấy túi máu cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TuiMauService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "túi máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TuiMauService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
