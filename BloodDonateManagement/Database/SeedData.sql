USE BloodDonate;
GO


-- SCRIPT NẠP DỮ LIỆU THỰC TẾ & MỞ RỘNG (REALISTIC EXTENDED SEED DATA)
-- Hệ thống Quản lý Hoạt động Hiến máu Tình nguyện Việt Nam



-- 1. CƠ SỞ TIẾP NHẬN MÁU (20 Bệnh viện & Trung tâm Huyết học hàng đầu Việt Nam)

MERGE INTO CoSoTiepNhan AS Target
USING (VALUES
    ('CS01', N'Viện Huyết học - Truyền máu Trung ương', N'Phố Phạm Văn Bạch, Yên Hòa, Cầu Giấy, Hà Nội', '02437821895', 'vienhuyethoc@nihbt.gov.vn', N'Trung tâm máu Quốc gia'),
    ('CS02', N'Bệnh viện Truyền máu Huyết học TP.HCM', N'118 Hồng Bàng, Phường 12, Quận 5, TP.HCM', '02839557858', 'bvtruyenmau@tphcm.gov.vn', N'Trung tâm máu Khu vực'),
    ('CS03', N'Bệnh viện Chợ Rẫy', N'201B Nguyễn Chí Thanh, Phường 12, Quận 5, TP.HCM', '02838554137', 'bvchoray@choray.vn', N'Bệnh viện Đa khoa TW'),
    ('CS04', N'Trung tâm Huyết học Truyền máu - BV TW Huế', N'16 Lê Lợi, Vĩnh Ninh, TP. Huế, Thừa Thiên Huế', '02343822325', 'tthhtmbvtwhue@hue.gov.vn', N'Trung tâm máu Khu vực'),
    ('CS05', N'Trung tâm Huyết học - Truyền máu TP. Cần Thơ', N'317 Nguyễn Văn Linh, An Khánh, Ninh Kiều, Cần Thơ', '02923821234', 'tthhtmtpct@cantho.gov.vn', N'Trung tâm máu Khu vực'),
    ('CS06', N'Bệnh viện Đa khoa Đà Nẵng', N'124 Hải Phòng, Thạch Thang, Hải Châu, Đà Nẵng', '02363821118', 'bvdakhoadn@danang.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS07', N'Bệnh viện Hữu nghị Việt Đức', N'40 Tràng Thi, Hàng Bông, Hoàn Kiếm, Hà Nội', '02438253531', 'bvvd@vietduc.gov.vn', N'Bệnh viện Ngoại khoa TW'),
    ('CS08', N'Bệnh viện Bạch Mai', N'78 Giải Phóng, Phương Mai, Đống Đa, Hà Nội', '02438693731', 'bvbachmai@bachmai.gov.vn', N'Bệnh viện Đa khoa TW'),
    ('CS09', N'Bệnh viện Quân y 103', N'261 Phùng Hưng, Phúc La, Hà Đông, Hà Nội', '02433115689', 'bv103@hocvienquany.vn', N'Bệnh viện Quân đội'),
    ('CS10', N'Bệnh viện Quân y 175', N'786 Nguyễn Kiệm, Phường 3, Gò Vấp, TP.HCM', '02838954988', 'bv175@quany175.vn', N'Bệnh viện Quân đội'),
    ('CS11', N'Trung tâm Huyết học - Truyền máu Thái Nguyên', N'479 Lương Ngọc Quyến, Phan Đình Phùng, Thái Nguyên', '02083855365', 'tthhtmthainguyen@thainguyen.gov.vn', N'Trung tâm máu Khu vực'),
    ('CS12', N'Bệnh viện Đa khoa tỉnh Thanh Hóa', N'181 Hải Thượng Lãn Ông, Đông Vệ, TP. Thanh Hóa', '02373951555', 'bvdkthanhhoa@thanhhoa.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS13', N'Bệnh viện Đa khoa vùng Tây Nguyên', N'184 Trần Quý Cáp, Tự An, TP. Buôn Ma Thuột, Đắk Lắk', '02623812111', 'bvdktaynguyen@daklak.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS14', N'Bệnh viện Đa khoa Trung ương Cần Thơ', N'315 Nguyễn Văn Linh, An Khánh, Ninh Kiều, Cần Thơ', '02923820071', 'bvdktwct@cantho.gov.vn', N'Bệnh viện Đa khoa TW'),
    ('CS15', N'Bệnh viện Thống Nhất TP.HCM', N'1 Lý Thường Kiệt, Phường 7, Tân Bình, TP.HCM', '02838642142', 'bvthongnhat@thongnhat.vn', N'Bệnh viện tuyến TW'),
    ('CS16', N'Bệnh viện Đại học Y Dược TP.HCM', N'215 Hồng Bàng, Phường 11, Quận 5, TP.HCM', '02838554269', 'bvdhyd@umc.edu.vn', N'Bệnh viện Đại học'),
    ('CS17', N'Bệnh viện Hữu nghị Đa khoa Nghệ An', N'Km 5, Đại lộ Lê Nin, Nghi Phú, TP. Vinh, Nghệ An', '02383844528', 'bvdanghean@nghean.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS18', N'Bệnh viện Đa khoa tỉnh Khánh Hòa', N'19 Yersin, Lộc Thọ, TP. Nha Trang, Khánh Hòa', '02583822175', 'bvdkkhanhhoa@khanhhoa.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS19', N'Bệnh viện Đa khoa tỉnh Bình Dương', N'5 Phạm Ngọc Thạch, Hiệp Thành, TP. Thủ Dầu Một, Bình Dương', '02743822252', 'bvdkbinhduong@binhduong.gov.vn', N'Bệnh viện tuyến Tỉnh/TP'),
    ('CS20', N'Bệnh viện Trung ương Quân đội 108', N'1 Trần Hưng Đạo, Bạch Đằng, Hai Bà Trưng, Hà Nội', '02462784118', 'bv108@benhvien108.vn', N'Bệnh viện Quân đội')
) AS Source (MaCoSo, TenCoSo, DiaChi, SDT, Email, LoaiCoSo)
ON Target.MaCoSo = Source.MaCoSo
WHEN MATCHED THEN
    UPDATE SET TenCoSo = Source.TenCoSo, DiaChi = Source.DiaChi, SDT = Source.SDT, Email = Source.Email, LoaiCoSo = Source.LoaiCoSo
WHEN NOT MATCHED THEN
    INSERT (MaCoSo, TenCoSo, DiaChi, SDT, Email, LoaiCoSo)
    VALUES (Source.MaCoSo, Source.TenCoSo, Source.DiaChi, Source.SDT, Source.Email, Source.LoaiCoSo);
GO


-- 2. NHÂN VIÊN Y TẾ & BÁC SĨ (Bác sĩ chuyên khoa, Điều dưỡng, Kỹ thuật viên)

