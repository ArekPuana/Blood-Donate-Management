USE BloodDonate;
GO


-- 1. USER-DEFINED FUNCTIONS (HÀM XỬ LÝ NGHIỆP VỤ & TÍNH TOÁN)


-- Function 1: Định dạng nhóm máu đầy đủ (ví dụ: 'O+', 'AB-')
IF OBJECT_ID(N'dbo.fn_FormatNhomMau', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_FormatNhomMau;
GO

CREATE FUNCTION dbo.fn_FormatNhomMau
(
    @NhomMau VARCHAR(5),
    @RhFactor VARCHAR(3)
)
RETURNS NVARCHAR(20)
AS
BEGIN
    IF @NhomMau IS NULL OR LTRIM(RTRIM(@NhomMau)) = ''
        RETURN N'Chưa xác định';
    
    RETURN @NhomMau + ISNULL(@RhFactor, '');
END;
GO

-- Function 2: Tính tuổi người hiến máu theo ngày sinh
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
    
    -- Trừ 1 tuổi nếu chưa đến ngày sinh nhật trong năm hiện tại
    IF DATEADD(YEAR, @Tuoi, @NgaySinh) > GETDATE()
        SET @Tuoi = @Tuoi - 1;

    RETURN @Tuoi;
END;
GO

-- Function 3: Đếm tổng số lần đã hiến máu thành công của một người hiến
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

-- Function 4: Tính trạng thái túi máu theo thời gian thực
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

-- Function 5: Tính trạng thái đợt hiến máu tự động theo ngày bắt đầu / kết thúc
IF OBJECT_ID(N'dbo.fn_GetTrangThaiDotHien', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_GetTrangThaiDotHien;
GO

CREATE FUNCTION dbo.fn_GetTrangThaiDotHien
(
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @TrangThai NVARCHAR(50)
)
RETURNS NVARCHAR(50)
AS
BEGIN
    IF @TrangThai = N'Đã hủy'
        RETURN N'Đã hủy';

    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    IF @Today < @NgayBatDau
        RETURN N'Sắp diễn ra';

    IF @NgayKetThuc IS NOT NULL AND @Today > @NgayKetThuc
        RETURN N'Đã kết thúc';

    RETURN N'Đang diễn ra';
END;
GO

-- Function 6: Kiểm tra điều kiện hiến máu (tuổi, khoảng cách 84 ngày giữa 2 lần hiến)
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

-- Function 7: Đánh giá tiêu chuẩn khám sàng lọc y tế theo Thông tư 26/2013/TT-BYT
IF OBJECT_ID(N'dbo.fn_KiemTraKetLuanKham', N'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_KiemTraKetLuanKham;
GO

CREATE FUNCTION dbo.fn_KiemTraKetLuanKham
(
    @HuyetAp NVARCHAR(20),
    @NhipTim INT,
    @HbLevel DECIMAL(5,2)
)
RETURNS NVARCHAR(250)
AS
BEGIN
    IF @NhipTim IS NOT NULL AND (@NhipTim < 50 OR @NhipTim > 100)
        RETURN N'Nhịp tim ngoài khoảng an toàn (50 - 100 lần/phút).';

    IF @HbLevel IS NOT NULL AND @HbLevel < 12.0
        RETURN N'Nồng độ huyết sắc tố Hb < 12.0 g/dL (nguy cơ thiếu máu).';

    IF @HuyetAp IS NOT NULL AND CHARINDEX('/', @HuyetAp) > 0
    BEGIN
        DECLARE @SlashIndex INT = CHARINDEX('/', @HuyetAp);
        DECLARE @SysStr NVARCHAR(10) = SUBSTRING(@HuyetAp, 1, @SlashIndex - 1);
        DECLARE @DiaStr NVARCHAR(10) = SUBSTRING(@HuyetAp, @SlashIndex + 1, LEN(@HuyetAp) - @SlashIndex);
        
        IF ISNUMERIC(@SysStr) = 1 AND ISNUMERIC(@DiaStr) = 1
        BEGIN
            DECLARE @Sys INT = CAST(@SysStr AS INT);
            DECLARE @Dia INT = CAST(@DiaStr AS INT);
            IF @Sys < 100 OR @Sys >= 160 OR @Dia < 60 OR @Dia >= 100
                RETURN N'Huyết áp ngoài ngưỡng an toàn (Tâm thu: 100-159, Tâm trương: 60-99 mmHg).';
        END
    END

    RETURN N'Đủ điều kiện';
END;
GO



-- 2. DATABASE VIEWS (TỔNG HỢP VÀ LIÊN KẾT DỮ LIỆU CHUẨN HÓA)


-- View 1: Chi tiết Túi máu kèm Người hiến, Đợt hiến và Trạng thái thời gian thực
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
    dbo.fn_FormatNhomMau(tm.NhomMau, tm.RhFactor) AS NhomMauDayDu,
    tm.TheLoaiMau,
    tm.TheTich,
    tm.NgayLay,
    tm.HanSuDung,
    dbo.fn_GetTrangThaiTuiMau(tm.HanSuDung, tm.TrangThai) AS TrangThai,
    DATEDIFF(DAY, CAST(GETDATE() AS DATE), tm.HanSuDung) AS SoNgayConLai,
    CASE 
        WHEN tm.TrangThai IN (N'Đã sử dụng', N'Đã hủy') THEN tm.TrangThai
        WHEN tm.HanSuDung < CAST(GETDATE() AS DATE) THEN N'Hết hạn'
        WHEN tm.HanSuDung <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) THEN N'Sắp hết hạn'
        ELSE N'Còn hạn'
    END AS CanhBaoHetHan,
    nh.HoTen AS HoTenNguoiHien,
    nh.CCCD AS CCCDNguoiHien,
    nh.SDT AS SDTNguoiHien,
    dot.TenDot
FROM TuiMau tm
LEFT JOIN DangKyHien d ON tm.MaDangKy = d.MaDangKy
LEFT JOIN NguoiHienMau nh ON d.MaNguoiHien = nh.MaNguoiHien
LEFT JOIN DotHienMau dot ON d.MaDot = dot.MaDot;
GO

-- View 2: Chi tiết Đăng ký hiến máu kèm thông tin người hiến và đợt hiến
IF OBJECT_ID(N'dbo.vw_DangKyHienChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_DangKyHienChiTiet;
GO

CREATE VIEW dbo.vw_DangKyHienChiTiet
AS
SELECT
    d.MaDangKy,
    d.MaNguoiHien,
    nh.HoTen AS HoTenNguoiHien,
    nh.CCCD AS CCCDNguoiHien,
    nh.SDT AS SDTNguoiHien,
    nh.NhomMau AS NhomMauNguoiHien,
    nh.RhFactor AS RhFactorNguoiHien,
    dbo.fn_FormatNhomMau(nh.NhomMau, nh.RhFactor) AS NhomMauDayDu,
    d.MaDot,
    dot.TenDot,
    dot.NgayBatDau AS NgayBatDauDot,
    dot.NgayKetThuc AS NgayKetThucDot,
    d.NgayDangKy,
    d.NgayHien,
    d.SoLuongMauHien,
    d.TrangThai,
    d.GhiChu
FROM DangKyHien d
LEFT JOIN NguoiHienMau nh ON d.MaNguoiHien = nh.MaNguoiHien
LEFT JOIN DotHienMau dot ON d.MaDot = dot.MaDot;
GO

-- View 3: Chi tiết Kết quả khám sàng lọc kèm người khám và người hiến
IF OBJECT_ID(N'dbo.vw_KetQuaKhamChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_KetQuaKhamChiTiet;
GO

CREATE VIEW dbo.vw_KetQuaKhamChiTiet
AS
SELECT
    k.MaKetQua,
    k.MaDangKy,
    d.MaNguoiHien,
    nh.HoTen AS HoTenNguoiHien,
    nh.SDT AS SDTNguoiHien,
    dot.TenDot,
    k.MaNhanVien,
    nv.HoTen AS HoTenNhanVien,
    k.HuyetAp,
    k.NhipTim,
    k.HbLevel,
    k.KetLuan,
    k.NgayKham,
    k.GhiChu
FROM KetQuaKham k
LEFT JOIN DangKyHien d ON k.MaDangKy = d.MaDangKy
LEFT JOIN NguoiHienMau nh ON d.MaNguoiHien = nh.MaNguoiHien
LEFT JOIN DotHienMau dot ON d.MaDot = dot.MaDot
LEFT JOIN NhanVienYTe nv ON k.MaNhanVien = nv.MaNhanVien;
GO

-- View 4: Chi tiết Giấy chứng nhận hiến máu
IF OBJECT_ID(N'dbo.vw_GiayChungNhanChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_GiayChungNhanChiTiet;
GO

CREATE VIEW dbo.vw_GiayChungNhanChiTiet
AS
SELECT
    g.MaGiay,
    g.MaNguoiHien,
    nh.HoTen AS HoTenNguoiHien,
    nh.CCCD AS CCCDNguoiHien,
    nh.SDT AS SDTNguoiHien,
    nh.NhomMau AS NhomMauNguoiHien,
    nh.RhFactor AS RhFactorNguoiHien,
    dbo.fn_FormatNhomMau(nh.NhomMau, nh.RhFactor) AS NhomMauDayDu,
    g.MaDot,
    dot.TenDot,
    cs.TenCoSo,
    g.NgayCap,
    g.SoLanHien,
    g.GhiChu
FROM GiayChungNhan g
LEFT JOIN NguoiHienMau nh ON g.MaNguoiHien = nh.MaNguoiHien
LEFT JOIN DotHienMau dot ON g.MaDot = dot.MaDot
LEFT JOIN CoSoTiepNhan cs ON dot.MaCoSo = cs.MaCoSo;
GO

-- View 5: Chi tiết Đợt hiến máu kèm cơ sở tiếp nhận và thống kê nhanh
IF OBJECT_ID(N'dbo.vw_DotHienMauChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_DotHienMauChiTiet;
GO

CREATE VIEW dbo.vw_DotHienMauChiTiet
AS
SELECT
    dot.MaDot,
    dot.TenDot,
    dot.NgayBatDau,
    dot.NgayKetThuc,
    dot.MaCoSo,
    cs.TenCoSo,
    cs.DiaChi AS DiaChiCoSo,
    cs.SDT AS SDTCoSo,
    dbo.fn_GetTrangThaiDotHien(dot.NgayBatDau, dot.NgayKetThuc, dot.TrangThai) AS TrangThai,
    (SELECT COUNT(1) FROM DangKyHien d WHERE d.MaDot = dot.MaDot) AS TongNguoiDangKy,
    (SELECT COUNT(1) FROM DangKyHien d WHERE d.MaDot = dot.MaDot AND d.TrangThai = N'Đã hiến') AS TongNguoiDaHien,
    (SELECT ISNULL(SUM(d.SoLuongMauHien), 0) FROM DangKyHien d WHERE d.MaDot = dot.MaDot AND d.TrangThai = N'Đã hiến') AS TongLuongMauThuDuoc
FROM DotHienMau dot
LEFT JOIN CoSoTiepNhan cs ON dot.MaCoSo = cs.MaCoSo;
GO

-- View 6: Chi tiết Người hiến máu kèm tuổi và lịch sử hiến
IF OBJECT_ID(N'dbo.vw_NguoiHienMauChiTiet', N'V') IS NOT NULL
    DROP VIEW dbo.vw_NguoiHienMauChiTiet;
GO

CREATE VIEW dbo.vw_NguoiHienMauChiTiet
AS
SELECT
    nh.MaNguoiHien,
    nh.HoTen,
    nh.CCCD,
    nh.NgaySinh,
    dbo.fn_TinhTuoi(nh.NgaySinh) AS Tuoi,
    nh.GioiTinh,
    nh.DiaChi,
    nh.Email,
    nh.SDT,
    nh.NhomMau,
    nh.RhFactor,
    dbo.fn_FormatNhomMau(nh.NhomMau, nh.RhFactor) AS NhomMauDayDu,
    dbo.fn_DemSoLanHienMau(nh.MaNguoiHien) AS TongSoLanDaHien,
    (SELECT MAX(d.NgayHien) FROM DangKyHien d WHERE d.MaNguoiHien = nh.MaNguoiHien AND d.TrangThai = N'Đã hiến') AS NgayHienGanNhat,
    dbo.fn_KiemTraDieuKienHienMau(nh.MaNguoiHien, CAST(GETDATE() AS DATE)) AS TrangThaiKhaDung
FROM NguoiHienMau nh;
GO

-- View 7: Báo cáo tồn kho máu theo nhóm máu
IF OBJECT_ID(N'dbo.vw_BaoCaoTonKhoMau', N'V') IS NOT NULL
    DROP VIEW dbo.vw_BaoCaoTonKhoMau;
GO

CREATE VIEW dbo.vw_BaoCaoTonKhoMau
AS
SELECT
    dbo.fn_FormatNhomMau(NhomMau, RhFactor) AS NhomMauDayDu,
    NhomMau,
    RhFactor,
    TheLoaiMau,
    COUNT(1) AS TongSoTui,
    SUM(CASE WHEN dbo.fn_GetTrangThaiTuiMau(HanSuDung, TrangThai) = N'Đang lưu trữ' THEN 1 ELSE 0 END) AS SoTuiDangLuuTru,
    SUM(CASE WHEN dbo.fn_GetTrangThaiTuiMau(HanSuDung, TrangThai) = N'Hết hạn' THEN 1 ELSE 0 END) AS SoTuiHetHan,
    SUM(CASE WHEN TrangThai = N'Đang lưu trữ' AND HanSuDung IS NOT NULL AND HanSuDung >= CAST(GETDATE() AS DATE) AND HanSuDung <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) THEN 1 ELSE 0 END) AS SoTuiSapHetHan,
    SUM(CASE WHEN TrangThai = N'Đã sử dụng' THEN 1 ELSE 0 END) AS SoTuiDaSuDung,
    SUM(ISNULL(TheTich, 0)) AS TongTheTichML
FROM TuiMau
GROUP BY NhomMau, RhFactor, TheLoaiMau;
GO



-- 3. TRIGGERS (TỰ ĐỘNG HÓA TOÀN BỘ NGHIỆP VỤ & BẢO VỆ DỮ LIỆU)


-- Trigger 1: Tự động tính Hạn Sử Dụng và tự động chuyển trạng thái khi thêm hoặc sửa túi máu
IF OBJECT_ID(N'dbo.trg_TuiMau_AutoHanSuDung', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_TuiMau_AutoHanSuDung;
GO

CREATE TRIGGER dbo.trg_TuiMau_AutoHanSuDung
ON TuiMau
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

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

-- Trigger 2: Khi thêm túi máu, tự động cập nhật DangKyHien thành 'Đã hiến'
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

-- Trigger 3: Khi có kết quả khám sàng lọc, tự động cập nhật trạng thái DangKyHien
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

-- Trigger 4: Tự động tính số lần hiến máu khi cấp Giấy Chứng Nhận nếu chưa có
IF OBJECT_ID(N'dbo.trg_GiayChungNhan_AutoSoLanHien', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_GiayChungNhan_AutoSoLanHien;
GO

CREATE TRIGGER dbo.trg_GiayChungNhan_AutoSoLanHien
ON GiayChungNhan
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE g
    SET g.SoLanHien = CASE 
        WHEN dbo.fn_DemSoLanHienMau(i.MaNguoiHien) > 0 THEN dbo.fn_DemSoLanHienMau(i.MaNguoiHien) 
        ELSE 1 
    END
    FROM GiayChungNhan g
    INNER JOIN inserted i ON g.MaGiay = i.MaGiay
    WHERE g.SoLanHien IS NULL OR g.SoLanHien <= 0;
END;
GO

-- Trigger 5: Bảo vệ an toàn tài khoản root Admin không bị xóa
IF OBJECT_ID(N'dbo.trg_TaiKhoan_ProtectAdmin', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_TaiKhoan_ProtectAdmin;
GO

CREATE TRIGGER dbo.trg_TaiKhoan_ProtectAdmin
ON TaiKhoan
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE LOWER(TenDangNhap) = 'admin')
    BEGIN
        RAISERROR(N'Không thể xóa tài khoản Quản trị viên hệ thống gốc (admin).', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    DELETE FROM TaiKhoan
    WHERE MaTaiKhoan IN (SELECT MaTaiKhoan FROM deleted);
END;
GO



-- 4. STORED PROCEDURES (THỦ TỤC NGHIỆP VỤ & BÁO CÁO)


-- Procedure 1: Đăng ký hiến máu với toàn bộ kiểm tra ràng buộc nghiệp vụ
IF OBJECT_ID(N'dbo.sp_DangKyHienMau', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DangKyHienMau;
GO

CREATE PROCEDURE dbo.sp_DangKyHienMau
    @MaNguoiHien VARCHAR(10),
    @MaDot VARCHAR(10),
    @NgayDangKy DATE = NULL,
    @GhiChu NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Kiểm tra đợt hiến máu
        DECLARE @DotStatus NVARCHAR(50);
        SELECT @DotStatus = TrangThai FROM DotHienMau WHERE MaDot = @MaDot;
        IF @DotStatus IS NULL
        BEGIN
            RAISERROR(N'Đợt hiến máu "%s" không tồn tại.', 16, 1, @MaDot);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @DotStatus IN (N'Đã kết thúc', N'Đã hủy')
        BEGIN
            RAISERROR(N'Đợt hiến máu này "%s" không thể đăng ký thêm.', 16, 1, @DotStatus);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- 2. Kiểm tra trùng lặp trong đợt
        IF EXISTS (SELECT 1 FROM DangKyHien WHERE MaNguoiHien = @MaNguoiHien AND MaDot = @MaDot)
        BEGIN
            RAISERROR(N'Người hiến máu này đã đăng ký tham gia đợt hiến đã chọn.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- 3. Kiểm tra điều kiện hiến (tuổi, khoảng cách 84 ngày)
        DECLARE @CheckResult NVARCHAR(250) = dbo.fn_KiemTraDieuKienHienMau(@MaNguoiHien, @NgayDangKy);
        IF @CheckResult <> N'Đủ điều kiện'
        BEGIN
            RAISERROR(@CheckResult, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @NgayDangKy IS NULL
            SET @NgayDangKy = CAST(GETDATE() AS DATE);

        -- 4. Thực hiện thêm đăng ký
        INSERT INTO DangKyHien (MaNguoiHien, MaDot, NgayDangKy, TrangThai, GhiChu)
        VALUES (@MaNguoiHien, @MaDot, @NgayDangKy, N'Đã đăng ký', @GhiChu);

        DECLARE @NewId INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
        SELECT @NewId AS MaDangKy;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Procedure 2: Lưu kết quả khám sàng lọc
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

-- Procedure 3: Tiếp nhận túi máu vào kho lưu trữ (Bắt buộc kiểm tra kết quả Khám sàng lọc Đủ điều kiện)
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

-- Procedure 4: Cấp phát Giấy chứng nhận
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

-- Procedure 5: Thống kê Dashboard theo thời gian thực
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

-- Procedure 6: Báo cáo chi tiết kết quả một đợt hiến máu
IF OBJECT_ID(N'dbo.sp_BaoCaoTongKetDotHien', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_BaoCaoTongKetDotHien;
GO

CREATE PROCEDURE dbo.sp_BaoCaoTongKetDotHien
    @MaDot VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Thông tin tổng hợp đợt hiến
    SELECT 
        dot.MaDot,
        dot.TenDot,
        dot.NgayBatDau,
        dot.NgayKetThuc,
        cs.TenCoSo,
        dot.TrangThai,
        (SELECT COUNT(1) FROM DangKyHien WHERE MaDot = @MaDot) AS TongDangKy,
        (SELECT COUNT(1) FROM DangKyHien WHERE MaDot = @MaDot AND TrangThai = N'Đã khám') AS TongDaKham,
        (SELECT COUNT(1) FROM DangKyHien WHERE MaDot = @MaDot AND TrangThai = N'Đủ điều kiện') AS TongDuDieuKien,
        (SELECT COUNT(1) FROM DangKyHien WHERE MaDot = @MaDot AND TrangThai = N'Đã hiến') AS TongDaHien,
        (SELECT ISNULL(SUM(SoLuongMauHien), 0) FROM DangKyHien WHERE MaDot = @MaDot AND TrangThai = N'Đã hiến') AS TongTheTichThuDuoc
    FROM DotHienMau dot
    LEFT JOIN CoSoTiepNhan cs ON dot.MaCoSo = cs.MaCoSo
    WHERE dot.MaDot = @MaDot;

    -- 2. Phân bố thể tích máu thu được theo nhóm máu trong đợt
    SELECT
        dbo.fn_FormatNhomMau(tm.NhomMau, tm.RhFactor) AS NhomMauDayDu,
        COUNT(1) AS SoLuongTui,
        SUM(tm.TheTich) AS TongTheTichML
    FROM TuiMau tm
    INNER JOIN DangKyHien d ON tm.MaDangKy = d.MaDangKy
    WHERE d.MaDot = @MaDot
    GROUP BY tm.NhomMau, tm.RhFactor;
END;
GO

-- Procedure 7: Cập nhật đồng bộ các túi máu hết hạn trong kho và tự động ghi nhật ký 'Quá hạn'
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

    UPDATE TuiMau
    SET TrangThai = N'Đang lưu trữ'
    WHERE TrangThai = N'Hết hạn'
      AND HanSuDung IS NOT NULL
      AND HanSuDung >= @Today;

    SELECT @UpdatedCount AS SoLuongTuiMauHetHanDaCapNhat;
END;
GO

PRINT N'>>> ĐÃ TẠO TOÀN DIỆN HỆ THỐNG VIEWS, FUNCTIONS, TRIGGERS VÀ STORED PROCEDURES CHO CSDL BLOODDONATE <<<';
