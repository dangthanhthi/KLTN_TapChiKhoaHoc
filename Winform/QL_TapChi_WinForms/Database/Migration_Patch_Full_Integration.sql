SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE QL_TapChiKhoaHoc;
GO

-- ====================================================================
-- 1. Äá»’NG Bá»˜ Cá»˜T Báº¢NG NguoiDung Vá»I BACKEND / WEB
-- ====================================================================
IF COL_LENGTH('NguoiDung', 'TenDangNhap') IS NULL
    ALTER TABLE NguoiDung ADD TenDangNhap VARCHAR(50) NULL;

IF COL_LENGTH('NguoiDung', 'HoDem') IS NULL
    ALTER TABLE NguoiDung ADD HoDem NVARCHAR(50) NULL;

IF COL_LENGTH('NguoiDung', 'Ten') IS NULL
    ALTER TABLE NguoiDung ADD Ten NVARCHAR(50) NULL;

IF COL_LENGTH('NguoiDung', 'HocHam') IS NULL
    ALTER TABLE NguoiDung ADD HocHam NVARCHAR(50) NULL;

IF COL_LENGTH('NguoiDung', 'GioiTinh') IS NULL
    ALTER TABLE NguoiDung ADD GioiTinh NVARCHAR(10) NULL;

IF COL_LENGTH('NguoiDung', 'NgonNgu') IS NULL
    ALTER TABLE NguoiDung ADD NgonNgu VARCHAR(10) NULL CONSTRAINT DF_NguoiDung_NgonNgu DEFAULT 'vi';

IF COL_LENGTH('NguoiDung', 'QuocGia') IS NULL
    ALTER TABLE NguoiDung ADD QuocGia NVARCHAR(100) NULL CONSTRAINT DF_NguoiDung_QuocGia DEFAULT N'Viá»‡t Nam';

IF COL_LENGTH('NguoiDung', 'DiaChi') IS NULL
    ALTER TABLE NguoiDung ADD DiaChi NVARCHAR(255) NULL;

IF COL_LENGTH('NguoiDung', 'SoTaiKhoan') IS NULL
    ALTER TABLE NguoiDung ADD SoTaiKhoan VARCHAR(50) NULL;

IF COL_LENGTH('NguoiDung', 'ChuTaiKhoan') IS NULL
    ALTER TABLE NguoiDung ADD ChuTaiKhoan NVARCHAR(100) NULL;

IF COL_LENGTH('NguoiDung', 'NganHang') IS NULL
    ALTER TABLE NguoiDung ADD NganHang NVARCHAR(100) NULL;
GO

-- Cáº­p nháº­t dá»¯ liá»‡u TenDangNhap, HoDem, Ten cho cĂ¡c tĂ i khoáº£n hiá»‡n cĂ³
UPDATE NguoiDung 
SET TenDangNhap = LOWER(LEFT(Email, CHARINDEX('@', Email) - 1))
WHERE TenDangNhap IS NULL AND CHARINDEX('@', Email) > 1;
GO

UPDATE NguoiDung
SET Ten = LTRIM(RTRIM(RIGHT(HoTen, CHARINDEX(' ', REVERSE(HoTen) + ' ') - 1))),
    HoDem = LTRIM(RTRIM(LEFT(HoTen, LEN(HoTen) - CHARINDEX(' ', REVERSE(HoTen) + ' ') + 1)))
WHERE (Ten IS NULL OR Ten = '') AND CHARINDEX(' ', HoTen) > 0;
GO

-- Cáº­p nháº­t máº­t kháº©u bÄƒm BCrypt chuáº©n cho cĂ¡c tĂ i khoáº£n demo (máº­t kháº©u gá»‘c '<demo-password-redacted>')
UPDATE NguoiDung 
SET MatKhau = '$2a$11$0U8xT1E0nSe89uEc/.q2g.wJTce6tjUTDl2hk4hwmMJs9l5pAjQMa'
WHERE MatKhau = '123456' OR MatKhau = '$2a$11$f56.NJot9ZLbm5vVFNz1OukMY.R3U8BSrMkxFWd08udxfkwAS7LBG';
GO

-- ====================================================================
-- 2. Táº O VIEW TÆ¯Æ NG THĂCH ThuMucBaiBao Vá»I WEB / BACKEND
-- ====================================================================
CREATE OR ALTER VIEW ThuMucBaiBao AS
SELECT 
    MaTapTin,
    TenTapTin,
    DuongDan,
    LoaiTapTin AS LoaiThuMuc,
    KichThuoc,
    SoVong,
    NgayTaiLen,
    MaBaiBao
FROM TapTinBaiBao;
GO