MERGE INTO NhanVienYTe AS Target
USING (VALUES
    ('NV01', N'Nguyễn Phúc Sang', N'Quản trị viên hệ thống', 'CS01', 'admin@blooddonate.com', '0988112233'),
    ('NV02', N'BS.CKII. Trần Thanh Tuấn', N'Bác sĩ Trưởng khoa Tiếp nhận máu', 'CS01', 'tuan.tt@nihbt.gov.vn', '0912345671'),
    ('NV03', N'ThS.BS. Lê Thị Mai Lan', N'Bác sĩ Khám sàng lọc', 'CS02', 'lan.ltm@bvtruyenmau.gov.vn', '0912345672'),
    ('NV04', N'BS. Phạm Hoàng Nam', N'Bác sĩ Huyết học lâm sàng', 'CS03', 'nam.ph@choray.vn', '0912345673'),
    ('NV05', N'CN. Đỗ Thị Thu Hằng', N'Điều dưỡng trưởng', 'CS01', 'hang.dtt@nihbt.gov.vn', '0912345674'),
    ('NV06', N'KTV. Vũ Quốc Đạt', N'Kỹ thuật viên Xét nghiệm & Kho máu', 'CS02', 'dat.vq@bvtruyenmau.gov.vn', '0912345675'),
    ('NV07', N'BS.CKI. Hoàng Văn Dũng', N'Bác sĩ Khám sàng lọc', 'CS06', 'dung.hv@danang.gov.vn', '0912345676'),
    ('NV08', N'CN. Nguyễn Thị Kim Oanh', N'Điều dưỡng viên tiếp nhận', 'CS04', 'oanh.ntk@bvtwhue.vn', '0912345677'),
    ('NV09', N'ThS.BS. Võ Minh Phương', N'Bác sĩ Khám sàng lọc', 'CS05', 'phuong.vm@cantho.gov.vn', '0912345678'),
    ('NV10', N'BS.CKII. Nguyễn Đức Hải', N'Phó Giám đốc Trung tâm máu', 'CS08', 'hai.nd@bachmai.gov.vn', '0912345679'),
    ('NV11', N'KTV. Phan Thanh Bình', N'Kỹ thuật viên Sàng lọc virus', 'CS01', 'binh.pt@nihbt.gov.vn', '0912345680'),
    ('NV12', N'CN. Trịnh Mỹ Linh', N'Điều dưỡng viên lấy máu', 'CS02', 'linh.tm@bvtruyenmau.gov.vn', '0912345681'),
    ('NV13', N'BS. Đặng Quốc Hùng', N'Bác sĩ Sàng lọc hiến máu ngoại viện', 'CS07', 'hung.dq@vietduc.gov.vn', '0912345682'),
    ('NV14', N'CN. Lê Thảo Vy', N'Điều dưỡng viên Chăm sóc người hiến', 'CS03', 'vy.lt@choray.vn', '0912345683'),
    ('NV15', N'ThS.BS. Bùi Quang Minh', N'Bác sĩ Xét nghiệm Huyết thanh học', 'CS10', 'minh.bq@quany175.vn', '0912345684'),
    ('NV16', N'KTV. Đỗ Thành Đạt', N'Kỹ thuật viên Điều chế chế phẩm máu', 'CS01', 'dat.dt@nihbt.gov.vn', '0912345685'),
    ('NV17', N'BS.CKI. Trần Diệu Hương', N'Bác sĩ Khám sàng lọc tình nguyện', 'CS13', 'huong.td@daklak.gov.vn', '0912345686'),
    ('NV18', N'CN. Lâm Hoàng Yến', N'Điều dưỡng viên tiếp nhận', 'CS16', 'yen.lh@umc.edu.vn', '0912345687'),
    ('NV19', N'BS. Đoàn Minh Tâm', N'Bác sĩ Khám sàng lọc', 'CS17', 'tam.dm@nghean.gov.vn', '0912345688'),
    ('NV20', N'KTV. Nguyễn Văn Toàn', N'Kỹ thuật viên Kho bảo quản máu', 'CS20', 'toan.nv@benhvien108.vn', '0912345689')
) AS Source (MaNhanVien, HoTen, ChucVu, MaCoSo, Email, SDT)
ON Target.MaNhanVien = Source.MaNhanVien
WHEN MATCHED THEN
    UPDATE SET HoTen = Source.HoTen, ChucVu = Source.ChucVu, MaCoSo = Source.MaCoSo, Email = Source.Email, SDT = Source.SDT
WHEN NOT MATCHED THEN
    INSERT (MaNhanVien, HoTen, ChucVu, MaCoSo, Email, SDT)
    VALUES (Source.MaNhanVien, Source.HoTen, Source.ChucVu, Source.MaCoSo, Source.Email, Source.SDT);
GO


-- 3. TÀI KHOẢN HỆ THỐNG

MERGE INTO TaiKhoan AS Target
USING (VALUES
    ('admin', '123456', 'NV01', N'Admin', 1),
    ('bs_tuan', '123456', 'NV02', N'NhanVien', 1),
    ('bs_lan', '123456', 'NV03', N'NhanVien', 1),
    ('bs_nam', '123456', 'NV04', N'NhanVien', 1),
    ('dd_hang', '123456', 'NV05', N'NhanVien', 1),
    ('ktv_dat', '123456', 'NV06', N'NhanVien', 1),
    ('bs_dung', '123456', 'NV07', N'NhanVien', 1),
    ('dd_oanh', '123456', 'NV08', N'NhanVien', 1),
    ('bs_phuong', '123456', 'NV09', N'NhanVien', 1),
    ('bs_hai', '123456', 'NV10', N'NhanVien', 1),
    ('ktv_binh', '123456', 'NV11', N'NhanVien', 1),
    ('dd_linh', '123456', 'NV12', N'NhanVien', 1),
    ('bs_hung', '123456', 'NV13', N'NhanVien', 1),
    ('dd_vy', '123456', 'NV14', N'NhanVien', 1),
    ('bs_minh', '123456', 'NV15', N'NhanVien', 1)
) AS Source (TenDangNhap, MatKhau, MaNhanVien, VaiTro, TrangThai)
ON Target.TenDangNhap = Source.TenDangNhap
WHEN MATCHED THEN
    UPDATE SET MaNhanVien = Source.MaNhanVien, VaiTro = Source.VaiTro, TrangThai = Source.TrangThai
WHEN NOT MATCHED THEN
    INSERT (TenDangNhap, MatKhau, MaNhanVien, VaiTro, TrangThai)
    VALUES (Source.TenDangNhap, Source.MatKhau, Source.MaNhanVien, Source.VaiTro, Source.TrangThai);
GO


-- 4. NGƯỜI HIẾN MÁU (50 Người thực tế: đa dạng tỉnh thành, nhóm máu, CCCD 12 số)

