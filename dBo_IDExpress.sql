SET DATEFORMAT DMY
GO

CREATE DATABASE ID_Express
GO

USE ID_Express
GO

SELECT * FROM HomePage
--1) HomePage
-- 1.1) Thông tin liên hệ
--2) GioiThieu
-- 2.1) 
--3) DichVu
-- 3.1) 
--4) LienHe
-- 4.1) 
--5) TaiKhoan
-- 5.1) 

--========================HOMEPAGE========================
CREATE TABLE HomePage
(
ID INT IDENTITY PRIMARY KEY,
TieuDe NVARCHAR(255) NOT NULL,
MoTa NVARCHAR(MAX) NOT NULL,
)
GO
INSERT INTO HomePage(TieuDe,MoTa) VALUES
(N'',N''),
(N'',N'');
GO

CREATE TABLE CanNangTinhCuoc
(
ID INT IDENTITY PRIMARY KEY,
CanNang INT NOT NULL,
ChieuDai INT NOT NULL,
ChieuRong INT NOT NULL,
ChieuCao INT NOT NULL,
TheTich FLOAT NOT NULL,
ThanhTien INT NOT NULL,
HangVC NVARCHAR(50) NOT NULL,
GiaCuoc INT NOT NULL,
)
GO

CREATE TABLE ThongTinLienLac
(
ID INT IDENTITY PRIMARY KEY,
Ten NVARCHAR (100) NOT NULL,
Gmail NVARCHAR(50) NOT NULL,
SDT NVARCHAR(13) NOT NULL,
DiaChi NVARCHAR(255) NOT NULL,
)
GO
INSERT INTO ThongTinLienLac(Ten,Gmail,SDT,DiaChi) VALUES
(N'',N'',N''),
(N'',N'',N'');
GO
--========================//HOMEPAGE========================

--========================THONGTINDANHGIA========================
CREATE TABLE ThongTinDanhGia
(
ID INT IDENTITY PRIMARY KEY,
Ten NVARCHAR(50) NOT NULL,
Avatar NVARCHAR(50) NOT NULL,
ChucDanh NVARCHAR(13) NOT NULL,
NoiDung NVARCHAR(255) NOT NULL,
)
GO
INSERT INTO ThongTinDanhGia(Ten,Avatar,ChucDanh,NoiDung) VALUES
(N'',N'',N'',N''),
(N'',N'',N'',N'');
GO
--========================//THONGTINDANHGIA========================

--========================GIOITHIEU========================
CREATE TABLE GioiThieu
(
ID INT IDENTITY PRIMARY KEY,
TieuDe NVARCHAR(255) NOT NULL,
MoTa NVARCHAR(MAX) NOT NULL,
)
GO
INSERT INTO HomePage(TieuDe,MoTa) VALUES
(N'',N''),
(N'',N'');
GO
--========================//GIOITHIEU========================

--========================DICHVU========================
CREATE TABLE DichVu
(
MaDichVu VARCHAR(20) PRIMARY KEY NOT NULL,
TenDichVu NVARCHAR(255) NOT NULL
)
GO


--========================//DICHVU========================