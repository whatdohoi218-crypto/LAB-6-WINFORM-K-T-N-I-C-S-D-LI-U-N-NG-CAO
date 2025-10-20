-- ===================================
-- 1️⃣ HIỂN THỊ DANH SÁCH NHÀ XUẤT BẢN
-- ===================================
CREATE PROCEDURE hienThiXB
AS
BEGIN
    SELECT MaXB, TenXB, DiaChi
    FROM NhaXuatBan;
END
GO

-- ===================================
-- 2️⃣ HIỂN THỊ CHI TIẾT MỘT NHÀ XUẤT BẢN
-- ===================================
CREATE PROCEDURE hienThiChiTietXB
    @maXB CHAR(10)
AS
BEGIN
    SELECT MaXB, TenXB, DiaChi
    FROM NhaXuatBan
    WHERE MaXB = @maXB;
END
GO

-- ===================================
-- 3️⃣ THÊM DỮ LIỆU
-- ===================================
CREATE PROCEDURE ThemDuLieu
    @maXB CHAR(10),
    @tenXB NVARCHAR(100),
    @diaChi NVARCHAR(200)
AS
BEGIN
    INSERT INTO NhaXuatBan (MaXB, TenXB, DiaChi)
    VALUES (@maXB, @tenXB, @diaChi);
END
GO

-- ===================================
-- 4️⃣ SỬA DỮ LIỆU
-- ===================================
CREATE PROCEDURE SuaDuLieu
    @maXB CHAR(10),
    @tenXB NVARCHAR(100),
    @diaChi NVARCHAR(200)
AS
BEGIN
    UPDATE NhaXuatBan
    SET TenXB = @tenXB, DiaChi = @diaChi
    WHERE MaXB = @maXB;
END
GO

-- ===================================
-- 5️⃣ XÓA DỮ LIỆU
-- ===================================
CREATE PROCEDURE XoaDuLieu
    @maXB CHAR(10)
AS
BEGIN
    DELETE FROM NhaXuatBan
    WHERE MaXB = @maXB;
END
GO