MERGE INTO NguoiHienMau AS Target
USING (VALUES
    ('NH001', N'Trần Đình Trọng', '001095012345', '1995-04-25', N'Nam', N'Số 45 Hoàng Hoa Thám, Ba Đình, Hà Nội', 'trong.td@gmail.com', '0901234001', 'O', '+'),
    ('NH002', N'Nguyễn Thùy Linh', '079198023456', '1998-11-12', N'Nữ', N'Số 120 Điện Biên Phủ, Quận 3, TP.HCM', 'thuylinh.ng@gmail.com', '0901234002', 'A', '+'),
    ('NH003', N'Lê Hoàng Long', '048092034567', '1992-08-05', N'Nam', N'28 Nguyễn Thị Minh Khai, Hải Châu, Đà Nẵng', 'long.lh@yahoo.com', '0901234003', 'B', '+'),
    ('NH004', N'Phạm Thu Hà', '001199045678', '1999-02-18', N'Nữ', N'88 Cầu Giấy, Quan Hoa, Cầu Giấy, Hà Nội', 'ha.pham@outlook.com', '0901234004', 'AB', '+'),
    ('NH005', N'Võ Minh Trí', '079088056789', '1988-06-30', N'Nam', N'15 Lý Tự Trọng, Bến Nghé, Quận 1, TP.HCM', 'tri.vo@gmail.com', '0901234005', 'O', '-'),
    ('NH006', N'Đặng Phương Thảo', '001196067890', '1996-09-15', N'Nữ', N'215 Trần Phú, Hà Đông, Hà Nội', 'thao.dp@gmail.com', '0901234006', 'A', '-'),
    ('NH007', N'Bùi Tuấn Anh', '036094078901', '1994-03-22', N'Nam', N'52 Lê Duẩn, TP. Vinh, Nghệ An', 'tuananh.bui@gmail.com', '0901234007', 'B', '-'),
    ('NH008', N'Hoàng Ngọc Ánh', '079101089012', '2001-10-08', N'Nữ', N'72 Hùng Vương, Ninh Kiều, Cần Thơ', 'ngocanh.hoang@gmail.com', '0901234008', 'O', '+'),
    ('NH009', N'Đỗ Khắc Nam', '001085090123', '1985-12-04', N'Nam', N'104 Giải Phóng, Phương Mai, Đống Đa, Hà Nội', 'nam.dokhac@gmail.com', '0901234009', 'AB', '-'),
    ('NH010', N'Vũ Thị Bích Ngọc', '048197101234', '1997-07-19', N'Nữ', N'36 Bạch Đằng, Thạch Thang, Hải Châu, Đà Nẵng', 'ngoc.vu@gmail.com', '0901234010', 'O', '+'),
    ('NH011', N'Nguyễn Văn An', '001090011223', '1990-01-15', N'Nam', N'Số 12 Chùa Bộc, Đống Đa, Hà Nội', 'an.nguyen90@gmail.com', '0901234011', 'O', '+'),
    ('NH012', N'Trần Thị Mai', '079193022334', '1993-05-20', N'Nữ', N'45 Hai Bà Trưng, Phường Bến Nghé, Quận 1, TP.HCM', 'mai.tran93@gmail.com', '0901234012', 'A', '+'),
    ('NH013', N'Lê Văn Hùng', '038089033445', '1989-09-12', N'Nam', N'88 Quang Trung, TP. Thanh Hóa, Thanh Hóa', 'hung.le89@gmail.com', '0901234013', 'B', '+'),
    ('NH014', N'Phạm Minh Tuấn', '031097044556', '1997-03-30', N'Nam', N'102 Lạch Tray, Ngô Quyền, Hải Phòng', 'tuan.pham97@gmail.com', '0901234014', 'O', '+'),
    ('NH015', N'Hoàng Thị Lan', '079195055667', '1995-12-01', N'Nữ', N'234 Cách Mạng Tháng 8, Quận 10, TP.HCM', 'lan.hoang95@gmail.com', '0901234015', 'O', '+'),
    ('NH016', N'Đỗ Quốc Bảo', '001098066778', '1998-07-14', N'Nam', N'15 Xuân Thủy, Cầu Giấy, Hà Nội', 'bao.do98@gmail.com', '0901234016', 'B', '+'),
    ('NH017', N'Ngô Thị Hương', '046092077889', '1992-04-18', N'Nữ', N'67 Hùng Vương, TP. Huế, Thừa Thiên Huế', 'huong.ngo92@gmail.com', '0901234017', 'A', '+'),
    ('NH018', N'Vũ Hải Đăng', '074096088990', '1996-11-25', N'Nam', N'12 Đại lộ Bình Dương, TP. Thủ Dầu Một, Bình Dương', 'dang.vu96@gmail.com', '0901234018', 'O', '+'),
    ('NH019', N'Dương Thị Thanh', '066099099001', '1999-08-09', N'Nữ', N'78 Nguyễn Huệ, TP. Buôn Ma Thuột, Đắk Lắk', 'thanh.duong99@gmail.com', '0901234019', 'AB', '+'),
    ('NH020', N'Bùi Hữu Phước', '092091100112', '1991-06-22', N'Nam', N'34 Đường 30/4, Ninh Kiều, Cần Thơ', 'phuoc.bui91@gmail.com', '0901234020', 'O', '+'),
    ('NH021', N'Lý Thiên Kim', '079199111223', '1999-10-15', N'Nữ', N'56 Nguyễn Thị Minh Khai, Quận 3, TP.HCM', 'kim.ly99@gmail.com', '0901234021', 'A', '+'),
    ('NH022', N'Đinh Trọng Đức', '001093122334', '1993-02-28', N'Nam', N'90 Phố Huế, Hai Bà Trưng, Hà Nội', 'duc.dinh93@gmail.com', '0901234022', 'B', '+'),
    ('NH023', N'Trịnh Yến Nhi', '056100133445', '2000-05-14', N'Nữ', N'120 Trần Phú, TP. Nha Trang, Khánh Hòa', 'nhi.trinh00@gmail.com', '0901234023', 'O', '+'),
    ('NH024', N'Cao Văn Sơn', '075087144556', '1987-10-03', N'Nam', N'45 Đồng Khởi, TP. Biên Hòa, Đồng Nai', 'son.cao87@gmail.com', '0901234024', 'O', '+'),
    ('NH025', N'Mai Tuyết Nhung', '001194155667', '1994-08-19', N'Nữ', N'77 Lạc Long Quân, Tây Hồ, Hà Nội', 'nhung.mai94@gmail.com', '0901234025', 'A', '+'),
    ('NH026', N'Hà Quang Dũng', '048095166778', '1995-03-11', N'Nam', N'210 Điện Biên Phủ, Thanh Khê, Đà Nẵng', 'dung.ha95@gmail.com', '0901234026', 'B', '+'),
    ('NH027', N'Tạ Bích Phượng', '019198177889', '1998-09-27', N'Nữ', N'89 Lương Ngọc Quyến, TP. Thái Nguyên, Thái Nguyên', 'phuong.ta98@gmail.com', '0901234027', 'O', '-'),
    ('NH028', N'Châu Thành Đạt', '079092188990', '1992-12-30', N'Nam', N'302 Võ Văn Kiệt, Quận 1, TP.HCM', 'dat.chau92@gmail.com', '0901234028', 'AB', '+'),
    ('NH029', N'Quách Ánh Dương', '001102199001', '2002-01-05', N'Nữ', N'18 Nguyễn Trãi, Thanh Xuân, Hà Nội', 'duong.quach02@gmail.com', '0901234029', 'O', '+'),
    ('NH030', N'Phan Tấn Tài', '080094200112', '1994-07-21', N'Nam', N'65 Trương Công Định, TP. Vũng Tàu, BR-VT', 'tai.phan94@gmail.com', '0901234030', 'B', '+'),
    ('NH031', N'Lâm Bích Hợp', '079196211223', '1996-04-02', N'Nữ', N'145 Sư Vạn Hạnh, Quận 10, TP.HCM', 'hop.lam96@gmail.com', '0901234031', 'A', '+'),
    ('NH032', N'Lương Tuấn Khang', '001099222334', '1999-11-17', N'Nam', N'54 Tây Sơn, Đống Đa, Hà Nội', 'khang.luong99@gmail.com', '0901234032', 'O', '+'),
    ('NH033', N'Đoàn Thúy Vy', '048101233445', '2001-02-14', N'Nữ', N'11 Nguyễn Hữu Thọ, Cẩm Lệ, Đà Nẵng', 'vy.doan01@gmail.com', '0901234033', 'O', '+'),
    ('NH034', N'Tô Vĩnh Phát', '079086244556', '1986-08-25', N'Nam', N'88 Trần Hưng Đạo, Quận 5, TP.HCM', 'phat.to86@gmail.com', '0901234034', 'B', '+'),
    ('NH035', N'Nghiêm Thu Trang', '001197255667', '1997-06-08', N'Nữ', N'22 Hàng Bài, Hoàn Kiếm, Hà Nội', 'trang.nghiem97@gmail.com', '0901234035', 'A', '-'),
    ('NH036', N'Hồ Bảo Long', '036098266778', '1998-03-19', N'Nam', N'142 Đinh Công Tráng, TP. Vinh, Nghệ An', 'long.ho98@gmail.com', '0901234036', 'O', '+'),
    ('NH037', N'Tạ Minh Châu', '001103277889', '2003-09-03', N'Nữ', N'63 Đại Cồ Việt, Hai Bà Trưng, Hà Nội', 'chau.ta03@gmail.com', '0901234037', 'AB', '+'),
    ('NH038', N'Dư Quốc Huy', '079095288990', '1995-10-29', N'Nam', N'93 Lý Thường Kiệt, Tân Bình, TP.HCM', 'huy.du95@gmail.com', '0901234038', 'O', '+'),
    ('NH039', N'Khổng Mỹ Duyên', '046199299001', '1999-07-07', N'Nữ', N'33 Lê Lợi, TP. Huế, Thừa Thiên Huế', 'duyen.khong99@gmail.com', '0901234039', 'B', '+'),
    ('NH040', N'Thạch Sĩ Phú', '092097300112', '1997-12-12', N'Nam', N'150 Mậu Thân, An Hòa, Ninh Kiều, Cần Thơ', 'phu.thach97@gmail.com', '0901234040', 'O', '+'),
    ('NH041', N'Diệp Gia Hân', '079102311223', '2002-05-18', N'Nữ', N'40 Phan Xích Long, Phú Nhuận, TP.HCM', 'han.diep02@gmail.com', '0901234041', 'A', '+'),
    ('NH042', N'Ông Thái Hòa', '001091322334', '1991-01-20', N'Nam', N'76 Giảng Võ, Ba Đình, Hà Nội', 'hoa.ong91@gmail.com', '0901234042', 'O', '+'),
    ('NH043', N'Vi Thùy Linh', '019196333445', '1996-08-31', N'Nữ', N'25 Hoàng Văn Thụ, TP. Thái Nguyên, Thái Nguyên', 'linh.vi96@gmail.com', '0901234043', 'B', '-'),
    ('NH044', N'Mã Minh Khôi', '079093344556', '1993-04-16', N'Nam', N'18 An Dương Vương, Quận 5, TP.HCM', 'khoi.ma93@gmail.com', '0901234044', 'O', '+'),
    ('NH045', N'Ân Ngọc Diễm', '048195355667', '1995-10-10', N'Nữ', N'55 Pastuer, Hải Châu, Đà Nẵng', 'diem.an95@gmail.com', '0901234045', 'AB', '-'),
    ('NH046', N'La Chí Cường', '001088366778', '1988-11-04', N'Nam', N'39 Phố Vọng, Hai Bà Trưng, Hà Nội', 'cuong.la88@gmail.com', '0901234046', 'O', '+'),
    ('NH047', N'Cung Thục Quyên', '079100377889', '2000-03-24', N'Nữ', N'66 Nam Kỳ Khởi Nghĩa, Quận 1, TP.HCM', 'quyen.cung00@gmail.com', '0901234047', 'A', '+'),
    ('NH048', N'Sầm Văn Tuấn', '038096388990', '1996-09-09', N'Nam', N'112 Lê Hoàn, TP. Thanh Hóa, Thanh Hóa', 'tuan.sam96@gmail.com', '0901234048', 'B', '+'),
    ('NH049', N'Phù Kim Oanh', '001198399001', '1998-01-26', N'Nữ', N'84 Nguyễn Chí Thanh, Đống Đa, Hà Nội', 'oanh.phu98@gmail.com', '0901234049', 'O', '+'),
    ('NH050', N'Kỳ Thế Hưng', '079094400112', '1994-06-15', N'Nam', N'220 Hoàng Văn Thụ, Tân Bình, TP.HCM', 'hung.ky94@gmail.com', '0901234050', 'O', '+')
) AS Source (MaNguoiHien, HoTen, CCCD, NgaySinh, GioiTinh, DiaChi, Email, SDT, NhomMau, RhFactor)
ON Target.MaNguoiHien = Source.MaNguoiHien
WHEN MATCHED THEN
    UPDATE SET HoTen = Source.HoTen, CCCD = Source.CCCD, NgaySinh = Source.NgaySinh, GioiTinh = Source.GioiTinh,
               DiaChi = Source.DiaChi, Email = Source.Email, SDT = Source.SDT, NhomMau = Source.NhomMau, RhFactor = Source.RhFactor
