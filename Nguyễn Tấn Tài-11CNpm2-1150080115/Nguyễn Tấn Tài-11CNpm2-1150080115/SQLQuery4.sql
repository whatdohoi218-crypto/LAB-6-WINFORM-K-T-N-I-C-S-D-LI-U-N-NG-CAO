-- Tạo bảng Nhà Xuất Bản
CREATE TABLE NhaXuatBan (
    MaXB CHAR(10) PRIMARY KEY,
    TenXB NVARCHAR(100),
    DiaChi NVARCHAR(200)
);
GO

-- Thêm dữ liệu mẫu
INSERT INTO NhaXuatBan (MaXB, TenXB, DiaChi)
VALUES
('001', N'NXB Giáo Dục', N'Hà Nội'),
('002', N'NXB Trẻ', N'TP. Hồ Chí Minh'),
('003', N'NXB Khoa Học', N'Đà Nẵng');
GO
