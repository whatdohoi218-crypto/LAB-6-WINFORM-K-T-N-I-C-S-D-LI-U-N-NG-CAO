-- Hiển thị danh sách Nhà Xuất Bản
CREATE PROCEDURE hienThiXB
AS
BEGIN
  SELECT MaXB, TenXB, DiaChi FROM NhaXuatBan;
END;
GO

-- Hiển thị chi tiết theo mã
CREATE PROCEDURE hienThiChiTietXB
  @maXB CHAR(10)
AS
BEGIN
  SELECT MaXB, TenXB, DiaChi FROM NhaXuatBan WHERE MaXB = @maXB;
END;
GO

-- Thêm dữ liệu
CREATE PROCEDURE ThemDuLieu
  @maXB CHAR(10),
  @tenXB NVARCHAR(100),
  @diaChi NVARCHAR(500)
AS
BEGIN
  INSERT INTO NhaXuatBan (MaXB, TenXB, DiaChi)
  VALUES (@maXB, @tenXB, @diaChi);
END;
GO

-- Sửa dữ liệu
CREATE PROCEDURE SuaDuLieu
  @maXB CHAR(10),
  @tenXB NVARCHAR(100),
  @diaChi NVARCHAR(500)
AS
BEGIN
  UPDATE NhaXuatBan
  SET TenXB = @tenXB, DiaChi = @diaChi
  WHERE MaXB = @maXB;
END;
GO

-- Xóa dữ liệu
CREATE PROCEDURE XoaDuLieu
  @maXB CHAR(10)
AS
BEGIN
  DELETE FROM NhaXuatBan WHERE MaXB = @maXB;
END;
GO