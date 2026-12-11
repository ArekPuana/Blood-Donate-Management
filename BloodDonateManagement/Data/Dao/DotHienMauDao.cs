using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class DotHienMauDao : IDotHienMauDao
    {
        public async Task<List<DotHienMau>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from dot in context.DotHienMaus.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dot.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        orderby dot.NgayBatDau descending
                        select new DotHienMau
                        {
                            MaDot = dot.MaDot,
                            TenDot = dot.TenDot,
                            NgayBatDau = dot.NgayBatDau,
                            NgayKetThuc = dot.NgayKetThuc,
                            MaCoSo = dot.MaCoSo,
                            TrangThai = dot.TrangThai,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.ToListAsync();
        }

        public async Task<DotHienMau?> GetByIdAsync(string maDot)
        {
            await using var context = new BloodDonateDbContext();
            var query = from dot in context.DotHienMaus.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dot.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        where dot.MaDot == maDot
                        select new DotHienMau
                        {
                            MaDot = dot.MaDot,
                            TenDot = dot.TenDot,
                            NgayBatDau = dot.NgayBatDau,
                            NgayKetThuc = dot.NgayKetThuc,
                            MaCoSo = dot.MaCoSo,
                            TrangThai = dot.TrangThai,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<DotHienMau>> SearchAndFilterAsync(string? keyword, string? trangThai, string? maCoSo, DateTime? fromDate, DateTime? toDate)
        {
            await using var context = new BloodDonateDbContext();
            var query = from dot in context.DotHienMaus.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dot.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        select new
                        {
                            dot,
                            c
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => x.dot.MaDot.ToLower().Contains(kw)
                                      || x.dot.TenDot.ToLower().Contains(kw)
                                      || (x.c != null && x.c.TenCoSo.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            {
                query = query.Where(x => x.dot.TrangThai == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(maCoSo) && maCoSo != "Tất cả")
            {
                query = query.Where(x => x.dot.MaCoSo == maCoSo);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.dot.NgayBatDau >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.dot.NgayBatDau <= toDate.Value.Date);
            }

            var result = await query
                .OrderByDescending(x => x.dot.NgayBatDau)
                .Select(x => new DotHienMau
                {
                    MaDot = x.dot.MaDot,
                    TenDot = x.dot.TenDot,
                    NgayBatDau = x.dot.NgayBatDau,
                    NgayKetThuc = x.dot.NgayKetThuc,
                    MaCoSo = x.dot.MaCoSo,
                    TrangThai = x.dot.TrangThai,
                    TenCoSo = x.c != null ? x.c.TenCoSo : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<List<DotHienMau>> GetActiveAndUpcomingAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from dot in context.DotHienMaus.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dot.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        where dot.TrangThai == "Đang diễn ra" || dot.TrangThai == "Sắp diễn ra"
                        orderby dot.NgayBatDau ascending
                        select new DotHienMau
                        {
                            MaDot = dot.MaDot,
                            TenDot = dot.TenDot,
                            NgayBatDau = dot.NgayBatDau,
                            NgayKetThuc = dot.NgayKetThuc,
                            MaCoSo = dot.MaCoSo,
                            TrangThai = dot.TrangThai,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.ToListAsync();
        }

        public async Task<bool> InsertAsync(DotHienMau dotHien)
        {
            await using var context = new BloodDonateDbContext();
            context.DotHienMaus.Add(dotHien);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateAsync(DotHienMau dotHien)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.DotHienMaus.FirstOrDefaultAsync(d => d.MaDot == dotHien.MaDot);
            if (existing == null) return false;

            existing.TenDot = dotHien.TenDot;
            existing.NgayBatDau = dotHien.NgayBatDau;
            existing.NgayKetThuc = dotHien.NgayKetThuc;
            existing.MaCoSo = dotHien.MaCoSo;
            existing.TrangThai = dotHien.TrangThai;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string maDot)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.DotHienMaus.FirstOrDefaultAsync(d => d.MaDot == maDot);
            if (existing == null) return false;

            context.DotHienMaus.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckExistsAsync(string maDot)
        {
            await using var context = new BloodDonateDbContext();
            return await context.DotHienMaus.AnyAsync(d => d.MaDot == maDot);
        }
    }
}
