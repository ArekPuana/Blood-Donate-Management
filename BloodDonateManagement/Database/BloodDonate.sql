USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BloodDonate')
BEGIN
    CREATE DATABASE BloodDonate;
END
GO

USE BloodDonate;
GO

-- 1. CoSoTiepNhan
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CoSoTiepNhan]') AND type in (N'U'))
BEGIN
    CREATE TABLE CoSoTiepNhan
    (
        MaCoSo     VARCHAR(10) NOT NULL,
        TenCoSo    NVARCHAR(200) NOT NULL,
        DiaChi     NVARCHAR(200) NULL,
        SDT        VARCHAR(15) NULL,
        Email      VARCHAR(100) NULL,
        LoaiCoSo   NVARCHAR(50) NULL,

        CONSTRAINT PK_CoSoTiepNhan PRIMARY KEY (MaCoSo),
        CONSTRAINT UQ_CoSo_SDT UNIQUE (SDT)
    );
END
GO

-- 2. NguoiHienMau
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NguoiHienMau]') AND type in (N'U'))
BEGIN
    CREATE TABLE NguoiHienMau
    (
        MaNguoiHien VARCHAR(10) NOT NULL,
        HoTen       NVARCHAR(100) NOT NULL,
        CCCD        NVARCHAR(20) NULL,
        NgaySinh    DATE NULL,
        GioiTinh    NVARCHAR(10) NULL,
        DiaChi      NVARCHAR(200) NULL,
        Email       VARCHAR(100) NULL,
        SDT         VARCHAR(15) NULL,
        NhomMau     VARCHAR(5) NULL,
        RhFactor    VARCHAR(3) NULL,
        HinhAnh     VARBINARY(MAX) NULL,

        CONSTRAINT PK_NguoiHienMau PRIMARY KEY (MaNguoiHien),
        CONSTRAINT UQ_NguoiHien_SDT UNIQUE (SDT),
        CONSTRAINT UQ_NguoiHien_CCCD UNIQUE (CCCD),
        CONSTRAINT CK_NguoiHien_GioiTinh CHECK (GioiTinh IS NULL OR GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
        CONSTRAINT CK_NguoiHien_NhomMau CHECK (NhomMau IS NULL OR NhomMau IN ('A', 'B', 'AB', 'O')),
        CONSTRAINT CK_NguoiHien_Rh CHECK (RhFactor IS NULL OR RhFactor IN ('+', '-')),
        CONSTRAINT CK_NguoiHien_NgaySinh CHECK (NgaySinh IS NULL OR NgaySinh <= CAST(GETDATE() AS DATE)),
        CONSTRAINT CK_NguoiHien_DoTuoi CHECK (NgaySinh IS NULL OR (DATEDIFF(day, NgaySinh, GETDATE()) >= 18 * 365.25 AND DATEDIFF(year, NgaySinh, GETDATE()) <= 65))
    );
END
GO

-- 3. NhanVienYTe
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhanVienYTe]') AND type in (N'U'))
BEGIN
    CREATE TABLE NhanVienYTe
    (
        MaNhanVien VARCHAR(10) NOT NULL,
        HoTen      NVARCHAR(100) NOT NULL,
        ChucVu     NVARCHAR(100) NULL,
        MaCoSo     VARCHAR(10) NULL,
        Email      VARCHAR(100) NULL,
        SDT        VARCHAR(15) NULL,
        HinhAnh    VARBINARY(MAX) NULL,

        CONSTRAINT PK_NhanVienYTe PRIMARY KEY (MaNhanVien),
        CONSTRAINT UQ_NhanVien_SDT UNIQUE (SDT),
        CONSTRAINT FK_NhanVien_CoSo FOREIGN KEY (MaCoSo) REFERENCES CoSoTiepNhan(MaCoSo)
    );
END
GO

-- 4. TaiKhoan
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TaiKhoan]') AND type in (N'U'))
BEGIN
    CREATE TABLE TaiKhoan
    (
        MaTaiKhoan  INT IDENTITY(1,1) NOT NULL,
        TenDangNhap VARCHAR(50) NOT NULL,
        MatKhau     VARCHAR(255) NOT NULL,
        MaNhanVien  VARCHAR(10) NULL,
        VaiTro      NVARCHAR(30) NOT NULL,
        TrangThai   BIT NOT NULL DEFAULT 1,

        CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTaiKhoan),
        CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
        CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVienYTe(MaNhanVien),
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien'))
    );