WHEN NOT MATCHED THEN
    INSERT (MaNguoiHien, HoTen, CCCD, NgaySinh, GioiTinh, DiaChi, Email, SDT, NhomMau, RhFactor)
    VALUES (Source.MaNguoiHien, Source.HoTen, Source.CCCD, Source.NgaySinh, Source.GioiTinh, Source.DiaChi, Source.Email, Source.SDT, Source.NhomMau, Source.RhFactor);
GO


-- 5. ĐỢT HIẾN MÁU (10 Đợt hiến máu trải dài qua các mùa và các trung tâm tiếp nhận)

MERGE INTO DotHienMau AS Target
USING (VALUES
    ('DOT2026-01', N'Lễ hội Xuân Hồng 2026 - Giọt hồng yêu thương', '2026-01-10', '2026-01-15', 'CS01', N'Đã kết thúc'),
    ('DOT2026-02', N'Chủ nhật Đỏ 2026 - Hiến máu cứu người, sinh mệnh bạn và tôi', '2026-01-20', '2026-01-25', 'CS08', N'Đã kết thúc'),
    ('DOT2026-03', N'Giọt hồng Blouse Trắng - Bệnh viện Chợ Rẫy', '2026-02-25', '2026-02-28', 'CS03', N'Đã kết thúc'),
    ('DOT2026-04', N'Ngày hội Hiến máu Sinh viên ĐHQG Hà Nội', '2026-03-20', '2026-03-23', 'CS01', N'Đã kết thúc'),
    ('DOT2026-05', N'Giọt máu Nghĩa tình - Công an Nhân dân Thủ đô', '2026-04-15', '2026-04-18', 'CS09', N'Đã kết thúc'),
    ('DOT2026-06', N'Hành trình Đỏ 2026 - Kết nối dòng máu Việt (TP.HCM)', '2026-08-01', '2026-08-31', 'CS02', N'Đang diễn ra'),
    ('DOT2026-07', N'Ngày hội Giọt hồng sông Hàn - Đà Nẵng 2026', '2026-08-15', '2026-09-05', 'CS06', N'Đang diễn ra'),
    ('DOT2026-08', N'Giọt máu Nghĩa tình Vì đồng bào Tây Nguyên 2026', '2026-09-01', '2026-09-15', 'CS13', N'Đang diễn ra'),
    ('DOT2026-09', N'Giọt hồng Đất Sen Hồng - Miền Tây Yêu Thương', '2026-09-10', '2026-09-25', 'CS05', N'Đang diễn ra'),
    ('DOT2026-10', N'Ngày hội Hiến máu Tri ân Người bệnh - BV Việt Đức', '2026-10-10', '2026-10-15', 'CS07', N'Sắp diễn ra'),
    ('DOT2026-11', N'Trái tim Tình nguyện - Bệnh viện Trung ương Huế', '2026-11-05', '2026-11-10', 'CS04', N'Sắp diễn ra'),
    ('DOT2026-12', N'Giọt hồng Doanh nghiệp & Người lao động Bình Dương', '2026-12-01', '2026-12-05', 'CS19', N'Sắp diễn ra')
) AS Source (MaDot, TenDot, NgayBatDau, NgayKetThuc, MaCoSo, TrangThai)
ON Target.MaDot = Source.MaDot
WHEN MATCHED THEN
    UPDATE SET TenDot = Source.TenDot, NgayBatDau = Source.NgayBatDau, NgayKetThuc = Source.NgayKetThuc, MaCoSo = Source.MaCoSo, TrangThai = Source.TrangThai
