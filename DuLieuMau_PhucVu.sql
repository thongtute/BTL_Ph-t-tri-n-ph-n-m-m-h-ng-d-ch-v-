-- Dữ liệu mẫu để thử phần Phục vụ và Bếp. Chạy lại nhiều lần không bị trùng.
USE QuanLyNhaHangHaiSan;
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

-- Khu vực, bàn
IF NOT EXISTS (SELECT 1 FROM KhuVuc WHERE TenKV = N'Tầng 1')
    INSERT INTO KhuVuc (TenKV, ThuTu) VALUES (N'Tầng 1', 1);
DECLARE @kv INT = (SELECT MaKV FROM KhuVuc WHERE TenKV = N'Tầng 1');
INSERT INTO Ban (MaKV, TenBan, SoCho)
SELECT @kv, v.TenBan, v.SoCho
FROM (VALUES (N'B01', 4), (N'B02', 4), (N'B03', 6), (N'B04', 8)) v(TenBan, SoCho)
WHERE NOT EXISTS (SELECT 1 FROM Ban b WHERE b.TenBan = v.TenBan);

-- Nhóm món
INSERT INTO NhomMon (TenNhom, ThuTu)
SELECT v.TenNhom, v.ThuTu
FROM (VALUES (N'Hải sản', 1), (N'Đồ uống', 2)) v(TenNhom, ThuTu)
WHERE NOT EXISTS (SELECT 1 FROM NhomMon n WHERE n.TenNhom = v.TenNhom);
DECLARE @haiSan INT = (SELECT MaNhom FROM NhomMon WHERE TenNhom = N'Hải sản');
DECLARE @doUong INT = (SELECT MaNhom FROM NhomMon WHERE TenNhom = N'Đồ uống');

-- Mặt hàng trong kho (tồn sẵn để gọi món được)
IF NOT EXISTS (SELECT 1 FROM MatHang WHERE TenMatHang = N'Tôm hùm')
    INSERT INTO MatHang (TenMatHang, LoaiMatHang, DonViKho, DemTheoCon, TonSo, TonSoCon, TonToiThieu)
    VALUES (N'Tôm hùm', N'Hải sản sống', N'kg', 1, 50, 60, 2);
IF NOT EXISTS (SELECT 1 FROM MatHang WHERE TenMatHang = N'Bia Sài Gòn')
    INSERT INTO MatHang (TenMatHang, LoaiMatHang, DonViKho, TonSo, TonToiThieu)
    VALUES (N'Bia Sài Gòn', N'Đồ uống', N'lon', 200, 10);
DECLARE @tom INT = (SELECT MaMatHang FROM MatHang WHERE TenMatHang = N'Tôm hùm');
DECLARE @bia INT = (SELECT MaMatHang FROM MatHang WHERE TenMatHang = N'Bia Sài Gòn');

-- Món: theo cân, giá cố định qua bếp, giá cố định không qua bếp
IF NOT EXISTS (SELECT 1 FROM Mon WHERE TenMon = N'Tôm hùm bông')
    INSERT INTO Mon (MaNhom, TenMon, KieuGia, MaMatHang) VALUES (@haiSan, N'Tôm hùm bông', N'Theo cân', @tom);
IF NOT EXISTS (SELECT 1 FROM Mon WHERE TenMon = N'Cơm rang hải sản')
    INSERT INTO Mon (MaNhom, TenMon, KieuGia, Gia) VALUES (@haiSan, N'Cơm rang hải sản', N'Cố định', 60000);
IF NOT EXISTS (SELECT 1 FROM Mon WHERE TenMon = N'Bia Sài Gòn')
    INSERT INTO Mon (MaNhom, TenMon, KieuGia, Gia, KhongQuaBep) VALUES (@doUong, N'Bia Sài Gòn', N'Cố định', 20000, 1);
DECLARE @monTom INT = (SELECT MaMon FROM Mon WHERE TenMon = N'Tôm hùm bông');
DECLARE @monBia INT = (SELECT MaMon FROM Mon WHERE TenMon = N'Bia Sài Gòn');

IF NOT EXISTS (SELECT 1 FROM CongThucMon WHERE MaMon = @monBia)
    INSERT INTO CongThucMon (MaMon, MaMatHang, LuongDungMotPhan) VALUES (@monBia, @bia, 1);

-- Giá thời giá hôm nay
IF NOT EXISTS (SELECT 1 FROM GiaThoiGia WHERE MaMon = @monTom AND Ngay = CAST(GETDATE() AS DATE))
    INSERT INTO GiaThoiGia (MaMon, Ngay, GiaKg, MaNV)
    VALUES (@monTom, CAST(GETDATE() AS DATE), 1000000, (SELECT MIN(MaNV) FROM NhanVien));

-- Cách chế biến của món theo cân
IF NOT EXISTS (SELECT 1 FROM NhomTuyChon WHERE MaMon = @monTom)
BEGIN
    INSERT INTO NhomTuyChon (MaMon, TenNhom, LoaiNhom, SoChonToiThieu, SoChonToiDa)
    VALUES (@monTom, N'Cách chế biến', N'Cách chế biến', 1, 1);
    DECLARE @nhom INT = SCOPE_IDENTITY();
    INSERT INTO TuyChon (MaNhomTC, TenTuyChon, LaMacDinh) VALUES (@nhom, N'Hấp', 1), (@nhom, N'Nướng', 0);
END

SELECT MaMon, TenMon, KieuGia, Gia FROM Mon ORDER BY MaMon;
SELECT MaBan, TenBan, TrangThai FROM Ban ORDER BY MaBan;
