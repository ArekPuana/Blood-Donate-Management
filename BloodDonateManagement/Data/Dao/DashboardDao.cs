using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public class DashboardDao : IDashboardDao
    {
        public async Task<DashboardSummary> GetDashboardSummaryAsync()
        {
            await new TuiMauDao().AutoSyncExpiredBloodBagsAsync();
            var summary = new DashboardSummary();
            await using var context = new BloodDonateDbContext();
            var today = DateTime.Today;
            var expiringLimit = today.AddDays(7);

            // 1. Total counts
            summary.TongNguoiHien = await context.NguoiHienMaus.CountAsync();
            summary.TongDotHien = await context.DotHienMaus.CountAsync();
            summary.DotDangDienRa = await context.DotHienMaus.CountAsync(d => d.TrangThai == "Đang diễn ra");
            summary.TongLuotDangKy = await context.DangKyHiens.CountAsync();
            summary.SoNguoiDaHien = await context.DangKyHiens.CountAsync(d => d.TrangThai == "Đã hiến");
            summary.SoNguoiDuDieuKien = await context.DangKyHiens.CountAsync(d => d.TrangThai == "Đủ điều kiện");

            // Real-time blood bag calculations
            summary.SoTuiMauDangLuuTru = await context.TuiMaus.CountAsync(tm => 
                tm.TrangThai == "Đang lưu trữ" && (tm.HanSuDung == null || tm.HanSuDung >= today));

            summary.SoTuiMauHetHan = await context.TuiMaus.CountAsync(tm => 
                tm.TrangThai == "Hết hạn" || (tm.TrangThai == "Đang lưu trữ" && tm.HanSuDung != null && tm.HanSuDung < today));

            summary.SoTuiMauSapHetHan = await context.TuiMaus.CountAsync(tm => 
                tm.TrangThai == "Đang lưu trữ" && tm.HanSuDung != null && tm.HanSuDung >= today && tm.HanSuDung <= expiringLimit);

            // 2. Blood group distribution
            var bloodGroups = await context.NguoiHienMaus
                .AsNoTracking()
                .GroupBy(n => n.NhomMau ?? "Chưa xác định")
                .Select(g => new
                {
                    NhomMau = g.Key,
                    SoLuong = g.Count()
                })
                .OrderByDescending(g => g.SoLuong)
                .ToListAsync();

            var totalDonors = summary.TongNguoiHien > 0 ? summary.TongNguoiHien : 1;
            summary.NhomMauStats = bloodGroups.Select(bg => new BloodGroupStat
            {
                NhomMau = bg.NhomMau,
                SoLuong = bg.SoLuong,
                TiLePhanTram = Math.Round((double)bg.SoLuong * 100 / totalDonors, 1)
            }).ToList();

            // 3. Registration status distribution
            var regStats = await context.DangKyHiens
                .AsNoTracking()
                .GroupBy(d => d.TrangThai ?? "Khác")
                .Select(g => new StatusStat
                {
                    TrangThai = g.Key,
                    SoLuong = g.Count()
                })
                .ToListAsync();
            summary.TrangThaiDangKyStats = regStats;

            // 4. Blood bag status distribution (Real-time grouped)
            var allBags = await context.TuiMaus.AsNoTracking().ToListAsync();
            var bagStatusGroups = allBags
                .GroupBy(tm => tm.TrangThai ?? "Khác")
                .Select(g => new StatusStat
                {
                    TrangThai = g.Key,
                    SoLuong = g.Count()
                })
                .ToList();
            summary.TrangThaiTuiMauStats = bagStatusGroups;

            // 5. Monthly trends (Last 6 months)
            var sixMonthsAgo = today.AddMonths(-6);
            var monthlyData = await context.DangKyHiens
                .AsNoTracking()
                .Where(d => d.NgayDangKy >= sixMonthsAgo)
                .GroupBy(d => new { Nam = d.NgayDangKy.Year, Thang = d.NgayDangKy.Month })
                .Select(g => new MonthlyStat
                {
                    Nam = g.Key.Nam,
                    Thang = g.Key.Thang,
                    SoLuong = g.Count()
                })
                .OrderBy(m => m.Nam)
                .ThenBy(m => m.Thang)
                .ToListAsync();
            summary.LuotHienTheoThang = monthlyData;

            // 6. Expiring soon blood bags list (top 5)
            var expiringQuery = from tm in context.TuiMaus.AsNoTracking()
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

            var expiringRaw = await expiringQuery.Take(5).ToListAsync();
            summary.TuiMauSapHetHanList = expiringRaw.Select(x =>
            {
                var bag = x.tm;
                bag.HoTenNguoiHien = x.HoTenNguoiHien;
                bag.TenDot = x.TenDot;
                return bag;
            }).ToList();

            // 7. Active campaigns list (top 5)
            var dotQuery = from dot in context.DotHienMaus.AsNoTracking()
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
                               TenCoSo = c != null ? c.TenCoSo : null,
                               TrangThai = dot.TrangThai
                           };

            summary.DotHienDangDienRaList = await dotQuery.Take(5).ToListAsync();

            return summary;
        }
    }
}