WHEN NOT MATCHED THEN
    INSERT (MaDot, TenDot, NgayBatDau, NgayKetThuc, MaCoSo, TrangThai)
    VALUES (Source.MaDot, Source.TenDot, Source.NgayBatDau, Source.NgayKetThuc, Source.MaCoSo, Source.TrangThai);
GO


-- 6. ĐĂNG KÝ HIẾN MÁU (Lượt đăng ký với nhiều trạng thái thực tế)

-- Tạm thời vô hiệu hóa Trigger để nạp bộ dữ liệu đầy đủ, sau đó kích hoạt lại
ALTER TABLE DangKyHien DISABLE TRIGGER ALL;
ALTER TABLE KetQuaKham DISABLE TRIGGER ALL;
ALTER TABLE TuiMau DISABLE TRIGGER ALL;
ALTER TABLE GiayChungNhan DISABLE TRIGGER ALL;
GO

-- Xóa dữ liệu cũ nếu muốn làm mới hoàn toàn hoặc chèn an toàn
IF NOT EXISTS (SELECT 1 FROM DangKyHien WHERE MaNguoiHien = 'NH011')
BEGIN
    INSERT INTO DangKyHien (MaNguoiHien, MaDot, NgayDangKy, NgayHien, SoLuongMauHien, TrangThai, GhiChu) VALUES
    -- Đợt 1: Lễ hội Xuân Hồng (Đã hoàn thành)
    ('NH001', 'DOT2026-01', '2026-01-10', '2026-01-11 08:30:00', 350, N'Đã hiến', N'Hiến máu toàn phần tốt'),
    ('NH002', 'DOT2026-01', '2026-01-10', '2026-01-11 09:15:00', 250, N'Đã hiến', N'Hiến máu lần đầu'),
    ('NH003', 'DOT2026-01', '2026-01-11', '2026-01-12 10:00:00', 450, N'Đã hiến', N'Thể trạng tốt, hiến 450ml'),
    ('NH004', 'DOT2026-01', '2026-01-11', NULL, NULL, N'Không đủ điều kiện', N'Huyết sắc tố thấp (Hb = 11.2 g/dL)'),
    ('NH011', 'DOT2026-01', '2026-01-11', '2026-01-12 08:45:00', 350, N'Đã hiến', N'Hiến máu tình nguyện định kỳ'),
    ('NH016', 'DOT2026-01', '2026-01-12', '2026-01-13 09:30:00', 350, N'Đã hiến', N'Thể trạng tốt'),
    ('NH022', 'DOT2026-01', '2026-01-12', '2026-01-13 10:15:00', 450, N'Đã hiến', N'Hiến máu 450ml'),
    ('NH025', 'DOT2026-01', '2026-01-13', NULL, NULL, N'Không đủ điều kiện', N'Huyết áp thấp 90/55 mmHg'),
    ('NH029', 'DOT2026-01', '2026-01-13', '2026-01-14 08:30:00', 250, N'Đã hiến', N'Sinh viên hiến máu lần đầu'),
    ('NH032', 'DOT2026-01', '2026-01-14', '2026-01-15 09:00:00', 350, N'Đã hiến', N'Sức khỏe bình thường'),

    -- Đợt 2: Chủ nhật Đỏ (BV Bạch Mai)
    ('NH009', 'DOT2026-02', '2026-01-20', '2026-01-21 08:30:00', 350, N'Đã hiến', N'Nhóm máu hiếm AB-'),
    ('NH035', 'DOT2026-02', '2026-01-20', '2026-01-21 09:00:00', 350, N'Đã hiến', N'Nhóm máu A- hiếm'),
    ('NH037', 'DOT2026-02', '2026-01-21', '2026-01-22 09:30:00', 250, N'Đã hiến', N'Nữ 50kg, hiến 250ml'),
    ('NH042', 'DOT2026-02', '2026-01-21', '2026-01-22 10:15:00', 450, N'Đã hiến', N'Thể lực tốt, hiến 450ml'),
    ('NH046', 'DOT2026-02', '2026-01-22', '2026-01-23 08:45:00', 350, N'Đã hiến', N'Đã hiến nhiều lần'),
    ('NH049', 'DOT2026-02', '2026-01-22', NULL, NULL, N'Không đủ điều kiện', N'Vừa uống thuốc kháng sinh 3 ngày trước'),

    -- Đợt 3: Blouse Trắng Chợ Rẫy
    ('NH012', 'DOT2026-03', '2026-02-25', '2026-02-26 08:30:00', 350, N'Đã hiến', N'Nhân viên y tế tình nguyện'),
    ('NH015', 'DOT2026-03', '2026-02-25', '2026-02-26 09:15:00', 350, N'Đã hiến', N'Hiến máu định kỳ'),
    ('NH021', 'DOT2026-03', '2026-02-26', '2026-02-27 09:45:00', 250, N'Đã hiến', N'Hiến 250ml'),
    ('NH028', 'DOT2026-03', '2026-02-26', '2026-02-27 10:30:00', 450, N'Đã hiến', N'Thể trạng tốt'),
    ('NH034', 'DOT2026-03', '2026-02-27', '2026-02-28 08:45:00', 350, N'Đã hiến', N'Hiến máu tốt'),

    -- Đợt 6: Hành trình Đỏ TP.HCM (Đang diễn ra)
    ('NH005', 'DOT2026-06', '2026-08-05', '2026-08-06 08:45:00', 350, N'Đã hiến', N'Nhóm máu hiếm O-, ưu tiên lưu trữ'),
    ('NH006', 'DOT2026-06', '2026-08-10', '2026-08-11 09:30:00', 350, N'Đã hiến', N'Nhóm máu A- hiếm'),
    ('NH007', 'DOT2026-06', '2026-08-15', NULL, NULL, N'Đủ điều kiện', N'Đã khám sàng lọc đạt tiêu chuẩn, chờ lấy máu'),
    ('NH008', 'DOT2026-06', '2026-08-20', NULL, NULL, N'Đã đăng ký', N'Đăng ký trực tuyến, chờ xếp lịch khám'),
    ('NH031', 'DOT2026-06', '2026-08-22', '2026-08-23 08:30:00', 350, N'Đã hiến', N'Hiến máu toàn phần'),
    ('NH038', 'DOT2026-06', '2026-08-24', '2026-08-25 09:00:00', 450, N'Đã hiến', N'Hiến 450ml'),
    ('NH041', 'DOT2026-06', '2026-08-25', NULL, NULL, N'Đã khám', N'Đã khám xong, kết luận Đủ điều kiện'),
    ('NH044', 'DOT2026-06', '2026-08-26', NULL, NULL, N'Đã đăng ký', N'Chờ ngày hội hiến máu'),
    ('NH047', 'DOT2026-06', '2026-08-27', '2026-08-28 08:45:00', 350, N'Đã hiến', N'Thể trạng tốt'),
    ('NH050', 'DOT2026-06', '2026-08-28', NULL, NULL, N'Đã đăng ký', N'Mới đăng ký qua app'),

    -- Đợt 7: Sông Hàn Đà Nẵng (Đang diễn ra)
    ('NH010', 'DOT2026-07', '2026-08-16', '2026-08-17 08:15:00', 350, N'Đã hiến', N'Hiến máu tốt'),
    ('NH026', 'DOT2026-07', '2026-08-18', '2026-08-19 09:00:00', 350, N'Đã hiến', N'Hiến máu định kỳ lần 4'),
    ('NH033', 'DOT2026-07', '2026-08-20', '2026-08-21 09:30:00', 250, N'Đã hiến', N'Sinh viên ĐH Đà Nẵng'),
    ('NH045', 'DOT2026-07', '2026-08-22', NULL, NULL, N'Đã khám', N'Khám đạt, nhóm AB- hiếm'),

    -- Đợt 8: Tây Nguyên (Đang diễn ra)
    ('NH019', 'DOT2026-08', '2026-09-02', '2026-09-03 08:30:00', 350, N'Đã hiến', N'Hiến máu nhân đạo Tây Nguyên'),
    
    -- Đợt 9: Cần Thơ (Đang diễn ra)
    ('NH020', 'DOT2026-09', '2026-09-12', '2026-09-13 08:30:00', 350, N'Đã hiến', N'Đã hiến máu thành công'),
    ('NH040', 'DOT2026-09', '2026-09-14', NULL, NULL, N'Đã đăng ký', N'Đăng ký tham gia đợt hiến'),

    -- Đợt 10: Sắp diễn ra
    ('NH014', 'DOT2026-10', '2026-09-20', NULL, NULL, N'Đã đăng ký', N'Đăng ký trước sự kiện'),
    ('NH018', 'DOT2026-12', '2026-09-22', NULL, NULL, N'Đã đăng ký', N'Công nhân khu công nghiệp đăng ký');
