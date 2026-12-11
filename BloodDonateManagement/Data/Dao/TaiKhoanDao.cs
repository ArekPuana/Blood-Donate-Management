using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class TaiKhoanDao : ITaiKhoanDao
    {
        public async Task<List<TaiKhoan>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from tk in context.TaiKhoans.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on tk.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        orderby tk.MaTaiKhoan
                        select new TaiKhoan
                        {
                            MaTaiKhoan = tk.MaTaiKhoan,
                            TenDangNhap = tk.TenDangNhap,
                            MatKhau = tk.MatKhau,
                            MaNhanVien = tk.MaNhanVien,
                            VaiTro = tk.VaiTro,
                            TrangThai = tk.TrangThai,
                            TenNhanVien = n != null ? n.HoTen : null
                        };

            return await query.ToListAsync();
        }

        public async Task<TaiKhoan?> GetByIdAsync(int maTaiKhoan)
        {
            await using var context = new BloodDonateDbContext();
            var query = from tk in context.TaiKhoans.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on tk.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        where tk.MaTaiKhoan == maTaiKhoan
                        select new TaiKhoan
                        {
                            MaTaiKhoan = tk.MaTaiKhoan,
                            TenDangNhap = tk.TenDangNhap,
                            MatKhau = tk.MatKhau,
                            MaNhanVien = tk.MaNhanVien,
                            VaiTro = tk.VaiTro,
                            TrangThai = tk.TrangThai,
                            TenNhanVien = n != null ? n.HoTen : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<TaiKhoan?> GetByUsernameAsync(string tenDangNhap)
        {
            await using var context = new BloodDonateDbContext();
            var query = from tk in context.TaiKhoans.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on tk.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        where tk.TenDangNhap == tenDangNhap
                        select new TaiKhoan
                        {
                            MaTaiKhoan = tk.MaTaiKhoan,
                            TenDangNhap = tk.TenDangNhap,
                            MatKhau = tk.MatKhau,
                            MaNhanVien = tk.MaNhanVien,
                            VaiTro = tk.VaiTro,
                            TrangThai = tk.TrangThai,
                            TenNhanVien = n != null ? n.HoTen : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<TaiKhoan>> SearchAsync(string? keyword, string? vaiTro, bool? trangThai)
        {
            await using var context = new BloodDonateDbContext();
            var query = from tk in context.TaiKhoans.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on tk.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        select new
                        {
                            tk,
                            n
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => x.tk.TenDangNhap.ToLower().Contains(kw)
                                      || (x.tk.MaNhanVien != null && x.tk.MaNhanVien.ToLower().Contains(kw))
                                      || (x.n != null && x.n.HoTen.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(vaiTro) && vaiTro != "Tất cả")
            {
                query = query.Where(x => x.tk.VaiTro == vaiTro);
            }

            if (trangThai.HasValue)
            {
                query = query.Where(x => x.tk.TrangThai == trangThai.Value);
            }

            var result = await query
                .OrderBy(x => x.tk.MaTaiKhoan)
                .Select(x => new TaiKhoan
                {
                    MaTaiKhoan = x.tk.MaTaiKhoan,
                    TenDangNhap = x.tk.TenDangNhap,
                    MatKhau = x.tk.MatKhau,
                    MaNhanVien = x.tk.MaNhanVien,
                    VaiTro = x.tk.VaiTro,
                    TrangThai = x.tk.TrangThai,
                    TenNhanVien = x.n != null ? x.n.HoTen : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<int> InsertAsync(TaiKhoan taiKhoan)
        {
            await using var context = new BloodDonateDbContext();
            var entity = new TaiKhoan
            {
                TenDangNhap = taiKhoan.TenDangNhap,
                MatKhau = taiKhoan.MatKhau,
                MaNhanVien = taiKhoan.MaNhanVien,
                VaiTro = taiKhoan.VaiTro,
                TrangThai = taiKhoan.TrangThai
            };
            context.TaiKhoans.Add(entity);
            await context.SaveChangesAsync();
            taiKhoan.MaTaiKhoan = entity.MaTaiKhoan;
            return entity.MaTaiKhoan;
        }

        public async Task<bool> UpdateAsync(TaiKhoan taiKhoan)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TaiKhoans.FirstOrDefaultAsync(t => t.MaTaiKhoan == taiKhoan.MaTaiKhoan);
            if (existing == null) return false;

            existing.MaNhanVien = taiKhoan.MaNhanVien;
            existing.VaiTro = taiKhoan.VaiTro;
            existing.TrangThai = taiKhoan.TrangThai;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdatePasswordAsync(int maTaiKhoan, string matKhau)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TaiKhoans.FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan);
            if (existing == null) return false;

            existing.MatKhau = matKhau;
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int maTaiKhoan)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.TaiKhoans.FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan);
            if (existing == null) return false;

            context.TaiKhoans.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckUsernameExistsAsync(string tenDangNhap, int? excludeMaTaiKhoan = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.TaiKhoans.AsNoTracking().Where(t => t.TenDangNhap == tenDangNhap);
            if (excludeMaTaiKhoan.HasValue)
            {
                query = query.Where(t => t.MaTaiKhoan != excludeMaTaiKhoan.Value);
            }
            return await query.AnyAsync();
        }
    }
}