-- ====================================================================
-- 3. Äá»’NG Bá»˜ Dá»® LIá»†U Sá» 44 VĂ€ CĂC BĂ€I BĂO MáºªU Äá»‚ TEST
-- ====================================================================

-- 3.1. Äáº£m báº£o Sá»‘ 44 Ä‘Ă£ tá»“n táº¡i
IF NOT EXISTS (SELECT 1 FROM SoTapChi WHERE So = 44 AND Nam = 2026)
BEGIN
    INSERT INTO SoTapChi (TenSo, Tap, So, Nam, NgayPhatHanh, TrangThai)
    VALUES (N'Táº¡p chĂ­ Khoa há»c vĂ  CĂ´ng nghá»‡ - Sá»‘ 44', 15, 44, 2026, NULL, N'Äang biĂªn táº­p');
END
GO

-- 3.2. Cáº­p nháº­t BĂ i 6 vĂ o Sá»‘ 44 (Trang 01 - 14, cĂ³ mĂ£ DOI)
DECLARE @idSo44 INT;
SELECT @idSo44 = MaSoTapChi FROM SoTapChi WHERE So = 44 AND Nam = 2026;

IF EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 6)
BEGIN
    UPDATE BaiBao 
    SET MaSoTapChi = @idSo44,
        TrangBatDau = 1,
        TrangKetThuc = 14,
        MaDOI = '10.59876/jst.2026.15.44.01',
        TrangThai = N'Äang cháº¿ báº£n',
        NgayCapNhat = DATEADD(HOUR, 7, SYSUTCDATETIME())
    WHERE MaBaiBao = 6;
END
GO

-- 3.3. ThĂªm BĂ i 11 vĂ o Sá»‘ 44 (Trang 15 - 28, Sáºµn sĂ ng xuáº¥t báº£n)
DECLARE @idSo44 INT;
SELECT @idSo44 = MaSoTapChi FROM SoTapChi WHERE So = 44 AND Nam = 2026;

IF NOT EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 11)
BEGIN
    SET IDENTITY_INSERT BaiBao ON;
    INSERT INTO BaiBao (MaBaiBao, TieuDe, TieuDeTiengAnh, TomTat, TomTatTiengAnh, TuKhoa, TrangThai, MaDOI, NgayGui, NgayCapNhat, MaNguoiDung, MaChuyenNganh, MaSoTapChi, TrangBatDau, TrangKetThuc)
    VALUES (
        11,
        N'NghiĂªn cá»©u cáº¥u trĂºc váº­t liá»‡u lai Polymer dáº«n Ä‘iá»‡n cho pin Li-ion tháº¿ há»‡ má»›i',
        N'Study on Conductive Polymer Hybrid Structures for Next-Generation Li-ion Batteries',
        N'NghiĂªn cá»©u cháº¿ táº¡o mĂ ng váº­t liá»‡u lai ná»n polymer dáº«n káº¿t há»£p háº¡t nano carbon Ä‘á»ƒ tÄƒng cÆ°á»ng Ä‘á»™ dáº«n ion vĂ  Ä‘á»™ á»•n Ä‘á»‹nh cÆ¡ há»c cho Ä‘iá»‡n cá»±c pin Li-ion.',
        N'Fabricating conductive polymer nanocomposite membranes integrated with carbon nanoparticles to enhance ionic conductivity and mechanical stability.',
        N'Váº­t liá»‡u nano, Pin Li-ion, Polymer dáº«n Ä‘iá»‡n, NÄƒng lÆ°á»£ng',
        N'Sáºµn sĂ ng xuáº¥t báº£n',
        '10.59876/jst.2026.15.44.02',
        '2026-10-15',
        DATEADD(HOUR, 7, SYSUTCDATETIME()),
        3, -- VÅ© Thá»‹ F
        4, -- MĂ´i trÆ°á»ng
        @idSo44,
        15,
        28
    );
    SET IDENTITY_INSERT BaiBao OFF;
END
GO

