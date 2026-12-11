using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class GiayChungNhanDao : IGiayChungNhanDao
    {
        public async Task<List<GiayChungNhan>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from g in context.GiayChungNhans.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on g.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join d in context.DotHienMaus.AsNoTracking() on g.MaDot equals d.MaDot into dGroup
                        from dt in dGroup.DefaultIfEmpty()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dt.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        orderby g.NgayCap descending, g.MaGiay descending
                        select new GiayChungNhan
                        {
                            MaGiay = g.MaGiay,
                            MaNguoiHien = g.MaNguoiHien,
                            MaDot = g.MaDot,
                            NgayCap = g.NgayCap,
                            SoLanHien = g.SoLanHien,
                            GhiChu = g.GhiChu,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.ToListAsync();
        }

        public async Task<GiayChungNhan?> GetByIdAsync(int maGiay)
        {
            await using var context = new BloodDonateDbContext();
            var query = from g in context.GiayChungNhans.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on g.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join d in context.DotHienMaus.AsNoTracking() on g.MaDot equals d.MaDot into dGroup
                        from dt in dGroup.DefaultIfEmpty()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dt.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        where g.MaGiay == maGiay
                        select new GiayChungNhan
                        {
                            MaGiay = g.MaGiay,
                            MaNguoiHien = g.MaNguoiHien,
                            MaDot = g.MaDot,
                            NgayCap = g.NgayCap,
                            SoLanHien = g.SoLanHien,
                            GhiChu = g.GhiChu,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            TenCoSo = c != null ? c.TenCoSo : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<GiayChungNhan>> SearchAndFilterAsync(string? keyword, string? maDot, DateTime? fromDate, DateTime? toDate)
        {
            await using var context = new BloodDonateDbContext();
            var query = from g in context.GiayChungNhans.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on g.MaNguoiHien equals n.MaNguoiHien into nGroup
                        from nh in nGroup.DefaultIfEmpty()
                        join d in context.DotHienMaus.AsNoTracking() on g.MaDot equals d.MaDot into dGroup
                        from dt in dGroup.DefaultIfEmpty()
                        join cs in context.CoSoTiepNhans.AsNoTracking() on dt.MaCoSo equals cs.MaCoSo into csGroup
                        from c in csGroup.DefaultIfEmpty()
                        select new
                        {
                            g,
                            nh,
                            dt,
                            c
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => (x.nh != null && x.nh.HoTen.ToLower().Contains(kw))
                                      || (x.nh != null && x.nh.SDT != null && x.nh.SDT.Contains(kw))
                                      || (x.g.MaNguoiHien != null && x.g.MaNguoiHien.ToLower().Contains(kw))
                                      || (x.dt != null && x.dt.TenDot.ToLower().Contains(kw))
                                      || (x.c != null && x.c.TenCoSo.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(maDot) && maDot != "Tất cả")
            {
                query = query.Where(x => x.g.MaDot == maDot);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.g.NgayCap >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.g.NgayCap <= toDate.Value.Date);
            }

            var result = await query
                .OrderByDescending(x => x.g.NgayCap)
                .ThenByDescending(x => x.g.MaGiay)
                .Select(x => new GiayChungNhan
                {
                    MaGiay = x.g.MaGiay,
                    MaNguoiHien = x.g.MaNguoiHien,
                    MaDot = x.g.MaDot,
                    NgayCap = x.g.NgayCap,
                    SoLanHien = x.g.SoLanHien,
                    GhiChu = x.g.GhiChu,
                    HoTenNguoiHien = x.nh != null ? x.nh.HoTen : null,
                    SDTNguoiHien = x.nh != null ? x.nh.SDT : null,
                    NhomMauNguoiHien = x.nh != null ? x.nh.NhomMau : null,
                    RhFactorNguoiHien = x.nh != null ? x.nh.RhFactor : null,
                    TenDot = x.dt != null ? x.dt.TenDot : null,
                    TenCoSo = x.c != null ? x.c.TenCoSo : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<int> InsertAsync(GiayChungNhan giayChungNhan)
        {
            await using var context = new BloodDonateDbContext();
            
            // Tự động tính số lần hiến nếu chưa có hoặc bằng 0 bằng hàm nghiệp vụ
            if (!giayChungNhan.SoLanHien.HasValue || giayChungNhan.SoLanHien <= 0)
            {
                var count = await context.DangKyHiens.CountAsync(d => d.MaNguoiHien == giayChungNhan.MaNguoiHien && d.TrangThai == "Đã hiến");
                giayChungNhan.SoLanHien = count > 0 ? count : 1;
            }

            var entity = new GiayChungNhan
            {
                MaNguoiHien = giayChungNhan.MaNguoiHien,
                MaDot = giayChungNhan.MaDot,
                NgayCap = giayChungNhan.NgayCap,
                SoLanHien = giayChungNhan.SoLanHien,
                GhiChu = giayChungNhan.GhiChu
            };
            context.GiayChungNhans.Add(entity);
            await context.SaveChangesAsync();
            giayChungNhan.MaGiay = entity.MaGiay;
            return entity.MaGiay;
        }

        public async Task<bool> UpdateAsync(GiayChungNhan giayChungNhan)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.GiayChungNhans.FirstOrDefaultAsync(g => g.MaGiay == giayChungNhan.MaGiay);
            if (existing == null) return false;

            existing.MaNguoiHien = giayChungNhan.MaNguoiHien;
            existing.MaDot = giayChungNhan.MaDot;
            existing.NgayCap = giayChungNhan.NgayCap;
            existing.SoLanHien = giayChungNhan.SoLanHien;
            existing.GhiChu = giayChungNhan.GhiChu;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int maGiay)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.GiayChungNhans.FirstOrDefaultAsync(g => g.MaGiay == maGiay);
            if (existing == null) return false;

            context.GiayChungNhans.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<int> CountDonationsByDonorAsync(string maNguoiHien)
        {
            await using var context = new BloodDonateDbContext();
            return await context.DangKyHiens.CountAsync(d => d.MaNguoiHien == maNguoiHien && d.TrangThai == "Đã hiến");
        }
    }
}