END
GO

-- 5. DotHienMau
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DotHienMau]') AND type in (N'U'))
BEGIN
    CREATE TABLE DotHienMau
    (
        MaDot        VARCHAR(10) NOT NULL,
        TenDot       NVARCHAR(200) NOT NULL,
        NgayBatDau   DATE NOT NULL,
        NgayKetThuc  DATE NULL,
        MaCoSo       VARCHAR(10) NULL,
        TrangThai    NVARCHAR(50) NULL,

        CONSTRAINT PK_DotHienMau PRIMARY KEY (MaDot),
        CONSTRAINT FK_DotHien_CoSo FOREIGN KEY (MaCoSo) REFERENCES CoSoTiepNhan(MaCoSo),
        CONSTRAINT CK_DotHien_Ngay CHECK (NgayKetThuc IS NULL OR NgayKetThuc >= NgayBatDau),
        CONSTRAINT CK_DotHien_TrangThai CHECK (TrangThai IS NULL OR TrangThai IN (N'Sắp diễn ra', N'Đang diễn ra', N'Đã kết thúc', N'Đã hủy'))
    );
END
GO

-- 6. DangKyHien
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DangKyHien]') AND type in (N'U'))
BEGIN
    CREATE TABLE DangKyHien
    (
        MaDangKy       INT IDENTITY(1,1) NOT NULL,
        MaNguoiHien    VARCHAR(10) NULL,
        MaDot          VARCHAR(10) NULL,
        NgayDangKy    DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        NgayHien       DATETIME NULL,
        SoLuongMauHien INT NULL,
        TrangThai      NVARCHAR(50) NULL,
        GhiChu         NVARCHAR(300) NULL,

        CONSTRAINT PK_DangKyHien PRIMARY KEY (MaDangKy),
        CONSTRAINT FK_DangKy_NguoiHien FOREIGN KEY (MaNguoiHien) REFERENCES NguoiHienMau(MaNguoiHien),
        CONSTRAINT FK_DangKy_DotHien FOREIGN KEY (MaDot) REFERENCES DotHienMau(MaDot),
        CONSTRAINT UQ_DangKy_Nguoi_Dot UNIQUE (MaNguoiHien, MaDot),
        CONSTRAINT CK_DangKy_SoLuong CHECK (SoLuongMauHien IS NULL OR SoLuongMauHien > 0),
        CONSTRAINT CK_DangKy_TrangThai CHECK (TrangThai IS NULL OR TrangThai IN (N'Đã đăng ký', N'Đã khám', N'Đủ điều kiện', N'Không đủ điều kiện', N'Đã hiến', N'Đã hủy')),
        CONSTRAINT CK_DangKy_NgayDangKy CHECK (NgayDangKy <= CAST(GETDATE() AS DATE)),
        CONSTRAINT CK_DangKy_NgayHien CHECK (NgayHien IS NULL OR NgayHien <= GETDATE())
    );
END
GO

-- 7. KetQuaKham
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KetQuaKham]') AND type in (N'U'))
BEGIN
    CREATE TABLE KetQuaKham
    (
        MaKetQua    INT IDENTITY(1,1) NOT NULL,
        MaDangKy    INT NULL,
        MaNhanVien  VARCHAR(10) NULL,
        HuyetAp     NVARCHAR(20) NULL,
        NhipTim     INT NULL,
        HbLevel     DECIMAL(5,2) NULL,
        KetLuan     NVARCHAR(50) NULL,
        NgayKham    DATETIME NOT NULL DEFAULT GETDATE(),
        GhiChu      NVARCHAR(300) NULL,

        CONSTRAINT PK_KetQuaKham PRIMARY KEY (MaKetQua),
        CONSTRAINT FK_KetQua_DangKy FOREIGN KEY (MaDangKy) REFERENCES DangKyHien(MaDangKy),
        CONSTRAINT FK_KetQua_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVienYTe(MaNhanVien),
        CONSTRAINT UQ_KetQua_DangKy UNIQUE (MaDangKy),
        CONSTRAINT CK_KetQua_NhipTim CHECK (NhipTim IS NULL OR (NhipTim >= 40 AND NhipTim <= 200)),
        CONSTRAINT CK_KetQua_Hb CHECK (HbLevel IS NULL OR (HbLevel >= 5.0 AND HbLevel <= 25.0)),
        CONSTRAINT CK_KetQua_KetLuan CHECK (KetLuan IS NULL OR KetLuan IN (N'Đủ điều kiện', N'Không đủ điều kiện')),
        CONSTRAINT CK_KetQua_NgayKham CHECK (NgayKham <= GETDATE())
    );