END
GO


-- 7. KẾT QUẢ KHÁM SÀNG LỌC (Khám thể lực, tim mạch, huyết áp, Hb)

IF NOT EXISTS (SELECT 1 FROM KetQuaKham WHERE MaDangKy = 5)
BEGIN
    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '120/80', 75, 14.2, N'Đủ điều kiện', '2026-01-11 08:15:00', N'Thể trạng khỏe mạnh, đủ điều kiện hiến 350ml'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH001' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '115/75', 78, 12.8, N'Đủ điều kiện', '2026-01-11 09:00:00', N'Nữ 48kg, đủ điều kiện hiến 250ml'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH002' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '125/82', 72, 15.5, N'Đủ điều kiện', '2026-01-12 09:40:00', N'Nam 72kg, thể lực tốt, hiến 450ml'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH003' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '105/65', 85, 11.2, N'Không đủ điều kiện', '2026-01-12 10:15:00', N'Huyết sắc tố Hb = 11.2 g/dL < 12.0, tạm hoãn hiến máu'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH004' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '120/80', 74, 14.5, N'Đủ điều kiện', '2026-01-12 08:30:00', N'Đủ tiêu chuẩn'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH011' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '122/78', 76, 14.8, N'Đủ điều kiện', '2026-01-13 09:10:00', N'Đủ tiêu chuẩn'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH016' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '130/85', 70, 16.0, N'Đủ điều kiện', '2026-01-13 09:50:00', N'Nam cao to, đủ điều kiện hiến 450ml'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH022' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV02', '90/55', 88, 12.1, N'Không đủ điều kiện', '2026-01-13 10:30:00', N'Huyết áp thấp 90/55 mmHg, khuyên nghỉ ngơi bồi dưỡng'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH025' AND d.MaDot = 'DOT2026-01' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV10', '125/80', 72, 15.1, N'Đủ điều kiện', '2026-01-21 08:15:00', N'Nhóm AB-, đủ tiêu chuẩn'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH009' AND d.MaDot = 'DOT2026-02' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV10', '118/76', 75, 13.6, N'Đủ điều kiện', '2026-01-21 08:45:00', N'Nhóm A-, đủ tiêu chuẩn'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH035' AND d.MaDot = 'DOT2026-02' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '120/78', 70, 14.8, N'Đủ điều kiện', '2026-08-06 08:30:00', N'Nhóm O- hiếm, đủ tiêu chuẩn lấy máu'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH005' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '118/76', 74, 13.5, N'Đủ điều kiện', '2026-08-11 09:10:00', N'Nhóm A- hiếm, đủ tiêu chuẩn'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH006' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '122/80', 76, 14.0, N'Đủ điều kiện', '2026-08-15 09:20:00', N'Đủ điều kiện, chờ lấy máu'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH007' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '120/80', 72, 14.6, N'Đủ điều kiện', '2026-08-23 08:15:00', N'Thể trạng tốt'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH031' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '128/82', 68, 15.8, N'Đủ điều kiện', '2026-08-25 08:45:00', N'Khỏe mạnh'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH038' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV03', '115/75', 76, 13.0, N'Đủ điều kiện', '2026-08-25 09:30:00', N'Khám đạt, chờ điều phối'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH041' AND d.MaDot = 'DOT2026-06' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV07', '118/75', 72, 13.8, N'Đủ điều kiện', '2026-08-17 08:00:00', N'Đủ tiêu chuẩn lấy máu'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH010' AND d.MaDot = 'DOT2026-07' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV07', '124/80', 74, 15.0, N'Đủ điều kiện', '2026-08-19 08:45:00', N'Đủ điều kiện hiến 350ml'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH026' AND d.MaDot = 'DOT2026-07' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV17', '116/74', 78, 13.2, N'Đủ điều kiện', '2026-09-03 08:15:00', N'Đủ điều kiện'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH019' AND d.MaDot = 'DOT2026-08' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);

    INSERT INTO KetQuaKham (MaDangKy, MaNhanVien, HuyetAp, NhipTim, HbLevel, KetLuan, NgayKham, GhiChu)
    SELECT d.MaDangKy, 'NV09', '120/80', 76, 14.5, N'Đủ điều kiện', '2026-09-13 08:15:00', N'Đủ điều kiện'
    FROM DangKyHien d WHERE d.MaNguoiHien = 'NH020' AND d.MaDot = 'DOT2026-09' AND NOT EXISTS (SELECT 1 FROM KetQuaKham k WHERE k.MaDangKy = d.MaDangKy);
