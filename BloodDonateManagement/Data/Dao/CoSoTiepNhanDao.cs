using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class CoSoTiepNhanDao : ICoSoTiepNhanDao
    {
        public async Task<List<CoSoTiepNhan>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            return await context.CoSoTiepNhans
                .AsNoTracking()
                .OrderBy(c => c.MaCoSo)
                .ToListAsync();
        }

        public async Task<CoSoTiepNhan?> GetByIdAsync(string maCoSo)
        {
            await using var context = new BloodDonateDbContext();
            return await context.CoSoTiepNhans
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.MaCoSo == maCoSo);
        }

        public async Task<List<CoSoTiepNhan>> SearchAsync(string keyword)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.CoSoTiepNhans.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(c => c.MaCoSo.ToLower().Contains(kw)
                                      || c.TenCoSo.ToLower().Contains(kw)
                                      || (c.DiaChi != null && c.DiaChi.ToLower().Contains(kw))
                                      || (c.SDT != null && c.SDT.ToLower().Contains(kw))
                                      || (c.Email != null && c.Email.ToLower().Contains(kw))
                                      || (c.LoaiCoSo != null && c.LoaiCoSo.ToLower().Contains(kw)));
            }

            return await query.OrderBy(c => c.MaCoSo).ToListAsync();
        }

        public async Task<bool> InsertAsync(CoSoTiepNhan coSo)
        {
            await using var context = new BloodDonateDbContext();
            context.CoSoTiepNhans.Add(coSo);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateAsync(CoSoTiepNhan coSo)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.CoSoTiepNhans.FirstOrDefaultAsync(c => c.MaCoSo == coSo.MaCoSo);
            if (existing == null) return false;

            existing.TenCoSo = coSo.TenCoSo;
            existing.DiaChi = coSo.DiaChi;
            existing.SDT = coSo.SDT;
            existing.Email = coSo.Email;
            existing.LoaiCoSo = coSo.LoaiCoSo;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string maCoSo)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.CoSoTiepNhans.FirstOrDefaultAsync(c => c.MaCoSo == maCoSo);
            if (existing == null) return false;

            context.CoSoTiepNhans.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckExistsAsync(string maCoSo)
        {
            await using var context = new BloodDonateDbContext();
            return await context.CoSoTiepNhans.AnyAsync(c => c.MaCoSo == maCoSo);
        }

        public async Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaCoSo = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.CoSoTiepNhans.AsNoTracking().Where(c => c.SDT == sdt);
            if (!string.IsNullOrEmpty(excludeMaCoSo))
            {
                query = query.Where(c => c.MaCoSo != excludeMaCoSo);
            }
            return await query.AnyAsync();
        }
    }
}
