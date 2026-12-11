using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class NhatKyKhoMauDao : INhatKyKhoMauDao
    {
        public async Task<List<NhatKyKhoMau>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            return await context.NhatKyKhoMaus
                .AsNoTracking()
                .OrderByDescending(n => n.NgayThucHien)
                .ThenByDescending(n => n.MaNhatKy)
                .ToListAsync();
        }

        public async Task<List<NhatKyKhoMau>> SearchAndFilterAsync(string? keyword, string? loaiNhatKy, DateTime? fromDate, DateTime? toDate)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.NhatKyKhoMaus.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(n => (n.MaTui != null && n.MaTui.ToLower().Contains(kw))
                                      || (n.NguoiThucHien != null && n.NguoiThucHien.ToLower().Contains(kw))
                                      || (n.LyDo != null && n.LyDo.ToLower().Contains(kw))
                                      || (n.GhiChu != null && n.GhiChu.ToLower().Contains(kw))
                                      || (n.NhomMau != null && n.NhomMau.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(loaiNhatKy) && loaiNhatKy != "Tất cả")
            {
                query = query.Where(n => n.LoaiNhatKy == loaiNhatKy);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(n => n.NgayThucHien >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(n => n.NgayThucHien <= endOfDay);
            }

            return await query
                .OrderByDescending(n => n.NgayThucHien)
                .ThenByDescending(n => n.MaNhatKy)
                .ToListAsync();
        }

        public async Task<int> InsertAsync(NhatKyKhoMau nhatKy)
        {
            await using var context = new BloodDonateDbContext();
            context.NhatKyKhoMaus.Add(nhatKy);
            await context.SaveChangesAsync();
            return nhatKy.MaNhatKy;
        }
    }
}