END
GO


-- 8. KHO TÚI MÁU TIẾP NHẬN (Các chế phẩm máu: Hồng cầu, Tiểu cầu, Huyết tương đông lạnh)

MERGE INTO TuiMau AS Target
USING (VALUES
    -- Máu đã sử dụng trong các đợt đầu năm
    ('TM2026-001', NULL, 'O', '+', N'Máu toàn phần', 350, '2026-01-11', '2026-02-15', N'Đã sử dụng'),
    ('TM2026-002', NULL, 'A', '+', N'Máu toàn phần', 250, '2026-01-11', '2026-02-15', N'Đã sử dụng'),
    ('TM2026-003', NULL, 'B', '+', N'Khối hồng cầu', 450, '2026-01-12', '2026-02-23', N'Đã sử dụng'),
    ('TM2026-004', NULL, 'O', '+', N'Máu toàn phần', 350, '2026-01-12', '2026-02-16', N'Đã sử dụng'),
    ('TM2026-005', NULL, 'B', '+', N'Khối hồng cầu', 350, '2026-01-13', '2026-02-24', N'Đã sử dụng'),
    ('TM2026-006', NULL, 'AB', '-', N'Máu toàn phần', 350, '2026-01-21', '2026-02-25', N'Đã sử dụng'),
    ('TM2026-007', NULL, 'A', '-', N'Khối hồng cầu', 350, '2026-01-21', '2026-03-04', N'Đã sử dụng'),
    ('TM2026-008', NULL, 'O', '+', N'Khối hồng cầu', 450, '2026-01-22', '2026-03-05', N'Đã sử dụng'),
    ('TM2026-009', NULL, 'A', '+', N'Máu toàn phần', 350, '2026-02-26', '2026-04-02', N'Đã sử dụng'),
    ('TM2026-010', NULL, 'O', '+', N'Khối hồng cầu', 350, '2026-02-26', '2026-04-09', N'Đã sử dụng'),

    -- Máu đã hết hạn (Phản ánh thời gian thực)
    ('TM2026-011', NULL, 'O', '+', N'Máu toàn phần', 350, '2026-06-01', '2026-07-06', N'Hết hạn'),
    ('TM2026-012', NULL, 'B', '+', N'Khối hồng cầu', 350, '2026-06-15', '2026-07-27', N'Hết hạn'),
    ('TM2026-013', NULL, 'A', '+', N'Khối tiểu cầu', 250, '2026-08-10', '2026-08-15', N'Hết hạn'),
    ('TM2026-014', NULL, 'AB', '+', N'Khối tiểu cầu', 250, '2026-08-18', '2026-08-23', N'Hết hạn'),

    -- Máu đang lưu trữ còn hạn (Tháng 8 - 9/2026)
    ('TM2026-015', NULL, 'O', '-', N'Máu toàn phần', 350, '2026-08-06', '2026-09-15', N'Đang lưu trữ'),
    ('TM2026-016', NULL, 'A', '-', N'Khối hồng cầu', 350, '2026-08-11', '2026-09-22', N'Đang lưu trữ'),
    ('TM2026-017', NULL, 'O', '+', N'Máu toàn phần', 350, '2026-08-17', '2026-09-21', N'Đang lưu trữ'),
    ('TM2026-018', NULL, 'B', '+', N'Khối hồng cầu', 350, '2026-08-19', '2026-09-30', N'Đang lưu trữ'),
    ('TM2026-019', NULL, 'O', '+', N'Máu toàn phần', 250, '2026-08-21', '2026-09-25', N'Đang lưu trữ'),
    ('TM2026-020', NULL, 'A', '+', N'Khối hồng cầu', 350, '2026-08-23', '2026-10-04', N'Đang lưu trữ'),
    ('TM2026-021', NULL, 'O', '+', N'Khối hồng cầu', 450, '2026-08-25', '2026-10-06', N'Đang lưu trữ'),
    ('TM2026-022', NULL, 'A', '+', N'Máu toàn phần', 350, '2026-08-28', '2026-10-02', N'Đang lưu trữ'),
    ('TM2026-023', NULL, 'AB', '+', N'Máu toàn phần', 350, '2026-09-03', '2026-10-08', N'Đang lưu trữ'),
    ('TM2026-024', NULL, 'O', '+', N'Máu toàn phần', 350, '2026-09-13', '2026-10-18', N'Đang lưu trữ'),
    
    -- Huyết tương tươi đông lạnh (FFP - Bảo quản 1 năm)
    ('TM2026-025', NULL, 'O', '+', N'Huyết tương tươi đông lạnh', 250, '2026-05-10', '2027-05-10', N'Đang lưu trữ'),
    ('TM2026-026', NULL, 'A', '+', N'Huyết tương tươi đông lạnh', 250, '2026-06-12', '2027-06-12', N'Đang lưu trữ'),
    ('TM2026-027', NULL, 'B', '+', N'Huyết tương tươi đông lạnh', 250, '2026-07-15', '2027-07-15', N'Đang lưu trữ'),
    ('TM2026-028', NULL, 'AB', '+', N'Huyết tương tươi đông lạnh', 250, '2026-08-01', '2027-08-01', N'Đang lưu trữ'),
    ('TM2026-029', NULL, 'O', '-', N'Huyết tương tươi đông lạnh', 250, '2026-08-06', '2027-08-06', N'Đang lưu trữ'),
    ('TM2026-030', NULL, 'AB', '-', N'Huyết tương tươi đông lạnh', 250, '2026-08-20', '2027-08-20', N'Đang lưu trữ'),

    -- Khối tiểu cầu đang lưu trữ (Hạn 5 ngày)
    ('TM2026-031', NULL, 'O', '+', N'Khối tiểu cầu', 250, '2026-09-26', '2026-10-01', N'Đang lưu trữ'),
    ('TM2026-032', NULL, 'B', '+', N'Khối tiểu cầu', 250, '2026-09-27', '2026-10-02', N'Đang lưu trữ'),
    ('TM2026-033', NULL, 'A', '+', N'Khối tiểu cầu', 250, '2026-09-28', '2026-10-03', N'Đang lưu trữ'),
    ('TM2026-034', NULL, 'O', '+', N'Tủa lạnh yếu tố VIII', 150, '2026-08-15', '2027-08-15', N'Đang lưu trữ'),
    ('TM2026-035', NULL, 'B', '+', N'Tủa lạnh yếu tố VIII', 150, '2026-09-01', '2027-09-01', N'Đang lưu trữ')
) AS Source (MaTui, MaDangKy, NhomMau, RhFactor, TheLoaiMau, TheTich, NgayLay, HanSuDung, TrangThai)
ON Target.MaTui = Source.MaTui
WHEN MATCHED THEN
    UPDATE SET NhomMau = Source.NhomMau, RhFactor = Source.RhFactor, TheLoaiMau = Source.TheLoaiMau,
               TheTich = Source.TheTich, NgayLay = Source.NgayLay, HanSuDung = Source.HanSuDung, TrangThai = Source.TrangThai
