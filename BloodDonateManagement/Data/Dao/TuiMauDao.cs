using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class TuiMauDao : ITuiMauDao
    {
        public async Task<List<TuiMau>> GetAllAsync()
        {
            await AutoSyncExpiredBloodBagsAsync();
            await using var context = new BloodDonateDbContext();
            var query = from tm in context.TuiMaus.AsNoTracking()
                        join d in context.DangKyHiens.AsNoTracking() on tm.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join n in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        orderby tm.NgayLay descending, tm.MaTui descending
                        select new
                        {
                            tm,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null
                        };

            var list = await query.ToListAsync();
            return list.Select(x =>
            {
                var bag = x.tm;
                bag.HoTenNguoiHien = x.HoTenNguoiHien;
                bag.TenDot = x.TenDot;
                return bag;
            }).ToList();
        }

        public async Task<TuiMau?> GetByIdAsync(string maTui)
        {
            await using var context = new BloodDonateDbContext();
            var query = from tm in context.TuiMaus.AsNoTracking()
                        join d in context.DangKyHiens.AsNoTracking() on tm.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join n in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where tm.MaTui == maTui
                        select new
                        {
                            tm,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null
                        };

            var item = await query.FirstOrDefaultAsync();
            if (item == null) return null;

            var bag = item.tm;
            bag.HoTenNguoiHien = item.HoTenNguoiHien;
            bag.TenDot = item.TenDot;
            return bag;
        }

        public async Task<List<TuiMau>> SearchAndFilterAsync(
            string? keyword,
            string? nhomMau,
            string? rhFactor,
            string? trangThai,
            DateTime? fromDate,
            DateTime? toDate,
            bool? isExpiringSoon)
        {
            await AutoSyncExpiredBloodBagsAsync();
            await using var context = new BloodDonateDbContext();
            var today = DateTime.Today;
            var expiringSoonLimit = today.AddDays(7);

            var query = from tm in context.TuiMaus.AsNoTracking()
                        join d in context.DangKyHiens.AsNoTracking() on tm.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join n in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        select new
                        {
                            tm,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => x.tm.MaTui.ToLower().Contains(kw)
                                      || (x.HoTenNguoiHien != null && x.HoTenNguoiHien.ToLower().Contains(kw))
                                      || (x.tm.TheLoaiMau != null && x.tm.TheLoaiMau.ToLower().Contains(kw))
                                      || (x.TenDot != null && x.TenDot.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(nhomMau) && nhomMau != "Tất cả")
            {
                query = query.Where(x => x.tm.NhomMau == nhomMau);
            }

            if (!string.IsNullOrWhiteSpace(rhFactor) && rhFactor != "Tất cả")
            {
                query = query.Where(x => x.tm.RhFactor == rhFactor);
            }

            // Lọc trạng thái theo thời gian thực (Real-time Status Filtering)
            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            {
                if (trangThai == "Đang lưu trữ")
                {
                    // Chỉ những túi còn hạn mới là đang lưu trữ
                    query = query.Where(x => x.tm.TrangThai == "Đang lưu trữ" && (x.tm.HanSuDung == null || x.tm.HanSuDung >= today));
                }
                else if (trangThai == "Hết hạn")
                {
                    // Túi ghi hết hạn hoặc ghi đang lưu trữ nhưng đã quá hạn
                    query = query.Where(x => x.tm.TrangThai == "Hết hạn" || (x.tm.TrangThai == "Đang lưu trữ" && x.tm.HanSuDung != null && x.tm.HanSuDung < today));
                }
                else
                {
                    query = query.Where(x => x.tm.TrangThai == trangThai);
                }
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.tm.NgayLay >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.tm.NgayLay <= toDate.Value.Date);
            }

            if (isExpiringSoon == true)
            {
                query = query.Where(x => x.tm.TrangThai == "Đang lưu trữ"
                                      && x.tm.HanSuDung != null
                                      && x.tm.HanSuDung >= today
                                      && x.tm.HanSuDung <= expiringSoonLimit);
            }

            var rawList = await query
                .OrderByDescending(x => x.tm.NgayLay)
                .ThenByDescending(x => x.tm.MaTui)
                .ToListAsync();

            return rawList.Select(x =>
            {
                var bag = x.tm;
                bag.HoTenNguoiHien = x.HoTenNguoiHien;
                bag.TenDot = x.TenDot;
                return bag;
            }).ToList();
        }

        public async Task<List<TuiMau>> GetExpiringSoonAsync()
        {
            await AutoSyncExpiredBloodBagsAsync();
            await using var context = new BloodDonateDbContext();
            var today = DateTime.Today;
            var expiringLimit = today.AddDays(7);

            var query = from tm in context.TuiMaus.AsNoTracking()
                        join d in context.DangKyHiens.AsNoTracking() on tm.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join n in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where tm.HanSuDung != null
                           && tm.HanSuDung >= today
                           && tm.HanSuDung <= expiringLimit
                           && tm.TrangThai == "Đang lưu trữ"
                        orderby tm.HanSuDung ascending
                        select new
                        {
                            tm,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null
                        };

            var list = await query.ToListAsync();
            return list.Select(x =>
            {
                var bag = x.tm;
                bag.HoTenNguoiHien = x.HoTenNguoiHien;
                bag.TenDot = x.TenDot;
                return bag;
            }).ToList();
        }

        public async Task<bool> InsertAsync(TuiMau tuiMau, SqlConnection? externalConn = null, SqlTransaction? externalTran = null)
        {
            await using var context = new BloodDonateDbContext();
            context.TuiMaus.Add(tuiMau);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateAsync(TuiMau tuiMau)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TuiMaus.FirstOrDefaultAsync(t => t.MaTui == tuiMau.MaTui);
            if (existing == null) return false;

            var effectiveHanSuDung = tuiMau.HanSuDung ?? TuiMau.ComputeExpiryDate(tuiMau.TheLoaiMau, tuiMau.NgayLay);
            var effectiveStatus = TuiMau.ComputeAutoStatus(effectiveHanSuDung, tuiMau.RawTrangThai);

            existing.MaDangKy = tuiMau.MaDangKy;
            existing.NhomMau = tuiMau.NhomMau;
            existing.RhFactor = tuiMau.RhFactor;
            existing.TheLoaiMau = tuiMau.TheLoaiMau;
            existing.TheTich = tuiMau.TheTich;
            existing.NgayLay = tuiMau.NgayLay;
            existing.HanSuDung = effectiveHanSuDung;
            existing.RawTrangThai = effectiveStatus;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateStatusAsync(string maTui, string trangThai)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TuiMaus.FirstOrDefaultAsync(t => t.MaTui == maTui);
            if (existing == null) return false;

            existing.RawTrangThai = trangThai;
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string maTui)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TuiMaus.FirstOrDefaultAsync(t => t.MaTui == maTui);
            if (existing == null) return false;

            context.TuiMaus.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckExistsAsync(string maTui)
        {
            await using var context = new BloodDonateDbContext();
            return await context.TuiMaus.AnyAsync(t => t.MaTui == maTui);
        }

        public async Task<bool> HasBloodBagForRegistrationAsync(int maDangKy, string? excludeMaTui = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.TuiMaus.AsNoTracking().Where(t => t.MaDangKy == maDangKy);
            if (!string.IsNullOrWhiteSpace(excludeMaTui))
            {
                query = query.Where(t => t.MaTui != excludeMaTui);
            }
            return await query.AnyAsync();
        }

        /// <summary>
        /// Lệnh tự động chuyển trạng thái của túi máu trong CSDL theo hạn sử dụng
        /// và ghi nhận nhật ký biến động kho ('Quá hạn') cho các túi máu mới hết hạn.
        /// </summary>
        public async Task<int> AutoSyncExpiredBloodBagsAsync(string? performerName = null)
        {
            await using var context = new BloodDonateDbContext();
            var today = DateTime.Today;
            var actor = !string.IsNullOrWhiteSpace(performerName)
                ? performerName
                : (CurrentUserSession.Instance?.HoTenNhanVien ?? CurrentUserSession.Instance?.TenDangNhap ?? "Hệ thống tự động");

            // Lấy các túi máu đang lưu trữ hoặc hết hạn để kiểm tra đồng bộ hạn dùng & trạng thái
            var candidateBags = await context.TuiMaus
                .Where(t => t.TrangThai == "Đang lưu trữ" || t.TrangThai == "Hết hạn" || t.TrangThai == null)
                .ToListAsync();

            var transitionedCount = 0;

            foreach (var bag in candidateBags)
            {
                if (!bag.HanSuDung.HasValue)
                {
                    bag.HanSuDung = TuiMau.ComputeExpiryDate(bag.TheLoaiMau, bag.NgayLay);
                }

                var oldRawStatus = bag.RawTrangThai ?? "Đang lưu trữ";
                var newStatus = TuiMau.ComputeAutoStatus(bag.HanSuDung, oldRawStatus);

                if (!string.Equals(oldRawStatus, newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    bag.RawTrangThai = newStatus;
                    transitionedCount++;

                    if (newStatus == "Hết hạn")
                    {
                        var alreadyLogged = await context.NhatKyKhoMaus
                            .AnyAsync(n => n.MaTui == bag.MaTui && n.LoaiNhatKy == "Quá hạn");

                        if (!alreadyLogged)
                        {
                            context.NhatKyKhoMaus.Add(new NhatKyKhoMau
                            {
                                MaTui = bag.MaTui,
                                LoaiNhatKy = "Quá hạn",
                                NhomMau = bag.NhomMauDayDu,
                                TheTich = bag.TheTich,
                                NguoiThucHien = actor,
                                NgayThucHien = DateTime.Now,
                                LyDo = "Tự động chuyển trạng thái sang 'Hết hạn' do quá hạn sử dụng",
                                GhiChu = $"Chế phẩm: {bag.TheLoaiMau}, Ngày lấy: {bag.NgayLay:dd/MM/yyyy}, Hạn dùng: {bag.HanSuDung:dd/MM/yyyy}"
                            });
                        }
                    }
                }
            }

            if (transitionedCount > 0 || context.ChangeTracker.HasChanges())
            {
                await context.SaveChangesAsync();
            }

            return transitionedCount;
        }
    }
}
