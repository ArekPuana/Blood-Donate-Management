using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class DangKyHienDao : IDangKyHienDao
    {
        public async Task<List<DangKyHien>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on d.MaNguoiHien equals n.MaNguoiHien into nhGroup
                        from nh in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        join k in context.KetQuaKhams.AsNoTracking() on d.MaDangKy equals k.MaDangKy into kGroup
                        from kq in kGroup.DefaultIfEmpty()
                        orderby d.NgayDangKy descending, d.MaDangKy descending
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
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            MaKetQua = kq != null ? (int?)kq.MaKetQua : null,
                            HuyetApKham = kq != null ? kq.HuyetAp : null,
                            NhipTimKham = kq != null ? kq.NhipTim : null,
                            HbLevelKham = kq != null ? kq.HbLevel : null,
                            KetLuanKham = kq != null ? kq.KetLuan : null,
                            NgayKham = kq != null ? (DateTime?)kq.NgayKham : null
                        };

            return await query.ToListAsync();
        }

        public async Task<DangKyHien?> GetByIdAsync(int maDangKy)
        {
            await using var context = new BloodDonateDbContext();
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on d.MaNguoiHien equals n.MaNguoiHien into nhGroup
                        from nh in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        join k in context.KetQuaKhams.AsNoTracking() on d.MaDangKy equals k.MaDangKy into kGroup
                        from kq in kGroup.DefaultIfEmpty()
                        where d.MaDangKy == maDangKy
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
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            MaKetQua = kq != null ? (int?)kq.MaKetQua : null,
                            HuyetApKham = kq != null ? kq.HuyetAp : null,
                            NhipTimKham = kq != null ? kq.NhipTim : null,
                            HbLevelKham = kq != null ? kq.HbLevel : null,
                            KetLuanKham = kq != null ? kq.KetLuan : null,
                            NgayKham = kq != null ? (DateTime?)kq.NgayKham : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<DangKyHien>> SearchAndFilterAsync(string? keyword, string? maDot, string? trangThai, string? nhomMau, DateTime? fromDate, DateTime? toDate)
        {
            await using var context = new BloodDonateDbContext();
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on d.MaNguoiHien equals n.MaNguoiHien into nhGroup
                        from nh in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        join k in context.KetQuaKhams.AsNoTracking() on d.MaDangKy equals k.MaDangKy into kGroup
                        from kq in kGroup.DefaultIfEmpty()
                        select new
                        {
                            d,
                            nh,
                            dt,
                            kq
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => (x.nh != null && x.nh.HoTen.ToLower().Contains(kw))
                                      || (x.nh != null && x.nh.CCCD != null && x.nh.CCCD.Contains(kw))
                                      || (x.nh != null && x.nh.SDT != null && x.nh.SDT.Contains(kw))
                                      || (x.d.MaNguoiHien != null && x.d.MaNguoiHien.ToLower().Contains(kw))
                                      || (x.dt != null && x.dt.TenDot.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(maDot) && maDot != "Tất cả")
            {
                query = query.Where(x => x.d.MaDot == maDot);
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            {
                query = query.Where(x => x.d.TrangThai == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(nhomMau) && nhomMau != "Tất cả")
            {
                query = query.Where(x => x.nh != null && x.nh.NhomMau == nhomMau);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.d.NgayDangKy >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.d.NgayDangKy <= toDate.Value.Date);
            }

            var result = await query
                .OrderByDescending(x => x.d.NgayDangKy)
                .ThenByDescending(x => x.d.MaDangKy)
                .Select(x => new DangKyHien
                {
                    MaDangKy = x.d.MaDangKy,
                    MaNguoiHien = x.d.MaNguoiHien,
                    MaDot = x.d.MaDot,
                    NgayDangKy = x.d.NgayDangKy,
                    NgayHien = x.d.NgayHien,
                    SoLuongMauHien = x.d.SoLuongMauHien,
                    TrangThai = x.d.TrangThai,
                    GhiChu = x.d.GhiChu,
                    HoTenNguoiHien = x.nh != null ? x.nh.HoTen : null,
                    SDTNguoiHien = x.nh != null ? x.nh.SDT : null,
                    NhomMauNguoiHien = x.nh != null ? x.nh.NhomMau : null,
                    RhFactorNguoiHien = x.nh != null ? x.nh.RhFactor : null,
                    TenDot = x.dt != null ? x.dt.TenDot : null,
                    MaKetQua = x.kq != null ? (int?)x.kq.MaKetQua : null,
                    HuyetApKham = x.kq != null ? x.kq.HuyetAp : null,
                    NhipTimKham = x.kq != null ? x.kq.NhipTim : null,
                    HbLevelKham = x.kq != null ? x.kq.HbLevel : null,
                    KetLuanKham = x.kq != null ? x.kq.KetLuan : null,
                    NgayKham = x.kq != null ? (DateTime?)x.kq.NgayKham : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<List<DangKyHien>> GetEligibleForScreeningAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join n in context.NguoiHienMaus.AsNoTracking() on d.MaNguoiHien equals n.MaNguoiHien into nhGroup
                        from nh in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        join k in context.KetQuaKhams.AsNoTracking() on d.MaDangKy equals k.MaDangKy into kGroup
                        from kq in kGroup.DefaultIfEmpty()
                        where d.TrangThai == "Đã đăng ký" || d.TrangThai == "Đã khám"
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
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            MaKetQua = kq != null ? (int?)kq.MaKetQua : null,
                            HuyetApKham = kq != null ? kq.HuyetAp : null,
                            NhipTimKham = kq != null ? kq.NhipTim : null,
                            HbLevelKham = kq != null ? kq.HbLevel : null,
                            KetLuanKham = kq != null ? kq.KetLuan : null,
                            NgayKham = kq != null ? (DateTime?)kq.NgayKham : null
                        };

            return await query.ToListAsync();
        }

        public async Task<List<DangKyHien>> GetEligibleForDonationAsync()
        {
            await using var context = new BloodDonateDbContext();
            // Bắt buộc phải có kết quả khám sàng lọc (INNER JOIN KetQuaKham) với Kết luận = 'Đủ điều kiện'
            // và chưa được lấy túi máu nào trong kho
            var query = from d in context.DangKyHiens.AsNoTracking()
                        join k in context.KetQuaKhams.AsNoTracking() on d.MaDangKy equals k.MaDangKy
                        join n in context.NguoiHienMaus.AsNoTracking() on d.MaNguoiHien equals n.MaNguoiHien into nhGroup
                        from nh in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on d.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where k.KetLuan == "Đủ điều kiện"
                           && (d.TrangThai == "Đủ điều kiện" || d.TrangThai == "Đã khám")
                           && !context.TuiMaus.Any(tm => tm.MaDangKy == d.MaDangKy)
                        orderby k.NgayKham descending, d.NgayDangKy descending
                        select new DangKyHien
                        {
                            MaDangKy = d.MaDangKy,
                            MaNguoiHien = d.MaNguoiHien,
                            MaDot = d.MaDot,
                            NgayDangKy = d.NgayDangKy,
                            NgayHien = d.NgayHien,
                            SoLuongMauHien = d.SoLuongMauHien,
                            TrangThai = "Đủ điều kiện",
                            GhiChu = d.GhiChu,
                            HoTenNguoiHien = nh != null ? nh.HoTen : null,
                            SDTNguoiHien = nh != null ? nh.SDT : null,
                            NhomMauNguoiHien = nh != null ? nh.NhomMau : null,
                            RhFactorNguoiHien = nh != null ? nh.RhFactor : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            MaKetQua = k.MaKetQua,
                            HuyetApKham = k.HuyetAp,
                            NhipTimKham = k.NhipTim,
                            HbLevelKham = k.HbLevel,
                            KetLuanKham = k.KetLuan,
                            NgayKham = k.NgayKham
                        };

            return await query.ToListAsync();
        }

        public async Task<int> InsertAsync(DangKyHien dangKy)
        {
            await using var context = new BloodDonateDbContext();
            var entity = new DangKyHien
            {
                MaNguoiHien = dangKy.MaNguoiHien,
                MaDot = dangKy.MaDot,
                NgayDangKy = dangKy.NgayDangKy,
                NgayHien = dangKy.NgayHien,
                SoLuongMauHien = dangKy.SoLuongMauHien,
                TrangThai = dangKy.TrangThai ?? "Đã đăng ký",
                GhiChu = dangKy.GhiChu
            };
            context.DangKyHiens.Add(entity);
            await context.SaveChangesAsync();
            dangKy.MaDangKy = entity.MaDangKy;
            return entity.MaDangKy;
        }

        public async Task<bool> UpdateAsync(DangKyHien dangKy)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.DangKyHiens.FirstOrDefaultAsync(d => d.MaDangKy == dangKy.MaDangKy);
            if (existing == null) return false;

            existing.MaNguoiHien = dangKy.MaNguoiHien;
            existing.MaDot = dangKy.MaDot;
            existing.NgayDangKy = dangKy.NgayDangKy;
            existing.NgayHien = dangKy.NgayHien;
            existing.SoLuongMauHien = dangKy.SoLuongMauHien;
            existing.TrangThai = dangKy.TrangThai;
            existing.GhiChu = dangKy.GhiChu;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateStatusAsync(int maDangKy, string trangThai)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.DangKyHiens.FirstOrDefaultAsync(d => d.MaDangKy == maDangKy);
            if (existing == null) return false;

            existing.TrangThai = trangThai;
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int maDangKy)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.DangKyHiens.FirstOrDefaultAsync(d => d.MaDangKy == maDangKy);
            if (existing == null) return false;

            context.DangKyHiens.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckRegistrationExistsAsync(string maNguoiHien, string maDot, int? excludeMaDangKy = null)
        {
            await using var context = new BloodDonateDbContext();
            var query = context.DangKyHiens.AsNoTracking()
                .Where(d => d.MaNguoiHien == maNguoiHien && d.MaDot == maDot);

            if (excludeMaDangKy.HasValue)
            {
                query = query.Where(d => d.MaDangKy != excludeMaDangKy.Value);
            }

            return await query.AnyAsync();
        }
    }
}
