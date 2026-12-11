using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class NguoiHienMauDao : INguoiHienMauDao
    {
        public async Task<List<NguoiHienMau>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            return await context.NguoiHienMaus
                .AsNoTracking()
                .OrderBy(n => n.MaNguoiHien)
                .ToListAsync();
        }

        public async Task<NguoiHienMau?> GetByIdAsync(string maNguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            return await context.NguoiHienMaus
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.MaNguoiHien == maNguoiHien);
        }

        public async Task<List<NguoiHienMau>> SearchAndFilterAsync(string? keyword, string? nhomMau, string? rhFactor, string? gioiTinh)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.NguoiHienMaus.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(n => n.MaNguoiHien.ToLower().Contains(kw)
                                      || n.HoTen.ToLower().Contains(kw)
                                      || (n.CCCD != null && n.CCCD.Contains(kw))
                                      || (n.SDT != null && n.SDT.Contains(kw))
                                      || (n.Email != null && n.Email.ToLower().Contains(kw))
                                      || (n.DiaChi != null && n.DiaChi.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(nhomMau) && nhomMau != "Tất cả")
            {
                query = query.Where(n => n.NhomMau == nhomMau);
            }

            if (!string.IsNullOrWhiteSpace(rhFactor) && rhFactor != "Tất cả")
            {
                query = query.Where(n => n.RhFactor == rhFactor);
            }

            if (!string.IsNullOrWhiteSpace(gioiTinh) && gioiTinh != "Tất cả")
            {
                query = query.Where(n => n.GioiTinh == gioiTinh);
            }

            return await query.OrderBy(n => n.MaNguoiHien).ToListAsync();
        }

        public async Task<bool> InsertAsync(NguoiHienMau nguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            context.NguoiHienMaus.Add(nguoiHien);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateAsync(NguoiHienMau nguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.NguoiHienMaus.FirstOrDefaultAsync(n => n.MaNguoiHien == nguoiHien.MaNguoiHien);
            if (existing == null) return false;

            existing.HoTen = nguoiHien.HoTen;
            existing.CCCD = nguoiHien.CCCD;
            existing.NgaySinh = nguoiHien.NgaySinh;
            existing.GioiTinh = nguoiHien.GioiTinh;
            existing.DiaChi = nguoiHien.DiaChi;
            existing.Email = nguoiHien.Email;
            existing.SDT = nguoiHien.SDT;
            existing.NhomMau = nguoiHien.NhomMau;
            existing.RhFactor = nguoiHien.RhFactor;
            if (nguoiHien.HinhAnh != null)
            {
                existing.HinhAnh = nguoiHien.HinhAnh;
            }

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string maNguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.NguoiHienMaus.FirstOrDefaultAsync(n => n.MaNguoiHien == maNguoiHien);
            if (existing == null) return false;

            context.NguoiHienMaus.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckExistsAsync(string maNguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            return await context.NguoiHienMaus.AnyAsync(n => n.MaNguoiHien == maNguoiHien);
        }

        public async Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaNguoiHien = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.NguoiHienMaus.AsNoTracking().Where(n => n.SDT == sdt);
            if (!string.IsNullOrEmpty(excludeMaNguoiHien))
            {
                query = query.Where(n => n.MaNguoiHien != excludeMaNguoiHien);
            }
            return await query.AnyAsync();
        }

        public async Task<bool> CheckCccdExistsAsync(string cccd, string? excludeMaNguoiHien = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.NguoiHienMaus.AsNoTracking().Where(n => n.CCCD == cccd);
            if (!string.IsNullOrEmpty(excludeMaNguoiHien))
            {
                query = query.Where(n => n.MaNguoiHien != excludeMaNguoiHien);
            }
            return await query.AnyAsync();
        }

        public async Task<List<DangKyHien>> GetHistoryByNguoiHienAsync(string maNguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where d.MaNguoiHien == maNguoiHien
                        orderby d.NgayDangKy descending
                        select new DangKyHien
                        {
                            MaDangKy = d.MaDangKy,
                            MaNguoiHien = d.MaNguoiHien,
                            MaDot = d.MaDot,
                            NgayDangKy = d.NgayDangKy,
                            NgayHien = d.NgayHien,
                            SoLuongMauHien = d.SoLuongMauHien,
                            TrangThai = d.TrangThai,
                            GhiChu = d.GhiChu,
                            TenDot = dt != null ? dt.TenDot : null
                        };

            return await query.ToListAsync();
        }
    }
}