WHEN NOT MATCHED THEN
    INSERT (MaTui, MaDangKy, NhomMau, RhFactor, TheLoaiMau, TheTich, NgayLay, HanSuDung, TrangThai)
    VALUES (Source.MaTui, Source.MaDangKy, Source.NhomMau, Source.RhFactor, Source.TheLoaiMau, Source.TheTich, Source.NgayLay, Source.HanSuDung, Source.TrangThai);
GO

-- Cập nhật liên kết MaDangKy cho các túi máu tương ứng
UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH001' AND d.MaDot = 'DOT2026-01'
WHERE t.MaTui = 'TM2026-001';

UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH002' AND d.MaDot = 'DOT2026-01'
WHERE t.MaTui = 'TM2026-002';

UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH003' AND d.MaDot = 'DOT2026-01'
WHERE t.MaTui = 'TM2026-003';

UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH005' AND d.MaDot = 'DOT2026-06'
WHERE t.MaTui = 'TM2026-015';

UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH006' AND d.MaDot = 'DOT2026-06'
WHERE t.MaTui = 'TM2026-016';

UPDATE t
SET t.MaDangKy = d.MaDangKy
FROM TuiMau t
JOIN DangKyHien d ON d.MaNguoiHien = 'NH010' AND d.MaDot = 'DOT2026-07'
WHERE t.MaTui = 'TM2026-017';
GO


-- 9. GIẤY CHỨNG NHẬN HIẾN MÁU TÌNH NGUYỆN

IF NOT EXISTS (SELECT 1 FROM GiayChungNhan WHERE MaNguoiHien = 'NH011' AND MaDot = 'DOT2026-01')
BEGIN
    INSERT INTO GiayChungNhan (MaNguoiHien, MaDot, NgayCap, SoLanHien, GhiChu) VALUES
    ('NH001', 'DOT2026-01', '2026-01-11', 3, N'Đã hiến máu lần thứ 3 - Trao giấy chứng nhận'),
    ('NH002', 'DOT2026-01', '2026-01-11', 1, N'Giấy chứng nhận hiến máu tình nguyện lần đầu'),
    ('NH003', 'DOT2026-01', '2026-01-12', 5, N'Đã hiến máu lần thứ 5 - Tuyên dương'),
    ('NH011', 'DOT2026-01', '2026-01-12', 4, N'Hiến máu tình nguyện tích cực'),
    ('NH016', 'DOT2026-01', '2026-01-13', 2, N'Đã hiến máu lần thứ 2'),
    ('NH022', 'DOT2026-01', '2026-01-13', 6, N'Tuyên dương người hiến máu gương mẫu'),
    ('NH029', 'DOT2026-01', '2026-01-14', 1, N'Sinh viên hiến máu lần đầu'),
    ('NH032', 'DOT2026-01', '2026-01-15', 3, N'Đã hiến máu lần thứ 3'),

    ('NH009', 'DOT2026-02', '2026-01-21', 7, N'Người hiến máu nhóm hiếm AB- tiêu biểu'),
    ('NH035', 'DOT2026-02', '2026-01-21', 4, N'Người hiến máu nhóm hiếm A-'),
    ('NH037', 'DOT2026-02', '2026-01-22', 1, N'Hiến máu tình nguyện lần đầu'),
    ('NH042', 'DOT2026-02', '2026-01-22', 8, N'Tuyên dương hiến máu lần thứ 8'),
    ('NH046', 'DOT2026-02', '2026-01-23', 10, N'Tuyên dương Giọt máu Vàng - 10 lần hiến máu'),

    ('NH012', 'DOT2026-03', '2026-02-26', 3, N'Chiến sĩ Blouse trắng tình nguyện'),
    ('NH015', 'DOT2026-03', '2026-02-26', 5, N'Tuyên dương hiến máu lần 5'),
    ('NH021', 'DOT2026-03', '2026-02-27', 2, N'Hiến máu lần 2'),
    ('NH028', 'DOT2026-03', '2026-02-27', 4, N'Hiến máu lần 4'),
    ('NH034', 'DOT2026-03', '2026-02-28', 6, N'Hiến máu lần 6'),

    ('NH005', 'DOT2026-06', '2026-08-06', 9, N'Người hiến máu nhóm hiếm O- tích cực'),
    ('NH006', 'DOT2026-06', '2026-08-11', 3, N'Người hiến máu nhóm hiếm A-'),
    ('NH031', 'DOT2026-06', '2026-08-23', 2, N'Hiến máu lần 2'),
    ('NH038', 'DOT2026-06', '2026-08-25', 4, N'Hiến máu lần 4'),
    ('NH047', 'DOT2026-06', '2026-08-28', 1, N'Hiến máu tình nguyện lần đầu'),

    ('NH010', 'DOT2026-07', '2026-08-17', 1, N'Giấy chứng nhận hiến máu lần đầu'),
    ('NH026', 'DOT2026-07', '2026-08-19', 4, N'Hiến máu lần 4'),
    ('NH033', 'DOT2026-07', '2026-08-21', 1, N'Sinh viên hiến máu lần đầu'),

    ('NH019', 'DOT2026-08', '2026-09-03', 2, N'Hiến máu lần 2 - Nghĩa tình Tây Nguyên'),
    ('NH020', 'DOT2026-09', '2026-09-13', 5, N'Tuyên dương hiến máu lần 5');
END
GO

-- Kích hoạt lại toàn bộ Trigger
ALTER TABLE DangKyHien ENABLE TRIGGER ALL;
ALTER TABLE KetQuaKham ENABLE TRIGGER ALL;
ALTER TABLE TuiMau ENABLE TRIGGER ALL;
ALTER TABLE GiayChungNhan ENABLE TRIGGER ALL;
GO

PRINT N'>>> ĐÃ NẠP THÀNH CÔNG DỮ LIỆU THỰC TẾ & ĐA DẠNG CHO HỆ THỐNG QUẢN LÝ HIẾN MÁU <<<';
