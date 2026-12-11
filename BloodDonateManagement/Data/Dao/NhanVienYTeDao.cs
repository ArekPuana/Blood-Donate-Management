using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class NhanVienYTeDao : INhanVienYTeDao
    {
        public async Task<List<NhanVienYTe>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from nv in context.NhanVienYTes.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on nv.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        orderby nv.MaNhanVien
                        select new NhanVienYTe
                        {
                            MaNhanVien = nv.MaNhanVien,
                            HoTen = nv.HoTen,
                            ChucVu = nv.ChucVu,
                            MaCoSo = nv.MaCoSo,
                            Email = nv.Email,
                            SDT = nv.SDT,
                            HinhAnh = nv.HinhAnh,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.ToListAsync();
        }

        public async Task<NhanVienYTe?> GetByIdAsync(string maNhanVien)
        {
            await using var context = new BloodDonateDbContext();
            var query = from nv in context.NhanVienYTes.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on nv.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        where nv.MaNhanVien == maNhanVien
                        select new NhanVienYTe
                        {
                            MaNhanVien = nv.MaNhanVien,
                            HoTen = nv.HoTen,
                            ChucVu = nv.ChucVu,
                            MaCoSo = nv.MaCoSo,
                            Email = nv.Email,
                            SDT = nv.SDT,
                            HinhAnh = nv.HinhAnh,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<NhanVienYTe>> SearchAsync(string? keyword, string? maCoSo)
        {
            await using var context = new BloodDonateDbContext();
            var query = from nv in context.NhanVienYTes.AsNoTracking()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on nv.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        select new
                        {
                            nv,
                            c
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => x.nv.MaNhanVien.ToLower().Contains(kw)
                                      || x.nv.HoTen.ToLower().Contains(kw)
                                      || (x.nv.ChucVu != null && x.nv.ChucVu.ToLower().Contains(kw))
                                      || (x.nv.Email != null && x.nv.Email.ToLower().Contains(kw))
                                      || (x.nv.SDT != null && x.nv.SDT.Contains(kw))
                                      || (x.c != null && x.c.TenCoSo.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(maCoSo) && maCoSo != "Tất cả")
            {
                query = query.Where(x => x.nv.MaCoSo == maCoSo);
            }

            var result = await query
                .OrderBy(x => x.nv.MaNhanVien)
                .Select(x => new NhanVienYTe
                {
                    MaNhanVien = x.nv.MaNhanVien,
                    HoTen = x.nv.HoTen,
                    ChucVu = x.nv.ChucVu,
                    MaCoSo = x.nv.MaCoSo,
                    Email = x.nv.Email,
                    SDT = x.nv.SDT,
                    HinhAnh = x.nv.HinhAnh,
                    TenCoSo = x.c != null ? x.c.TenCoSo : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<bool> InsertAsync(NhanVienYTe nhanVien)
        {
            await using var context = new BloodDonateDbContext();
            context.NhanVienYTes.Add(nhanVien);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateAsync(NhanVienYTe nhanVien)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.NhanVienYTes.FirstOrDefaultAsync(n => n.MaNhanVien == nhanVien.MaNhanVien);
            if (existing == null) return false;

            existing.HoTen = nhanVien.HoTen;
            existing.ChucVu = nhanVien.ChucVu;
            existing.MaCoSo = nhanVien.MaCoSo;
            existing.Email = nhanVien.Email;
            existing.SDT = nhanVien.SDT;
            if (nhanVien.HinhAnh != null)
            {
                existing.HinhAnh = nhanVien.HinhAnh;
            }

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string maNhanVien)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.NhanVienYTes.FirstOrDefaultAsync(n => n.MaNhanVien == maNhanVien);
            if (existing == null) return false;

            context.NhanVienYTes.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckExistsAsync(string maNhanVien)
        {
            await using var context = new BloodDonateDbContext();
            return await context.NhanVienYTes.AnyAsync(n => n.MaNhanVien == maNhanVien);
        }

        public async Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaNhanVien = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.NhanVienYTes.AsNoTracking().Where(n => n.SDT == sdt);
            if (!string.IsNullOrEmpty(excludeMaNhanVien))
            {
                query = query.Where(n => n.MaNhanVien != excludeMaNhanVien);
            }
            return await query.AnyAsync();
        }
    }
}
