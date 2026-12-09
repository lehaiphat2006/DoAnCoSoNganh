create database DoAnCoSoNganh
go
DROP TABLE IF EXISTS ThanhToan;
DROP TABLE IF EXISTS ChiTietPhieuNhap;
DROP TABLE IF EXISTS PhieuNhap;
DROP TABLE IF EXISTS ChiTietDonMua;
DROP TABLE IF EXISTS DonMua;
DROP TABLE IF EXISTS SanPham;
DROP TABLE IF EXISTS NhaCungCap;
DROP TABLE IF EXISTS DonViTinh;
DROP TABLE IF EXISTS ThuongHieu;
DROP TABLE IF EXISTS LoaiHang;
DROP TABLE IF EXISTS NguoiDung;

CREATE TABLE NguoiDung (
  MaNguoiDung tinyint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenDangNhap varchar(50) NOT NULL UNIQUE,
  MatKhauMaHoa varchar(255) NOT NULL,
  HoTen nvarchar(100) NOT NULL,
  SoDienThoai varchar(15) NULL,
  Email varchar(100) NULL,
  VaiTro nvarchar(30) NOT NULL
    CHECK (VaiTro IN (N'Quản trị viên', N'Nhân viên mua hàng', N'Nhân viên kho', N'Quản lý cửa hàng')),
  KichHoat bit NOT NULL DEFAULT 1
);

