-- Tạo bảng NhaXuatBan
CREATE TABLE NhaXuatBan (
  MaXB CHAR(10) PRIMARY KEY,
  TenXB NVARCHAR(100),
  DiaChi NVARCHAR(500)
);

-- Tạo bảng Sach
CREATE TABLE Sach (
  MaSach CHAR(10) PRIMARY KEY,
  TenSach NVARCHAR(300),
  XB CHAR(10), -- Ma NhaXuatBan
  TenTacGia NVARCHAR(100),
  NamXuatBan DATETIME,
  GhiChu NVARCHAR(500),
  CONSTRAINT FK_Sach_NXB FOREIGN KEY (XB) REFERENCES NhaXuatBan(MaXB)
);

-- Dữ liệu mẫu cho NhaXuatBan
INSERT INTO NhaXuatBan (MaXB, TenXB, DiaChi) VALUES
('001', N'Viện X-men', N'Quang Trung, Hà Nội'),
('002', N'Khoa học xã hội', N'Trần Phú, Hà Nội'),
('003', N'Viện văn hóa thể thao', N'Hai Bà Trưng, Hà Nội');

-- Dữ liệu mẫu cho Sach
INSERT INTO Sach (MaSach, TenSach, XB, TenTacGia, NamXuatBan, GhiChu) VALUES
('1', N'Lập trình C', '001', N'Nguyễn Lưu', '2022-01-01', N'Không'),
('2', N'Lập trình ASP.NET core', '002', N'Trọng Khải', '2019-01-01', N'Không'),
('3', N'Lập trình Scratch', '002', N'Bá Trọng', '2022-01-01', N'Không');
