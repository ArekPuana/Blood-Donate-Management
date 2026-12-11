using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class CoSoTiepNhanService
    {
        private readonly ICoSoTiepNhanDao _coSoDao;

        public CoSoTiepNhanService(ICoSoTiepNhanDao? coSoDao = null)
        {
            _coSoDao = coSoDao ?? new CoSoTiepNhanDao();
        }

        public async Task<List<CoSoTiepNhan>> GetAllAsync()
        {
            try
            {
                return await _coSoDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<CoSoTiepNhan>> SearchAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return await _coSoDao.GetAllAsync();

                return await _coSoDao.SearchAsync(keyword);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.SearchAsync");
                throw;
            }
        }

        public async Task<(bool Success, string Message)> SaveAsync(CoSoTiepNhan coSo, bool isEdit)
        {
            if (string.IsNullOrWhiteSpace(coSo.MaCoSo))
                return (false, "Mã cơ sở tiếp nhận không được để trống.");

            if (string.IsNullOrWhiteSpace(coSo.TenCoSo))
                return (false, "Tên cơ sở tiếp nhận không được để trống.");

            try
            {
                if (!string.IsNullOrWhiteSpace(coSo.SDT))
                {
                    var sdtExists = await _coSoDao.CheckSdtExistsAsync(coSo.SDT, isEdit ? coSo.MaCoSo : null);
                    if (sdtExists)
                    {
                        return (false, "Số điện thoại cơ sở này đã được sử dụng. Vui lòng nhập số khác.");
                    }
                }

                if (!isEdit)
                {
                    var exists = await _coSoDao.CheckExistsAsync(coSo.MaCoSo);
                    if (exists)
                    {
                        return (false, $"Mã cơ sở '{coSo.MaCoSo}' đã tồn tại trong hệ thống.");
                    }

                    var created = await _coSoDao.InsertAsync(coSo);
                    if (created)
                    {
                        AppLogger.LogAction("CREATE", "CoSoTiepNhan", coSo.MaCoSo, coSo.TenCoSo);
                        return (true, "Thêm cơ sở tiếp nhận thành công.");
                    }
                }
                else
                {
                    var updated = await _coSoDao.UpdateAsync(coSo);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE", "CoSoTiepNhan", coSo.MaCoSo, coSo.TenCoSo);
                        return (true, "Cập nhật thông tin cơ sở tiếp nhận thành công.");
                    }
                }

                return (false, "Không thể lưu thông tin cơ sở tiếp nhận.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "cơ sở tiếp nhận"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(string maCoSo, string tenCoSo)
        {
            try
            {
                var deleted = await _coSoDao.DeleteAsync(maCoSo);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "CoSoTiepNhan", maCoSo, tenCoSo);
                    return (true, $"Đã xóa cơ sở \"{tenCoSo}\" thành công.");
                }

                return (false, "Không tìm thấy cơ sở cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "cơ sở tiếp nhận"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "CoSoTiepNhanService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