-- 3.4. ThĂªm 4 báº£n tháº£o chÆ°a gĂ¡n sá»‘ (MaSoTapChi = NULL, tráº¡ng thĂ¡i sáºµn sĂ ng Ä‘Æ°a vĂ o sá»‘ Ä‘á»ƒ ngÆ°á»i dĂ¹ng tráº£i nghiá»‡m)
IF NOT EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 12)
BEGIN
    SET IDENTITY_INSERT BaiBao ON;
    INSERT INTO BaiBao (MaBaiBao, TieuDe, TieuDeTiengAnh, TomTat, TuKhoa, TrangThai, MaDOI, NgayGui, NgayCapNhat, MaNguoiDung, MaChuyenNganh, MaSoTapChi, TrangBatDau, TrangKetThuc)
    VALUES (
        12,
        N'XĂ¢y dá»±ng khung Ä‘Ă¡nh giĂ¡ an toĂ n thĂ´ng tin theo chuáº©n NIST cho cĂ¡c bá»‡nh viá»‡n thĂ´ng minh',
        N'Developing a NIST-Based Information Security Assessment Framework for Smart Hospitals',
        N'Äá» xuáº¥t khung kiá»ƒm soĂ¡t an ninh máº¡ng chuyĂªn biá»‡t cho háº¡ táº§ng IoT y táº¿ vĂ  dá»¯ liá»‡u bá»‡nh Ă¡n Ä‘iá»‡n tá»­ nháº±m ngÄƒn cháº·n rĂ² rá»‰ dá»¯ liá»‡u vĂ  táº¥n cĂ´ng mĂ£ Ä‘á»™c.',
        N'An toĂ n thĂ´ng tin, Bá»‡nh viá»‡n thĂ´ng minh, Chuáº©n NIST, Báº£o máº­t y táº¿',
        N'Äang cháº¿ báº£n',
        NULL,
        '2026-11-02',
        DATEADD(HOUR, 7, SYSUTCDATETIME()),
        8, -- Tráº§n VÄƒn N
        1, -- CNTT
        NULL,
        NULL,
        NULL
    );
    SET IDENTITY_INSERT BaiBao OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 13)
BEGIN
    SET IDENTITY_INSERT BaiBao ON;
    INSERT INTO BaiBao (MaBaiBao, TieuDe, TieuDeTiengAnh, TomTat, TuKhoa, TrangThai, MaDOI, NgayGui, NgayCapNhat, MaNguoiDung, MaChuyenNganh, MaSoTapChi, TrangBatDau, TrangKetThuc)
    VALUES (
        13,
        N'Thiáº¿t káº¿ bá»™ biáº¿n Ä‘á»•i Ä‘iá»‡n Ă¡p Ä‘a báº­c hiá»‡u suáº¥t cao cho há»‡ thá»‘ng Ä‘iá»‡n máº·t trá»i mĂ¡i nhĂ ',
        N'High-Efficiency Multilevel Inverter Design for Rooftop Solar PV Systems',
        N'PhĂ¡t triá»ƒn cáº¥u trĂºc liĂªn káº¿t biáº¿n táº§n Ä‘a má»©c má»›i giĂºp giáº£m Ä‘á»™ mĂ©o sĂ³ng hĂ i báº­c cao (THD < 2%) vĂ  tá»‘i Æ°u hĂ³a há»‡ sá»‘ cĂ´ng suáº¥t truyá»n táº£i.',
        N'Äiá»‡n máº·t trá»i, Biáº¿n táº§n Ä‘a má»©c, SĂ³ng hĂ i, NÄƒng lÆ°á»£ng sáº¡ch',
        N'ÄĂ£ cháº¥p nháº­n',
        NULL,
        '2026-11-05',
        DATEADD(HOUR, 7, SYSUTCDATETIME()),
        6, -- Nguyá»…n VÄƒn K
        2, -- CÆ¡ khĂ­ / CÆ¡ Ä‘iá»‡n tá»­
        NULL,
        NULL,
        NULL
    );
    SET IDENTITY_INSERT BaiBao OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 14)
BEGIN
    SET IDENTITY_INSERT BaiBao ON;
    INSERT INTO BaiBao (MaBaiBao, TieuDe, TieuDeTiengAnh, TomTat, TuKhoa, TrangThai, MaDOI, NgayGui, NgayCapNhat, MaNguoiDung, MaChuyenNganh, MaSoTapChi, TrangBatDau, TrangKetThuc)
    VALUES (
        14,
        N'MĂ´ hĂ¬nh dá»± bĂ¡o láº¡m phĂ¡t vĂ  tÄƒng trÆ°á»Ÿng kinh táº¿ Viá»‡t Nam sá»­ dá»¥ng giáº£i thuáº­t Random Forest káº¿t há»£p ARIMA',
        N'Forecasting Inflation and Economic Growth in Vietnam Using Hybrid Random Forest and ARIMA',
        N'Káº¿t há»£p phÆ°Æ¡ng phĂ¡p chuá»—i thá»i gian kinh táº¿ lÆ°á»£ng vá»›i giáº£i thuáº­t há»c mĂ¡y phĂ¢n tĂ¡n Ä‘á»ƒ nĂ¢ng cao Ä‘á»™ chĂ­nh xĂ¡c dá»± bĂ¡o chá»‰ sá»‘ giĂ¡ tiĂªu dĂ¹ng CPI.',
        N'Há»c mĂ¡y, Kinh táº¿ lÆ°á»£ng, Dá»± bĂ¡o láº¡m phĂ¡t, ARIMA, Random Forest',
        N'ÄĂ£ cháº¥p nháº­n',
        NULL,
        '2026-11-10',
        DATEADD(HOUR, 7, SYSUTCDATETIME()),
        9, -- Pháº¡m Thá»‹ Q
        3, -- Kinh táº¿
        NULL,
        NULL,
        NULL
    );
    SET IDENTITY_INSERT BaiBao OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM BaiBao WHERE MaBaiBao = 15)
