using System;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data
{
    public class BloodDonateDbContext : DbContext
    {
        public BloodDonateDbContext()
        {
        }

        public BloodDonateDbContext(DbContextOptions<BloodDonateDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CoSoTiepNhan> CoSoTiepNhans { get; set; } = null!;
        public virtual DbSet<NguoiHienMau> NguoiHienMaus { get; set; } = null!;
        public virtual DbSet<NhanVienYTe> NhanVienYTes { get; set; } = null!;
        public virtual DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public virtual DbSet<DotHienMau> DotHienMaus { get; set; } = null!;
        public virtual DbSet<DangKyHien> DangKyHiens { get; set; } = null!;
        public virtual DbSet<KetQuaKham> KetQuaKhams { get; set; } = null!;
        public virtual DbSet<TuiMau> TuiMaus { get; set; } = null!;
        public virtual DbSet<GiayChungNhan> GiayChungNhans { get; set; } = null!;
        public virtual DbSet<NhatKyKhoMau> NhatKyKhoMaus { get; set; } = null!;

        // ====================================================================
        // DATABASE FUNCTIONS MAPPING (EF CORE UDF)
        // ====================================================================
        
        [DbFunction("fn_GetTrangThaiTuiMau", "dbo")]
        public static string GetTrangThaiTuiMau(DateTime? hanSuDung, string? trangThai)
        {
            throw new NotSupportedException("This function is mapped to SQL Server dbo.fn_GetTrangThaiTuiMau");
        }

        [DbFunction("fn_TinhTuoi", "dbo")]
        public static int? TinhTuoi(DateTime? ngaySinh)
        {
            throw new NotSupportedException("This function is mapped to SQL Server dbo.fn_TinhTuoi");
        }

        [DbFunction("fn_DemSoLanHienMau", "dbo")]
        public static int DemSoLanHienMau(string maNguoiHien)
        {
            throw new NotSupportedException("This function is mapped to SQL Server dbo.fn_DemSoLanHienMau");
        }

        [DbFunction("fn_KiemTraDieuKienHienMau", "dbo")]
        public static string KiemTraDieuKienHienMau(string maNguoiHien, DateTime? ngayHienDuKien)
        {
            throw new NotSupportedException("This function is mapped to SQL Server dbo.fn_KiemTraDieuKienHienMau");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = DbConnectionFactory.GetConnectionString();
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. CoSoTiepNhan
            modelBuilder.Entity<CoSoTiepNhan>(entity =>
            {
                entity.ToTable("CoSoTiepNhan", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaCoSo).HasName("PK_CoSoTiepNhan");
                entity.Property(e => e.MaCoSo).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.TenCoSo).HasMaxLength(200).IsRequired();
                entity.Property(e => e.DiaChi).HasMaxLength(200);
                entity.Property(e => e.SDT).HasMaxLength(15).IsUnicode(false);
                entity.Property(e => e.Email).HasMaxLength(100).IsUnicode(false);
                entity.Property(e => e.LoaiCoSo).HasMaxLength(50);
            });

            // 2. NguoiHienMau
            modelBuilder.Entity<NguoiHienMau>(entity =>
            {
                entity.ToTable("NguoiHienMau", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaNguoiHien).HasName("PK_NguoiHienMau");
                entity.Property(e => e.MaNguoiHien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.HoTen).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CCCD).HasMaxLength(20);
                entity.Property(e => e.NgaySinh).HasColumnType("date");
                entity.Property(e => e.GioiTinh).HasMaxLength(10);
                entity.Property(e => e.DiaChi).HasMaxLength(200);
                entity.Property(e => e.Email).HasMaxLength(100).IsUnicode(false);
                entity.Property(e => e.SDT).HasMaxLength(15).IsUnicode(false);
                entity.Property(e => e.NhomMau).HasMaxLength(5).IsUnicode(false);
                entity.Property(e => e.RhFactor).HasMaxLength(3).IsUnicode(false);
                entity.Property(e => e.HinhAnh).HasColumnType("varbinary(max)");
            });

            // 3. NhanVienYTe
            modelBuilder.Entity<NhanVienYTe>(entity =>
            {
                entity.ToTable("NhanVienYTe", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaNhanVien).HasName("PK_NhanVienYTe");
                entity.Property(e => e.MaNhanVien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.HoTen).HasMaxLength(100).IsRequired();
                entity.Property(e => e.ChucVu).HasMaxLength(100);
                entity.Property(e => e.MaCoSo).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.Email).HasMaxLength(100).IsUnicode(false);
                entity.Property(e => e.SDT).HasMaxLength(15).IsUnicode(false);
                entity.Property(e => e.HinhAnh).HasColumnType("varbinary(max)");
            });

            // 4. TaiKhoan
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan", tb =>
                {
                    tb.HasTrigger("trg_TaiKhoan_ProtectAdmin");
                    tb.UseSqlOutputClause(false);
                });
                entity.HasKey(e => e.MaTaiKhoan).HasName("PK_TaiKhoan");
                entity.Property(e => e.MaTaiKhoan).ValueGeneratedOnAdd();
                entity.Property(e => e.TenDangNhap).HasMaxLength(50).IsUnicode(false).IsRequired();
                entity.Property(e => e.MatKhau).HasMaxLength(255).IsUnicode(false).IsRequired();
                entity.Property(e => e.MaNhanVien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.VaiTro).HasMaxLength(30).IsRequired();
                entity.Property(e => e.TrangThai).HasDefaultValue(true);
            });

            // 5. DotHienMau
            modelBuilder.Entity<DotHienMau>(entity =>
            {
                entity.ToTable("DotHienMau", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaDot).HasName("PK_DotHienMau");
                entity.Property(e => e.MaDot).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.TenDot).HasMaxLength(200).IsRequired();
                entity.Property(e => e.NgayBatDau).HasColumnType("date");
                entity.Property(e => e.NgayKetThuc).HasColumnType("date");
                entity.Property(e => e.MaCoSo).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.TrangThai).HasMaxLength(50);
            });

            // 6. DangKyHien
            modelBuilder.Entity<DangKyHien>(entity =>
            {
                entity.ToTable("DangKyHien", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaDangKy).HasName("PK_DangKyHien");
                entity.Property(e => e.MaDangKy).ValueGeneratedOnAdd();
                entity.Property(e => e.MaNguoiHien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.MaDot).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.NgayDangKy).HasColumnType("date");
                entity.Property(e => e.NgayHien).HasColumnType("datetime");
                entity.Property(e => e.TrangThai).HasMaxLength(50);
                entity.Property(e => e.GhiChu).HasMaxLength(300);
            });

            // 7. KetQuaKham
            modelBuilder.Entity<KetQuaKham>(entity =>
            {
                entity.ToTable("KetQuaKham", tb =>
                {
                    tb.HasTrigger("trg_KetQuaKham_AfterInsertUpdate_SyncDangKy");
                    tb.UseSqlOutputClause(false);
                });
                entity.HasKey(e => e.MaKetQua).HasName("PK_KetQuaKham");
                entity.Property(e => e.MaKetQua).ValueGeneratedOnAdd();
                entity.Property(e => e.MaNhanVien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.HuyetAp).HasMaxLength(20);
                entity.Property(e => e.HbLevel).HasColumnType("decimal(5,2)");
                entity.Property(e => e.KetLuan).HasMaxLength(50);
                entity.Property(e => e.NgayKham).HasColumnType("datetime");
                entity.Property(e => e.GhiChu).HasMaxLength(300);
            });

            // 8. TuiMau
            modelBuilder.Entity<TuiMau>(entity =>
            {
                entity.ToTable("TuiMau", tb =>
                {
                    tb.HasTrigger("trg_TuiMau_AutoHanSuDung");
                    tb.HasTrigger("trg_TuiMau_AfterInsert_SyncDangKy");
                    tb.UseSqlOutputClause(false);
                });
                entity.HasKey(e => e.MaTui).HasName("PK_TuiMau");
                entity.Property(e => e.MaTui).HasMaxLength(15).IsUnicode(false);
                entity.Property(e => e.NhomMau).HasMaxLength(5).IsUnicode(false);
                entity.Property(e => e.RhFactor).HasMaxLength(3).IsUnicode(false);
                entity.Property(e => e.TheLoaiMau).HasMaxLength(50);
                entity.Property(e => e.NgayLay).HasColumnType("date");
                entity.Property(e => e.HanSuDung).HasColumnType("date");
                entity.Property(e => e.TrangThai)
                      .HasMaxLength(50)
                      .HasField("_trangThai")
                      .UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            // 9. GiayChungNhan
            modelBuilder.Entity<GiayChungNhan>(entity =>
            {
                entity.ToTable("GiayChungNhan", tb =>
                {
                    tb.HasTrigger("trg_GiayChungNhan_AutoSoLanHien");
                    tb.UseSqlOutputClause(false);
                });
                entity.HasKey(e => e.MaGiay).HasName("PK_GiayChungNhan");
                entity.Property(e => e.MaGiay).ValueGeneratedOnAdd();
                entity.Property(e => e.MaNguoiHien).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.MaDot).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.NgayCap).HasColumnType("date");
                entity.Property(e => e.GhiChu).HasMaxLength(300);
            });

            // 10. NhatKyKhoMau
            modelBuilder.Entity<NhatKyKhoMau>(entity =>
            {
                entity.ToTable("NhatKyKhoMau", tb => tb.UseSqlOutputClause(false));
                entity.HasKey(e => e.MaNhatKy).HasName("PK_NhatKyKhoMau");
                entity.Property(e => e.MaNhatKy).ValueGeneratedOnAdd();
                entity.Property(e => e.MaTui).HasMaxLength(15).IsUnicode(false);
                entity.Property(e => e.LoaiNhatKy).HasMaxLength(50).IsRequired();
                entity.Property(e => e.NhomMau).HasMaxLength(10).IsUnicode(false);
                entity.Property(e => e.NguoiThucHien).HasMaxLength(100);
                entity.Property(e => e.NgayThucHien).HasColumnType("datetime");
                entity.Property(e => e.LyDo).HasMaxLength(300);
                entity.Property(e => e.GhiChu).HasMaxLength(500);
            });
        }
    }
}