CREATE TABLE LoaiHang (
  MaLoaiHang tinyint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenLoaiHang nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE ThuongHieu (
  MaThuongHieu tinyint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenThuongHieu nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE DonViTinh (
  MaDonViTinh tinyint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenDonViTinh nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE NhaCungCap (
  MaNhaCungCap int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenNhaCungCap nvarchar(150) NOT NULL,
  DiaChi nvarchar(255) NULL,
  SoDienThoai varchar(15) NULL,
  Email varchar(100) NULL,
  NguoiLienHe nvarchar(100) NULL,
  MaSoThue varchar(20) NULL,
  DieuKhoanThanhToan nvarchar(100) NULL,
  TrangThai nvarchar(30) NOT NULL DEFAULT N'Đang hợp tác'
    CHECK (TrangThai IN (N'Đang hợp tác', N'Ngừng hợp tác'))
);

/* Ma so thue duy nhat neu co (cho phep nhieu dong NULL) */
CREATE UNIQUE INDEX UX_NhaCungCap_MaSoThue ON NhaCungCap(MaSoThue) WHERE MaSoThue IS NOT NULL;

CREATE TABLE SanPham (
  MaSanPham int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenSanPham nvarchar(200) NOT NULL,
  MoTa nvarchar(500) NULL,
  GiaNhapThamKhao decimal(18,2) NOT NULL DEFAULT 0 CHECK (GiaNhapThamKhao >= 0),
  SoLuongTon int NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
  MucTonToiThieu int NOT NULL DEFAULT 0 CHECK (MucTonToiThieu >= 0),
  TrangThai nvarchar(30) NOT NULL DEFAULT N'Đang kinh doanh'
    CHECK (TrangThai IN (N'Đang kinh doanh', N'Ngừng kinh doanh')),
  MaLoaiHang tinyint NOT NULL REFERENCES LoaiHang(MaLoaiHang),
  MaThuongHieu tinyint NOT NULL REFERENCES ThuongHieu(MaThuongHieu),
  MaDonViTinh tinyint NOT NULL REFERENCES DonViTinh(MaDonViTinh)
);

CREATE TABLE DonMua (
  MaDonMua int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  NgayLap date NOT NULL,
  NgayDuKienGiao date NULL,
  TrangThai nvarchar(30) NOT NULL DEFAULT N'Nháp'
    CHECK (TrangThai IN (N'Nháp', N'Chờ duyệt', N'Đã duyệt', N'Đang nhận hàng', N'Hoàn tất', N'Đã hủy')),
  TongTien decimal(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
  MaNhaCungCap int NOT NULL REFERENCES NhaCungCap(MaNhaCungCap),
  MaNguoiLap tinyint NOT NULL REFERENCES NguoiDung(MaNguoiDung),
  CHECK (NgayDuKienGiao IS NULL OR NgayDuKienGiao >= NgayLap)
);

CREATE TABLE ChiTietDonMua (
  MaChiTietDonMua int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  SoLuongDat int NOT NULL CHECK (SoLuongDat > 0),
  DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
  ThanhTien decimal(18,2) NOT NULL,
  SoLuongDaNhan int NOT NULL DEFAULT 0,
  MaDonMua int NOT NULL REFERENCES DonMua(MaDonMua),
  MaSanPham int NOT NULL REFERENCES SanPham(MaSanPham),
  CONSTRAINT UQ_ChiTietDonMua UNIQUE (MaDonMua, MaSanPham),
  CHECK (SoLuongDaNhan >= 0 AND SoLuongDaNhan <= SoLuongDat)
);

CREATE TABLE PhieuNhap (
  MaPhieuNhap int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  NgayNhan date NOT NULL,
  TrangThai nvarchar(30) NOT NULL DEFAULT N'Nháp'
    CHECK (TrangThai IN (N'Nháp', N'Đã xác nhận', N'Đã hủy')),
  MaDonMua int NOT NULL REFERENCES DonMua(MaDonMua),
  MaNguoiNhan tinyint NOT NULL REFERENCES NguoiDung(MaNguoiDung)
);

CREATE TABLE ChiTietPhieuNhap (
  MaChiTietPhieuNhap int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  SoLuongNhan int NOT NULL CHECK (SoLuongNhan > 0),
  MaPhieuNhap int NOT NULL REFERENCES PhieuNhap(MaPhieuNhap),
  MaChiTietDonMua int NOT NULL REFERENCES ChiTietDonMua(MaChiTietDonMua),
  CONSTRAINT UQ_ChiTietPhieuNhap UNIQUE (MaPhieuNhap, MaChiTietDonMua)
);

CREATE TABLE ThanhToan (
  MaThanhToan int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  NgayTra date NOT NULL,
  SoTien decimal(18,2) NOT NULL CHECK (SoTien > 0),
  HinhThuc nvarchar(30) NOT NULL CHECK (HinhThuc IN (N'Tiền mặt', N'Chuyển khoản')),
  GhiChu nvarchar(255) NULL,
  MaDonMua int NOT NULL REFERENCES DonMua(MaDonMua),
  MaNguoiGhi tinyint NOT NULL REFERENCES NguoiDung(MaNguoiDung)
);

/* ---------- Du lieu mau ---------- */
INSERT INTO LoaiHang(TenLoaiHang) VALUES
 (N'CPU'),(N'Bo mạch chủ'),(N'RAM'),(N'Ổ cứng SSD'),(N'Ổ cứng HDD'),(N'Card đồ họa'),
 (N'Nguồn máy tính'),(N'Vỏ case'),(N'Màn hình'),(N'Bàn phím'),(N'Chuột');

INSERT INTO ThuongHieu(TenThuongHieu) VALUES
 (N'Intel'),(N'AMD'),(N'ASUS'),(N'MSI'),(N'Gigabyte'),(N'Kingston'),
 (N'Samsung'),(N'Corsair'),(N'Logitech'),(N'Dell');

INSERT INTO DonViTinh(TenDonViTinh) VALUES (N'Cái'),(N'Chiếc'),(N'Bộ'),(N'Hộp');

/* Nha cung cap mau */
INSERT INTO NhaCungCap(TenNhaCungCap, DiaChi, SoDienThoai, Email, NguoiLienHe, MaSoThue, DieuKhoanThanhToan) VALUES
 (N'Công ty TNHH Phân phối Linh kiện Á Châu', N'Quận 1, TP.HCM', '0281234567', 'achau@example.com', N'Nguyễn Văn An', '0301234567', N'Trả sau 30 ngày'),
 (N'Công ty CP Công nghệ Bắc Nam', N'Quận Cầu Giấy, Hà Nội', '0241234567', 'bacnam@example.com', N'Trần Thị Bình', '0101234567', N'Trả sau 15 ngày'),
 (N'Cửa hàng Linh kiện Miền Trung', N'Nha Trang, Khánh Hòa', '0258123456', 'mientrung@example.com', N'Lê Văn Cường', NULL, N'Thanh toán ngay');

/* San pham mau  */
INSERT INTO SanPham(TenSanPham, MoTa, GiaNhapThamKhao, SoLuongTon, MucTonToiThieu, MaLoaiHang, MaThuongHieu, MaDonViTinh)
SELECT N'CPU Intel Core i5 (mẫu)', N'Bộ vi xử lý để bàn', 4500000, 10, 3,
  (SELECT MaLoaiHang FROM LoaiHang WHERE TenLoaiHang=N'CPU'),
  (SELECT MaThuongHieu FROM ThuongHieu WHERE TenThuongHieu=N'Intel'),
  (SELECT MaDonViTinh FROM DonViTinh WHERE TenDonViTinh=N'Cái');

INSERT INTO SanPham(TenSanPham, MoTa, GiaNhapThamKhao, SoLuongTon, MucTonToiThieu, MaLoaiHang, MaThuongHieu, MaDonViTinh)
SELECT N'RAM Kingston 8GB DDR4 (mẫu)', N'Bộ nhớ trong 8GB', 650000, 25, 10,
  (SELECT MaLoaiHang FROM LoaiHang WHERE TenLoaiHang=N'RAM'),
  (SELECT MaThuongHieu FROM ThuongHieu WHERE TenThuongHieu=N'Kingston'),
  (SELECT MaDonViTinh FROM DonViTinh WHERE TenDonViTinh=N'Chiếc');

INSERT INTO SanPham(TenSanPham, MoTa, GiaNhapThamKhao, SoLuongTon, MucTonToiThieu, MaLoaiHang, MaThuongHieu, MaDonViTinh)
SELECT N'SSD Samsung 500GB (mẫu)', N'Ổ cứng thể rắn 500GB', 1200000, 15, 5,
  (SELECT MaLoaiHang FROM LoaiHang WHERE TenLoaiHang=N'Ổ cứng SSD'),
  (SELECT MaThuongHieu FROM ThuongHieu WHERE TenThuongHieu=N'Samsung'),
  (SELECT MaDonViTinh FROM DonViTinh WHERE TenDonViTinh=N'Chiếc');

INSERT INTO SanPham(TenSanPham, MoTa, GiaNhapThamKhao, SoLuongTon, MucTonToiThieu, MaLoaiHang, MaThuongHieu, MaDonViTinh)
SELECT N'Chuột Logitech không dây (mẫu)', N'Chuột văn phòng', 250000, 40, 15,
  (SELECT MaLoaiHang FROM LoaiHang WHERE TenLoaiHang=N'Chuột'),
  (SELECT MaThuongHieu FROM ThuongHieu WHERE TenThuongHieu=N'Logitech'),
  (SELECT MaDonViTinh FROM DonViTinh WHERE TenDonViTinh=N'Cái');


 /* ---------- Tai khoan mau  ---------- */
IF NOT EXISTS (SELECT 1 FROM NguoiDung)
BEGIN
INSERT INTO NguoiDung(MaNguoiDung,TenDangNhap, MatKhauMaHoa, HoTen, VaiTro, KichHoat) VALUES (1,'admin', '100000.yXuFY4EKniM6/w/g4eUjZQ==.KYOzgs9TWQbZP+S3TPoCbhPPvfkvT6/aZvIMnUgB8Eg=', N'Quản trị viên', N'Quản trị viên', 1);
INSERT INTO NguoiDung(MaNguoiDung,TenDangNhap, MatKhauMaHoa, HoTen, VaiTro, KichHoat) VALUES (2,'muahang', '100000.AsqhbmKxqVFdTWXnIXC6aQ==.wN2gRZANckYX+4tYuP3zz8WbGVyo37DJ+UGn0hOms/s=', N'Nguyễn Văn Mua', N'Nhân viên mua hàng', 1);
INSERT INTO NguoiDung(MaNguoiDung,TenDangNhap, MatKhauMaHoa, HoTen, VaiTro, KichHoat) VALUES (3,'kho', '100000.LfIAH3K3tIan+Hwo8/5Y6Q==.3DaVjdMSR3vi58GHeo+vtqkilXMOCwqhCv7L2a80Py8=', N'Trần Thị Kho', N'Nhân viên kho', 1);
INSERT INTO NguoiDung(MaNguoiDung,TenDangNhap, MatKhauMaHoa, HoTen, VaiTro, KichHoat) VALUES (4,'quanly', '100000.S34SYCeBvj54UHiSqsv5/A==.PkEU4sh8aeU5W9JaZ7I3xqy5QmI3ci8pOrpYqcZZG48=', N'Lê Văn Quản', N'Quản lý cửa hàng', 1);
END
GO
SELECT MaNguoiDung, TenDangNhap, HoTen, VaiTro, KichHoat FROM NguoiDung;

-- B1. Xem co du lieu cu bi trung hoac thieu khong (phai xu ly truoc khi tao index)
SELECT Email, COUNT(*) AS SoLan FROM NguoiDung WHERE Email IS NOT NULL GROUP BY Email HAVING COUNT(*) > 1;
SELECT SoDienThoai, COUNT(*) AS SoLan FROM NguoiDung WHERE SoDienThoai IS NOT NULL GROUP BY SoDienThoai HAVING COUNT(*) > 1;
SELECT MaNguoiDung, TenDangNhap, Email, SoDienThoai FROM NguoiDung WHERE Email IS NULL OR SoDienThoai IS NULL;

-- B2. Bo sung email / so dien thoai cho tai khoan cu (sua gia tri cho dung nguoi that), vi du:
-- UPDATE NguoiDung SET Email = N'admin@gmail.com', SoDienThoai = N'0900000001' WHERE TenDangNhap = N'admin';

-- B2b. Sau khi MOI tai khoan da co email va so dien thoai, bat buoc khong duoc de trong (khop bao cao)
 ALTER TABLE NguoiDung ALTER COLUMN Email varchar(100) NOT NULL;
 ALTER TABLE NguoiDung ALTER COLUMN SoDienThoai varchar(15) NOT NULL;

-- B3. Moi email / so dien thoai chi thuoc ve mot tai khoan
CREATE UNIQUE INDEX UX_NguoiDung_Email ON NguoiDung(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_NguoiDung_SoDienThoai ON NguoiDung(SoDienThoai) WHERE SoDienThoai IS NOT NULL;

-- B4. Rang buoc dinh dang so dien thoai o CSDL (10 chu so, bat dau bang 0)
ALTER TABLE NguoiDung WITH NOCHECK ADD CONSTRAINT CK_NguoiDung_SoDienThoai
  CHECK (SoDienThoai IS NULL OR (LEN(SoDienThoai) = 10 AND SoDienThoai NOT LIKE '%[^0-9]%' AND SoDienThoai LIKE '0%'));