END
GO

-- 8. TuiMau
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TuiMau]') AND type in (N'U'))
BEGIN
    CREATE TABLE TuiMau
    (
        MaTui       VARCHAR(15) NOT NULL,
        MaDangKy    INT NULL,
        NhomMau     VARCHAR(5) NULL,
        RhFactor    VARCHAR(3) NULL,
        TheLoaiMau  NVARCHAR(50) NULL,
        TheTich     INT NULL,
        NgayLay     DATE NOT NULL,
        HanSuDung   DATE NULL,
        TrangThai   NVARCHAR(50) NULL,

        CONSTRAINT PK_TuiMau PRIMARY KEY (MaTui),
        CONSTRAINT FK_TuiMau_DangKy FOREIGN KEY (MaDangKy) REFERENCES DangKyHien(MaDangKy),
        CONSTRAINT CK_TuiMau_NhomMau CHECK (NhomMau IS NULL OR NhomMau IN ('A', 'B', 'AB', 'O')),
        CONSTRAINT CK_TuiMau_Rh CHECK (RhFactor IS NULL OR RhFactor IN ('+', '-')),
        CONSTRAINT CK_TuiMau_TheTich CHECK (TheTich IS NULL OR TheTich > 0),
        CONSTRAINT CK_TuiMau_NgayLay CHECK (NgayLay <= CAST(GETDATE() AS DATE)),
        CONSTRAINT CK_TuiMau_HanSuDung CHECK (HanSuDung IS NULL OR HanSuDung >= NgayLay),
        CONSTRAINT CK_TuiMau_TrangThai CHECK (TrangThai IS NULL OR TrangThai IN (N'Đang lưu trữ', N'Đã sử dụng', N'Hết hạn', N'Đã hủy'))
    );
END
GO

-- 9. GiayChungNhan
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GiayChungNhan]') AND type in (N'U'))
BEGIN
    CREATE TABLE GiayChungNhan
    (
        MaGiay       INT IDENTITY(1,1) NOT NULL,
        MaNguoiHien  VARCHAR(10) NULL,
        MaDot        VARCHAR(10) NULL,
        NgayCap      DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        SoLanHien    INT NULL,
        GhiChu       NVARCHAR(300) NULL,

        CONSTRAINT PK_GiayChungNhan PRIMARY KEY (MaGiay),
        CONSTRAINT FK_GCN_NguoiHien FOREIGN KEY (MaNguoiHien) REFERENCES NguoiHienMau(MaNguoiHien),
        CONSTRAINT FK_GCN_DotHien FOREIGN KEY (MaDot) REFERENCES DotHienMau(MaDot),
        CONSTRAINT UQ_GCN_Nguoi_Dot UNIQUE (MaNguoiHien, MaDot),
        CONSTRAINT CK_GCN_SoLanHien CHECK (SoLanHien IS NULL OR SoLanHien >= 1),
        CONSTRAINT CK_GCN_NgayCap CHECK (NgayCap <= CAST(GETDATE() AS DATE))
    );
END
GO