BEGIN
    SET IDENTITY_INSERT BaiBao ON;
    INSERT INTO BaiBao (MaBaiBao, TieuDe, TieuDeTiengAnh, TomTat, TuKhoa, TrangThai, MaDOI, NgayGui, NgayCapNhat, MaNguoiDung, MaChuyenNganh, MaSoTapChi, TrangBatDau, TrangKetThuc)
    VALUES (
        15,
        N'ÄĂ¡nh giĂ¡ dÆ° lÆ°á»£ng khĂ¡ng sinh trong nÆ°á»›c tháº£i chÄƒn nuĂ´i vĂ  Ä‘á» xuáº¥t cĂ´ng nghá»‡ xá»­ lĂ½ báº±ng ozon hĂ³a xĂºc tĂ¡c',
        N'Evaluating Antibiotic Residues in Livestock Wastewater and Catalytic Ozonation Treatment Proposal',
        N'Kháº£o sĂ¡t hĂ m lÆ°á»£ng Ă´ nhiá»…m nhĂ³m fluoroquinolone vĂ  tetracycline táº¡i cĂ¡c trang tráº¡i táº­p trung, á»©ng dá»¥ng ozon xĂºc tĂ¡c TiO2 phĂ¢n há»§y Ä‘áº¡t 96% dÆ° lÆ°á»£ng.',
        N'Xá»­ lĂ½ nÆ°á»›c tháº£i, DÆ° lÆ°á»£ng khĂ¡ng sinh, Ozon hĂ³a xĂºc tĂ¡c, MĂ´i trÆ°á»ng',
        N'Sáºµn sĂ ng xuáº¥t báº£n',
        NULL,
        '2026-11-12',
        DATEADD(HOUR, 7, SYSUTCDATETIME()),
        5, -- Tráº§n Thá»‹ H
        4, -- MĂ´i trÆ°á»ng
        NULL,
        NULL,
        NULL
    );
    SET IDENTITY_INSERT BaiBao OFF;
END
GO

-- 3.5. Bá»• sung tá»‡p báº£n tháº£o áº©n danh trong báº£ng TapTinBaiBao
IF NOT EXISTS (SELECT 1 FROM TapTinBaiBao WHERE MaBaiBao = 6 AND LoaiTapTin = N'File áº©n danh')
BEGIN
    INSERT INTO TapTinBaiBao (TenTapTin, DuongDan, LoaiTapTin, KichThuoc, SoVong, NgayTaiLen, MaBaiBao)
    VALUES ('BanThao_IoT_Blockchain_AnDanh.docx', '/uploads/2026/10/BanThao_IoT_Blockchain_AnDanh.docx', N'File áº©n danh', 1750000, 1, '2026-10-02', 6);
END
GO

IF NOT EXISTS (SELECT 1 FROM TapTinBaiBao WHERE MaBaiBao = 11 AND LoaiTapTin = N'File áº©n danh')
BEGIN
    INSERT INTO TapTinBaiBao (TenTapTin, DuongDan, LoaiTapTin, KichThuoc, SoVong, NgayTaiLen, MaBaiBao)
    VALUES ('BanThao_Polymer_PinLiIon_AnDanh.docx', '/uploads/2026/10/BanThao_Polymer_PinLiIon_AnDanh.docx', N'File áº©n danh', 2150000, 1, '2026-10-16', 11);
END
GO

IF NOT EXISTS (SELECT 1 FROM TapTinBaiBao WHERE MaBaiBao = 12 AND LoaiTapTin = N'File áº©n danh')
BEGIN
    INSERT INTO TapTinBaiBao (TenTapTin, DuongDan, LoaiTapTin, KichThuoc, SoVong, NgayTaiLen, MaBaiBao)
    VALUES ('BanThao_NIST_BenhVienThongMinh_AnDanh.docx', '/uploads/2026/11/BanThao_NIST_BenhVienThongMinh_AnDanh.docx', N'File áº©n danh', 1980000, 1, '2026-11-03', 12);
END
GO
