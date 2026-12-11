using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class KetQuaKhamDao : IKetQuaKhamDao
    {
        public async Task<List<KetQuaKham>> GetAllAsync()
        {
            await using var context = new BloodDonateDbContext();
            var query = from k in context.KetQuaKhams.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on k.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        join d in context.DangKyHiens.AsNoTracking() on k.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join nh in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals nh.MaNguoiHien into nhGroup
                        from donor in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        orderby k.NgayKham descending, k.MaKetQua descending
                        select new KetQuaKham
                        {
                            MaKetQua = k.MaKetQua,
                            MaDangKy = k.MaDangKy,
                            MaNhanVien = k.MaNhanVien,
                            HuyetAp = k.HuyetAp,
                            NhipTim = k.NhipTim,
                            HbLevel = k.HbLevel,
                            KetLuan = k.KetLuan,
                            NgayKham = k.NgayKham,
                            GhiChu = k.GhiChu,
                            HoTenNhanVien = n != null ? n.HoTen : null,
                            HoTenNguoiHien = donor != null ? donor.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            TrangThaiDangKy = dg != null ? dg.TrangThai : null
                        };

            return await query.ToListAsync();
        }

        public async Task<KetQuaKham?> GetByIdAsync(int maKetQua)
        {
            await using var context = new BloodDonateDbContext();
            var query = from k in context.KetQuaKhams.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on k.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        join d in context.DangKyHiens.AsNoTracking() on k.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join nh in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals nh.MaNguoiHien into nhGroup
                        from donor in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where k.MaKetQua == maKetQua
                        select new KetQuaKham
                        {
                            MaKetQua = k.MaKetQua,
                            MaDangKy = k.MaDangKy,
                            MaNhanVien = k.MaNhanVien,
                            HuyetAp = k.HuyetAp,
                            NhipTim = k.NhipTim,
                            HbLevel = k.HbLevel,
                            KetLuan = k.KetLuan,
                            NgayKham = k.NgayKham,
                            GhiChu = k.GhiChu,
                            HoTenNhanVien = n != null ? n.HoTen : null,
                            HoTenNguoiHien = donor != null ? donor.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            TrangThaiDangKy = dg != null ? dg.TrangThai : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<KetQuaKham?> GetByDangKyIdAsync(int maDangKy)
        {
            await using var context = new BloodDonateDbContext();
            var query = from k in context.KetQuaKhams.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on k.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        join d in context.DangKyHiens.AsNoTracking() on k.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join nh in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals nh.MaNguoiHien into nhGroup
                        from donor in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        where k.MaDangKy == maDangKy
                        select new KetQuaKham
                        {
                            MaKetQua = k.MaKetQua,
                            MaDangKy = k.MaDangKy,
                            MaNhanVien = k.MaNhanVien,
                            HuyetAp = k.HuyetAp,
                            NhipTim = k.NhipTim,
                            HbLevel = k.HbLevel,
                            KetLuan = k.KetLuan,
                            NgayKham = k.NgayKham,
                            GhiChu = k.GhiChu,
                            HoTenNhanVien = n != null ? n.HoTen : null,
                            HoTenNguoiHien = donor != null ? donor.HoTen : null,
                            TenDot = dt != null ? dt.TenDot : null,
                            TrangThaiDangKy = dg != null ? dg.TrangThai : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<KetQuaKham>> SearchAndFilterAsync(string? keyword, string? ketLuan, string? maNhanVien, DateTime? fromDate, DateTime? toDate)
        {
            await using var context = new BloodDonateDbContext();
            var query = from k in context.KetQuaKhams.AsNoTracking()
                        join nv in context.NhanVienYTes.AsNoTracking() on k.MaNhanVien equals nv.MaNhanVien into nvGroup
                        from n in nvGroup.DefaultIfEmpty()
                        join d in context.DangKyHiens.AsNoTracking() on k.MaDangKy equals d.MaDangKy into dGroup
                        from dg in dGroup.DefaultIfEmpty()
                        join nh in context.NguoiHienMaus.AsNoTracking() on dg.MaNguoiHien equals nh.MaNguoiHien into nhGroup
                        from donor in nhGroup.DefaultIfEmpty()
                        join dot in context.DotHienMaus.AsNoTracking() on dg.MaDot equals dot.MaDot into dotGroup
                        from dt in dotGroup.DefaultIfEmpty()
                        select new
                        {
                            k,
                            n,
                            dg,
                            donor,
                            dt
                        };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => (x.donor != null && x.donor.HoTen.ToLower().Contains(kw))
                                      || (x.n != null && x.n.HoTen.ToLower().Contains(kw))
                                      || (x.dt != null && x.dt.TenDot.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(ketLuan) && ketLuan != "Tất cả")
            {
                query = query.Where(x => x.k.KetLuan == ketLuan);
            }

            if (!string.IsNullOrWhiteSpace(maNhanVien) && maNhanVien != "Tất cả")
            {
                query = query.Where(x => x.k.MaNhanVien == maNhanVien);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.k.NgayKham >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.k.NgayKham <= toDate.Value.Date);
            }

            var result = await query
                .OrderByDescending(x => x.k.NgayKham)
                .ThenByDescending(x => x.k.MaKetQua)
                .Select(x => new KetQuaKham
                {
                    MaKetQua = x.k.MaKetQua,
                    MaDangKy = x.k.MaDangKy,
                    MaNhanVien = x.k.MaNhanVien,
                    HuyetAp = x.k.HuyetAp,
                    NhipTim = x.k.NhipTim,
                    HbLevel = x.k.HbLevel,
                    KetLuan = x.k.KetLuan,
                    NgayKham = x.k.NgayKham,
                    GhiChu = x.k.GhiChu,
                    HoTenNhanVien = x.n != null ? x.n.HoTen : null,
                    HoTenNguoiHien = x.donor != null ? x.donor.HoTen : null,
                    TenDot = x.dt != null ? x.dt.TenDot : null,
                    TrangThaiDangKy = x.dg != null ? x.dg.TrangThai : null
                })
                .ToListAsync();

            return result;
        }

        public async Task<int> InsertAsync(KetQuaKham ketQua, SqlConnection? externalConn = null, SqlTransaction? externalTran = null)
        {
            await using var context = new BloodDonateDbContext();
            var entity = new KetQuaKham
            {
                MaDangKy = ketQua.MaDangKy,
                MaNhanVien = ketQua.MaNhanVien,
                HuyetAp = ketQua.HuyetAp,
                NhipTim = ketQua.NhipTim,
                HbLevel = ketQua.HbLevel,
                KetLuan = ketQua.KetLuan,
                NgayKham = ketQua.NgayKham,
                GhiChu = ketQua.GhiChu
            };
            context.KetQuaKhams.Add(entity);
            await context.SaveChangesAsync();
            ketQua.MaKetQua = entity.MaKetQua;
            return entity.MaKetQua;
        }

        public async Task<bool> UpdateAsync(KetQuaKham ketQua)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.KetQuaKhams.FirstOrDefaultAsync(k => k.MaKetQua == ketQua.MaKetQua);
            if (existing == null) return false;

            existing.MaDangKy = ketQua.MaDangKy;
            existing.MaNhanVien = ketQua.MaNhanVien;
            existing.HuyetAp = ketQua.HuyetAp;
            existing.NhipTim = ketQua.NhipTim;
            existing.HbLevel = ketQua.HbLevel;
            existing.KetLuan = ketQua.KetLuan;
            existing.NgayKham = ketQua.NgayKham;
            existing.GhiChu = ketQua.GhiChu;

            var result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int maKetQua)
        {
            await using var context = new BloodDonateDbContext();
            var existing = await context.KetQuaKhams.FirstOrDefaultAsync(k => k.MaKetQua == maKetQua);
            if (existing == null) return false;

            if (existing.MaDangKy.HasValue)
            {
                var hasBag = await context.TuiMaus.AnyAsync(t => t.MaDangKy == existing.MaDangKy.Value);
                var reg = await context.DangKyHiens.FirstOrDefaultAsync(d => d.MaDangKy == existing.MaDangKy.Value);
                if (hasBag || (reg != null && reg.TrangThai == "Đã hiến"))
                {
                    throw new InvalidOperationException("Không thể xóa kết quả khám sàng lọc của hồ sơ đã hoàn tất lấy máu.");
                }

                if (reg != null && reg.TrangThai != "Đã hủy")
                {
                    reg.TrangThai = "Đã đăng ký";
                }
            }

            context.KetQuaKhams.Remove(existing);
            var result = await context.SaveChangesAsync();
            return result > 0;
        }
    }
}