-- 10. NhatKyKhoMau
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhatKyKhoMau]') AND type in (N'U'))
BEGIN
    CREATE TABLE NhatKyKhoMau
    (
        MaNhatKy       INT IDENTITY(1,1) NOT NULL,
        MaTui          VARCHAR(15) NULL,
        LoaiNhatKy     NVARCHAR(50) NOT NULL,
        NhomMau        VARCHAR(10) NULL,
        TheTich        INT NULL,
        NguoiThucHien  NVARCHAR(100) NULL,
        NgayThucHien   DATETIME NOT NULL DEFAULT GETDATE(),
        LyDo           NVARCHAR(300) NULL,
        GhiChu         NVARCHAR(500) NULL,

        CONSTRAINT PK_NhatKyKhoMau PRIMARY KEY (MaNhatKy),
        CONSTRAINT CK_NhatKy_LoaiNhatKy CHECK (LoaiNhatKy IN (N'Nhập kho', N'Xuất sử dụng', N'Quá hạn', N'Tiêu hủy', N'Cảnh báo cận hạn', N'Cập nhật'))
    );
END
GO

-- 11. FUNCTIONS

IF OBJECT_ID(N'dbo.fn_GetTrangThaiTuiMau', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_GetTrangThaiTuiMau;
GO

CREATE FUNCTION dbo.fn_GetTrangThaiTuiMau
(
    @HanSuDung DATE,
    @TrangThai NVARCHAR(50)
)
RETURNS NVARCHAR(50)
AS
BEGIN
    IF @TrangThai IN (N'Đã sử dụng', N'Đã hủy')
        RETURN @TrangThai;

    IF @HanSuDung IS NOT NULL AND @HanSuDung < CAST(GETDATE() AS DATE)
        RETURN N'Hết hạn';

    RETURN ISNULL(@TrangThai, N'Đang lưu trữ');
END;
GO

IF OBJECT_ID(N'dbo.fn_TinhTuoi', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_TinhTuoi;
GO

CREATE FUNCTION dbo.fn_TinhTuoi (@NgaySinh DATE)
RETURNS INT
AS
BEGIN
    IF @NgaySinh IS NULL 
        RETURN NULL;

    DECLARE @Tuoi INT;
    SET @Tuoi = DATEDIFF(YEAR, @NgaySinh, GETDATE());
    
    IF DATEADD(YEAR, @Tuoi, @NgaySinh) > GETDATE()
        SET @Tuoi = @Tuoi - 1;

    RETURN @Tuoi;
END;
GO

IF OBJECT_ID(N'dbo.fn_DemSoLanHienMau', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_DemSoLanHienMau;
GO

CREATE FUNCTION dbo.fn_DemSoLanHienMau (@MaNguoiHien VARCHAR(10))
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(1) 
    FROM DangKyHien 
    WHERE MaNguoiHien = @MaNguoiHien AND TrangThai = N'Đã hiến';

    RETURN ISNULL(@Count, 0);
END;
GO

IF OBJECT_ID(N'dbo.fn_KiemTraDieuKienHienMau', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_KiemTraDieuKienHienMau;
GO

CREATE FUNCTION dbo.fn_KiemTraDieuKienHienMau
(
    @MaNguoiHien VARCHAR(10),
    @NgayHienDuKien DATE
)
RETURNS NVARCHAR(250)
AS
BEGIN
    DECLARE @NgaySinh DATE;
    DECLARE @NgayHienGanNhat DATETIME;

    SELECT @NgaySinh = NgaySinh FROM NguoiHienMau WHERE MaNguoiHien = @MaNguoiHien;
    IF @NgaySinh IS NULL 
        RETURN N'Không tìm thấy thông tin người hiến máu.';

    DECLARE @Tuoi INT = dbo.fn_TinhTuoi(@NgaySinh);
    IF @Tuoi < 18 OR @Tuoi > 65
        RETURN N'Độ tuổi không phù hợp (' + CAST(@Tuoi AS NVARCHAR(10)) + N' tuổi, quy định từ 18-65 tuổi).';

    SELECT TOP 1 @NgayHienGanNhat = NgayHien 
    FROM DangKyHien 
    WHERE MaNguoiHien = @MaNguoiHien AND TrangThai = N'Đã hiến' AND NgayHien IS NOT NULL
    ORDER BY NgayHien DESC;

    IF @NgayHienGanNhat IS NOT NULL
    BEGIN
        DECLARE @KhoangCachNgay INT = DATEDIFF(DAY, @NgayHienGanNhat, ISNULL(@NgayHienDuKien, CAST(GETDATE() AS DATE)));
        IF @KhoangCachNgay < 84
        BEGIN
            RETURN N'Chưa đủ khoảng cách tối thiểu giữa 2 lần hiến máu (đã cách ' + CAST(@KhoangCachNgay AS NVARCHAR(10)) + N' ngày, yêu cầu tối thiểu 84 ngày).';
        END
    END

    RETURN N'Đủ điều kiện';
END;
GO


-- 11. VIEWS

IF OBJECT_ID(N'dbo.vw_TuiMauChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_TuiMauChiTiet;
GO

CREATE VIEW dbo.vw_TuiMauChiTiet
AS
SELECT
    tm.MaTui,
    tm.MaDangKy,
    tm.NhomMau,
    tm.RhFactor,
    tm.TheLoaiMau,
    tm.TheTich,
    tm.NgayLay,
    tm.HanSuDung,
    dbo.fn_GetTrangThaiTuiMau(tm.HanSuDung, tm.TrangThai) AS TrangThai,
    nh.HoTen AS HoTenNguoiHien,
    dot.TenDot
FROM TuiMau tm
LEFT JOIN DangKyHien d ON tm.MaDangKy = d.MaDangKy
LEFT JOIN NguoiHienMau nh ON d.MaNguoiHien = nh.MaNguoiHien
LEFT JOIN DotHienMau dot ON d.MaDot = dot.MaDot;
GO


-- 12. TRIGGERS

IF OBJECT_ID(N'dbo.trg_TuiMau_AutoHanSuDung', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_TuiMau_AutoHanSuDung;
GO

CREATE TRIGGER dbo.trg_TuiMau_AutoHanSuDung
ON TuiMau
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Tự động tính hạn sử dụng theo loại chế phẩm máu nếu chưa có
    UPDATE tm
    SET tm.HanSuDung = CASE 
        WHEN i.TheLoaiMau LIKE N'%tiểu cầu%' THEN DATEADD(DAY, 5, tm.NgayLay)
        WHEN i.TheLoaiMau LIKE N'%huyết tương%' OR i.TheLoaiMau LIKE N'%tủa lạnh%' THEN DATEADD(DAY, 365, tm.NgayLay)
        WHEN i.TheLoaiMau LIKE N'%hồng cầu%' THEN DATEADD(DAY, 42, tm.NgayLay)
        ELSE DATEADD(DAY, 42, tm.NgayLay)
    END
    FROM TuiMau tm
    INNER JOIN inserted i ON tm.MaTui = i.MaTui
    WHERE tm.HanSuDung IS NULL;

    -- 2. Tự động chuyển trạng thái túi máu theo hạn sử dụng (nếu chưa xuất sử dụng hoặc tiêu hủy)
    UPDATE tm
    SET tm.TrangThai = CASE
        WHEN tm.HanSuDung IS NOT NULL AND tm.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Hết hạn'
        ELSE N'Đang lưu trữ'
    END
    FROM TuiMau tm
    INNER JOIN inserted i ON tm.MaTui = i.MaTui
    WHERE ISNULL(tm.TrangThai, N'Đang lưu trữ') NOT IN (N'Đã sử dụng', N'Đã hủy')
      AND ISNULL(tm.TrangThai, N'') <> CASE
          WHEN tm.HanSuDung IS NOT NULL AND tm.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Hết hạn'
          ELSE N'Đang lưu trữ'
      END;
END;
GO

IF OBJECT_ID(N'dbo.trg_TuiMau_AfterInsert_SyncDangKy', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_TuiMau_AfterInsert_SyncDangKy;
GO

CREATE TRIGGER dbo.trg_TuiMau_AfterInsert_SyncDangKy
ON TuiMau
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE d
    SET 
        d.TrangThai = N'Đã hiến',
        d.NgayHien = ISNULL(d.NgayHien, CAST(i.NgayLay AS DATETIME)),
        d.SoLuongMauHien = ISNULL(d.SoLuongMauHien, i.TheTich)
    FROM DangKyHien d
    INNER JOIN inserted i ON d.MaDangKy = i.MaDangKy
    WHERE i.MaDangKy IS NOT NULL;
END;
GO

IF OBJECT_ID(N'dbo.trg_KetQuaKham_AfterInsertUpdate_SyncDangKy', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_KetQuaKham_AfterInsertUpdate_SyncDangKy;
GO

CREATE TRIGGER dbo.trg_KetQuaKham_AfterInsertUpdate_SyncDangKy
ON KetQuaKham
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE d
    SET d.TrangThai = i.KetLuan
    FROM DangKyHien d
    INNER JOIN inserted i ON d.MaDangKy = i.MaDangKy
    WHERE i.MaDangKy IS NOT NULL 
      AND i.KetLuan IS NOT NULL
      AND d.TrangThai NOT IN (N'Đã hiến', N'Đã hủy');
END;
GO


-- 13. STORED PROCEDURES

IF OBJECT_ID(N'dbo.sp_TiepNhanTuiMau', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TiepNhanTuiMau;
GO

CREATE PROCEDURE dbo.sp_TiepNhanTuiMau
    @MaTui VARCHAR(15),
    @MaDangKy INT = NULL,
    @NhomMau VARCHAR(5) = NULL,
    @RhFactor VARCHAR(3) = NULL,
    @TheLoaiMau NVARCHAR(50) = N'Máu toàn phần',
    @TheTich INT = 350,
    @NgayLay DATE = NULL,
    @HanSuDung DATE = NULL,
    @TrangThai NVARCHAR(50) = N'Đang lưu trữ'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM TuiMau WHERE MaTui = @MaTui)
        BEGIN
            RAISERROR(N'Mã túi máu "%s" đã tồn tại trong hệ thống.', 16, 1, @MaTui);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @MaDangKy IS NULL OR @MaDangKy <= 0
        BEGIN
            RAISERROR(N'Bắt buộc phải chọn hồ sơ đăng ký đã qua khám sàng lọc đủ điều kiện để tiếp nhận túi máu.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra bắt buộc theo kết quả Khám sàng lọc (KetQuaKham) chứ không chỉ dựa vào tờ đăng ký
        IF NOT EXISTS (SELECT 1 FROM KetQuaKham WHERE MaDangKy = @MaDangKy AND KetLuan = N'Đủ điều kiện')
        BEGIN
            RAISERROR(N'Hồ sơ đăng ký #%d chưa có kết quả Khám sàng lọc "Đủ điều kiện", không thể tiếp nhận túi máu.', 16, 1, @MaDangKy);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM TuiMau WHERE MaDangKy = @MaDangKy)
        BEGIN
            RAISERROR(N'Hồ sơ đăng ký #%d đã được tiếp nhận túi máu trước đó.', 16, 1, @MaDangKy);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @NgayLay IS NULL
            SET @NgayLay = CAST(GETDATE() AS DATE);

        IF @HanSuDung IS NULL
        BEGIN
            SET @HanSuDung = CASE 
                WHEN @TheLoaiMau LIKE N'%tiểu cầu%' THEN DATEADD(DAY, 5, @NgayLay)
                WHEN @TheLoaiMau LIKE N'%huyết tương%' OR @TheLoaiMau LIKE N'%tủa lạnh%' THEN DATEADD(DAY, 365, @NgayLay)
                ELSE DATEADD(DAY, 42, @NgayLay)
            END;
        END

        SET @TrangThai = dbo.fn_GetTrangThaiTuiMau(@HanSuDung, @TrangThai);

        INSERT INTO TuiMau (MaTui, MaDangKy, NhomMau, RhFactor, TheLoaiMau, TheTich, NgayLay, HanSuDung, TrangThai)
        VALUES (@MaTui, @MaDangKy, @NhomMau, @RhFactor, @TheLoaiMau, @TheTich, @NgayLay, @HanSuDung, @TrangThai);

        UPDATE DangKyHien
        SET 
            TrangThai = N'Đã hiến',
            NgayHien = GETDATE(),
            SoLuongMauHien = @TheTich
        WHERE MaDangKy = @MaDangKy;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

IF OBJECT_ID(N'dbo.sp_CapNhatTrangThaiKhoMau', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CapNhatTrangThaiKhoMau;
GO

CREATE PROCEDURE dbo.sp_CapNhatTrangThaiKhoMau
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @ExpiredBags TABLE (
        MaTui VARCHAR(15),
        NhomMau VARCHAR(10),
        TheTich INT,
        TheLoaiMau NVARCHAR(50),
        NgayLay DATE,
        HanSuDung DATE
    );

    -- 1. Tự động chuyển trạng thái các túi máu quá hạn sang 'Hết hạn'
    UPDATE TuiMau
    SET TrangThai = N'Hết hạn'
    OUTPUT inserted.MaTui,
           ISNULL(inserted.NhomMau, '') + ISNULL(inserted.RhFactor, ''),
           inserted.TheTich,
           inserted.TheLoaiMau,
           inserted.NgayLay,
           inserted.HanSuDung
    INTO @ExpiredBags
    WHERE TrangThai = N'Đang lưu trữ'
      AND HanSuDung IS NOT NULL
      AND HanSuDung < @Today;

    DECLARE @UpdatedCount INT = @@ROWCOUNT;

    -- 2. Tự động ghi nhận vào Nhật ký kho máu ('Quá hạn') cho các túi máu vừa chuyển trạng thái
    INSERT INTO NhatKyKhoMau (MaTui, LoaiNhatKy, NhomMau, TheTich, NguoiThucHien, NgayThucHien, LyDo, GhiChu)
    SELECT e.MaTui,
           N'Quá hạn',
           e.NhomMau,
           e.TheTich,
           N'Hệ thống tự động',
           GETDATE(),
           N'Tự động chuyển trạng thái sang Hết hạn do quá hạn sử dụng',
           N'Chế phẩm: ' + ISNULL(e.TheLoaiMau, N'Máu toàn phần') + N', Hạn dùng: ' + CONVERT(NVARCHAR(10), e.HanSuDung, 103)
    FROM @ExpiredBags e
    WHERE NOT EXISTS (
        SELECT 1 FROM NhatKyKhoMau nk WHERE nk.MaTui = e.MaTui AND nk.LoaiNhatKy = N'Quá hạn'
    );

    -- 3. Tự động phục hồi trạng thái 'Đang lưu trữ' nếu túi máu ở trạng thái 'Hết hạn' được gia hạn/cập nhật lại hạn dùng hợp lệ
    UPDATE TuiMau
    SET TrangThai = N'Đang lưu trữ'
    WHERE TrangThai = N'Hết hạn'
      AND HanSuDung IS NOT NULL
      AND HanSuDung >= @Today;

    SELECT @UpdatedCount AS SoLuongTuiMauHetHanDaCapNhat;
END;
GO

IF OBJECT_ID(N'dbo.sp_CapPhatGiayChungNhan', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CapPhatGiayChungNhan;
GO

CREATE PROCEDURE dbo.sp_CapPhatGiayChungNhan
    @MaNguoiHien VARCHAR(10),
    @MaDot VARCHAR(10),
    @NgayCap DATE = NULL,
    @GhiChu NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @NgayCap IS NULL
        SET @NgayCap = CAST(GETDATE() AS DATE);

    DECLARE @SoLan INT = dbo.fn_DemSoLanHienMau(@MaNguoiHien);
    IF @SoLan <= 0 
        SET @SoLan = 1;

    IF EXISTS (SELECT 1 FROM GiayChungNhan WHERE MaNguoiHien = @MaNguoiHien AND MaDot = @MaDot)
    BEGIN
        UPDATE GiayChungNhan
        SET NgayCap = @NgayCap,
            SoLanHien = @SoLan,
            GhiChu = @GhiChu
        WHERE MaNguoiHien = @MaNguoiHien AND MaDot = @MaDot;

        SELECT MaGiay FROM GiayChungNhan WHERE MaNguoiHien = @MaNguoiHien AND MaDot = @MaDot;
        RETURN;
    END

    INSERT INTO GiayChungNhan (MaNguoiHien, MaDot, NgayCap, SoLanHien, GhiChu)
    VALUES (@MaNguoiHien, @MaDot, @NgayCap, @SoLan, @GhiChu);

    SELECT SCOPE_IDENTITY() AS MaGiay;
END;
GO

IF OBJECT_ID(N'dbo.sp_KhamSangLoc', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_KhamSangLoc;
GO

CREATE PROCEDURE dbo.sp_KhamSangLoc
    @MaDangKy INT,
    @MaNhanVien VARCHAR(10),
    @HuyetAp NVARCHAR(20) = NULL,
    @NhipTim INT = NULL,
    @HbLevel DECIMAL(5,2) = NULL,
    @KetLuan NVARCHAR(50) = N'Đủ điều kiện',
    @NgayKham DATETIME = NULL,
    @GhiChu NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @NgayKham IS NULL
        SET @NgayKham = GETDATE();

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM KetQuaKham WHERE MaDangKy = @MaDangKy)
        BEGIN
            UPDATE KetQuaKham
            SET MaNhanVien = @MaNhanVien,
                HuyetAp = @HuyetAp,
                NhipTim = @NhipTim,
                HbLevel = @HbLevel,
                KetLuan = @KetLuan,
                NgayKham = @NgayKham,
                GhiChu = @GhiChu
            WHERE MaDangKy = @MaDangKy;
        END
        ELSE
        BEGIN
            INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
            VALUES (@MaDangKy, @MaNhanVien, @HuyetAp, @NhipTim, @HbLevel, @KetLuan, @NgayKham, @GhiChu);
        END

        UPDATE DangKyHien
        SET TrangThai = @KetLuan
        WHERE MaDangKy = @MaDangKy;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

IF OBJECT_ID(N'dbo.sp_GetDashboardStatistics', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetDashboardStatistics;
GO

CREATE PROCEDURE dbo.sp_GetDashboardStatistics
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(1) FROM NguoiHienMau) AS TongNguoiHien,
        (SELECT COUNT(1) FROM DotHienMau) AS TongDotHien,
        (SELECT COUNT(1) FROM DotHienMau WHERE TrangThai = N'Đang diễn ra') AS DotDangDienRa,
        (SELECT COUNT(1) FROM DangKyHien) AS TongLuotDangKy,
        (SELECT COUNT(1) FROM DangKyHien WHERE TrangThai = N'Đã hiến') AS SoNguoiDaHien,
        (SELECT COUNT(1) FROM DangKyHien WHERE TrangThai = N'Đủ điều kiện') AS SoNguoiDuDieuKien,
        (SELECT COUNT(1) FROM TuiMau WHERE TrangThai = N'Đang lưu trữ' AND (HanSuDung IS NULL OR HanSuDung >= CAST(GETDATE() AS DATE))) AS SoTuiMauDangLuuTru,
        (SELECT COUNT(1) FROM TuiMau WHERE TrangThai = N'Hết hạn' OR (TrangThai = N'Đang lưu trữ' AND HanSuDung < CAST(GETDATE() AS DATE))) AS SoTuiMauHetHan,
        (SELECT COUNT(1) FROM TuiMau WHERE TrangThai = N'Đang lưu trữ' AND HanSuDung IS NOT NULL AND HanSuDung >= CAST(GETDATE() AS DATE) AND HanSuDung <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))) AS SoTuiMauSapHetHan;

    SELECT 
        ISNULL(NhomMau, N'Chưa xác định') AS NhomMau,
        COUNT(1) AS SoLuong
    FROM NguoiHienMau
    GROUP BY NhomMau
    ORDER BY COUNT(1) DESC;

    SELECT 
        ISNULL(TrangThai, N'Khác') AS TrangThai,
        COUNT(1) AS SoLuong
    FROM DangKyHien
    GROUP BY TrangThai;

    SELECT
        dbo.fn_GetTrangThaiTuiMau(HanSuDung, TrangThai) AS TrangThai,
        COUNT(1) AS SoLuong
    FROM TuiMau
    GROUP BY dbo.fn_GetTrangThaiTuiMau(HanSuDung, TrangThai);

    SELECT
        YEAR(NgayDangKy) AS Nam,
        MONTH(NgayDangKy) AS Thang,
        COUNT(1) AS SoLuong
    FROM DangKyHien
    WHERE NgayDangKy >= DATEADD(MONTH, -6, CAST(GETDATE() AS DATE))
    GROUP BY YEAR(NgayDangKy), MONTH(NgayDangKy)
    ORDER BY Nam ASC, Thang ASC;
END;
GO

