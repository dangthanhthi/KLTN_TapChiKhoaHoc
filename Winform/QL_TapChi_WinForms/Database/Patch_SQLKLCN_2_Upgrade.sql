SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE QL_TapChiKhoaHoc;
GO

-- 1. Bảng NguoiDung_ChuyenMon
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NguoiDung_ChuyenMon')
BEGIN
    CREATE TABLE NguoiDung_ChuyenMon (
        MaNguoiDung INT NOT NULL,
        MaChuyenNganh INT NOT NULL,
        LaChuyenMonChinh BIT NOT NULL DEFAULT 1,
        GhiChu NVARCHAR(255) NULL,
        NgayDangKy DATETIME NOT NULL DEFAULT DATEADD(HOUR, 7, SYSUTCDATETIME()),
        PRIMARY KEY (MaNguoiDung, MaChuyenNganh),
        CONSTRAINT FK_NguoiDung_ChuyenMon_NguoiDung FOREIGN KEY (MaNguoiDung) 
            REFERENCES NguoiDung(MaNguoiDung) ON DELETE CASCADE,
        CONSTRAINT FK_NguoiDung_ChuyenMon_ChuyenNganh FOREIGN KEY (MaChuyenNganh) 
            REFERENCES ChuyenNganh(MaChuyenNganh) ON DELETE CASCADE
    );
END
GO

-- Nạp chuyên môn mẫu cho Người dùng
IF NOT EXISTS (SELECT 1 FROM NguoiDung_ChuyenMon WHERE MaNguoiDung = 1 AND MaChuyenNganh = 1)
BEGIN
    INSERT INTO NguoiDung_ChuyenMon (MaNguoiDung, MaChuyenNganh, LaChuyenMonChinh, GhiChu) VALUES
    (1, 1, 1, N'Trí tuệ nhân tạo & Khai phá dữ liệu'),
    (1, 2, 0, N'Hệ thống điều khiển tự động'),
    (2, 1, 1, N'Khoa học máy tính & Mạng máy tính'),
    (3, 1, 1, N'Xử lý ngôn ngữ tự nhiên & Học sâu'),
    (4, 1, 1, N'Thị giác máy tính & Robot tự hành'),
    (4, 2, 0, N'Hệ thống Cơ điện tử thông minh'),
    (5, 3, 1, N'Khoa học môi trường & Xử lý chất thải'),
    (5, 5, 0, N'Hợp chất sinh học & Công nghệ sau thu hoạch'),
    (6, 2, 1, N'Gia công chính xác & Tối ưu hóa cơ khí'),
    (7, 2, 1, N'Cánh tay robot công nghiệp & Điều khiển thích nghi'),
    (8, 1, 1, N'Học sâu & Tăng cường dữ liệu văn bản'),
    (9, 4, 1, N'Kinh tế số & Quản trị chuỗi cung ứng'),
    (10, 1, 1, N'Bảo mật Blockchain & Mạng cảm biến IoT'),
    (10, 5, 0, N'Bảo quản nông sản & Màng bao sinh học');
END
GO

-- 2. Bảng PhanBienDeXuat
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PhanBienDeXuat')
BEGIN
    CREATE TABLE PhanBienDeXuat (
        MaDeXuat INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(150) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        DonVi NVARCHAR(255) NULL,
        LinhVuc NVARCHAR(255) NULL,
        LaChuyenGiaHeThong BIT NOT NULL DEFAULT 0,
        MaBaiBao INT NOT NULL,
        MaNguoiDung INT NULL,
        NgayTao DATETIME NOT NULL DEFAULT DATEADD(HOUR, 7, SYSUTCDATETIME()),
        CONSTRAINT FK_PhanBienDeXuat_BaiBao FOREIGN KEY (MaBaiBao) 
            REFERENCES BaiBao(MaBaiBao) ON DELETE CASCADE,
        CONSTRAINT FK_PhanBienDeXuat_NguoiDung FOREIGN KEY (MaNguoiDung) 
            REFERENCES NguoiDung(MaNguoiDung) ON DELETE SET NULL
    );
END
GO

-- 3. Tạo VIEW ThuMucBaiBao chuẩn cho Backend / Web
CREATE OR ALTER VIEW ThuMucBaiBao AS
SELECT 
    MaTapTin AS MaThuMuc,
    TenTapTin AS TenThuMuc,
    DuongDan,
    LoaiTapTin AS LoaiThuMuc,
    KichThuoc,
    SoVong,
    NgayTaiLen,
    MaBaiBao
FROM TapTinBaiBao;
GO

-- 4. Triggers từ SQLKLCN (2)
CREATE OR ALTER TRIGGER TRG_BaiBao_NgayCapNhat
ON BaiBao
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE BaiBao
    SET NgayCapNhat = DATEADD(HOUR, 7, SYSUTCDATETIME())
    FROM BaiBao b
    INNER JOIN inserted i ON b.MaBaiBao = i.MaBaiBao;
END;
GO

CREATE OR ALTER TRIGGER TRG_BaiBao_KiemTraChuyenMonTacGia
ON BaiBao
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        LEFT JOIN NguoiDung_ChuyenMon cm 
            ON i.MaNguoiDung = cm.MaNguoiDung 
            AND i.MaChuyenNganh = cm.MaChuyenNganh
        WHERE cm.MaChuyenNganh IS NULL
    )
    BEGIN
        RAISERROR (N'LỖI NGHIỆP VỤ: Bài báo người đó viết phải liên quan đến chuyên môn của họ! Tác giả chưa đăng ký chuyên ngành này trong danh mục chuyên môn.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

CREATE OR ALTER TRIGGER TRG_PhanCongPhanBien_KiemTraChuyenMon
ON PhanCongPhanBien
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Chống xung đột lợi ích: Tác giả chính không được tự phản biện bài của mình
    IF EXISTS (
        SELECT 1
        FROM inserted pc
        INNER JOIN BaiBao bb ON pc.MaBaiBao = bb.MaBaiBao
        WHERE pc.MaNguoiDung = bb.MaNguoiDung
    )
    BEGIN
        RAISERROR (N'LỖI XUNG ĐỘT LỢI ÍCH: Tác giả chính của bài báo không được phép làm chuyên gia phản biện cho chính bài báo của mình!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- 2. Chống xung đột lợi ích: Đồng tác giả không được làm chuyên gia phản biện
    IF EXISTS (
        SELECT 1
        FROM inserted pc
        INNER JOIN DongTacGia dtg ON pc.MaBaiBao = dtg.MaBaiBao 
        INNER JOIN NguoiDung nd ON pc.MaNguoiDung = nd.MaNguoiDung
        WHERE (dtg.MaNguoiDung IS NOT NULL AND pc.MaNguoiDung = dtg.MaNguoiDung)
           OR (dtg.Email IS NOT NULL AND LOWER(LTRIM(RTRIM(dtg.Email))) = LOWER(LTRIM(RTRIM(nd.Email))))
    )
    BEGIN
        RAISERROR (N'LỖI XUNG ĐỘT LỢI ÍCH: Đồng tác giả của bài báo không được phép làm chuyên gia phản biện cho bài báo này (trùng tài khoản hoặc trùng email)!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- 3. Ràng buộc chuyên môn: Gửi mời chuyên gia phản biện phải phù hợp với chuyên môn của họ
    IF EXISTS (
        SELECT 1
        FROM inserted pc
        INNER JOIN BaiBao bb ON pc.MaBaiBao = bb.MaBaiBao
        LEFT JOIN NguoiDung_ChuyenMon cm 
            ON pc.MaNguoiDung = cm.MaNguoiDung 
            AND bb.MaChuyenNganh = cm.MaChuyenNganh
        WHERE cm.MaChuyenNganh IS NULL
    )
    BEGIN
        RAISERROR (N'LỖI NGHIỆP VỤ: Gửi mời chuyên gia phản biện phải phù hợp với chuyên môn của họ! Chuyên gia này chưa đăng ký chuyên môn thuộc chuyên ngành của bài báo.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

-- 5. Stored Procedures từ SQLKLCN (2)
CREATE OR ALTER PROCEDURE sp_DongBoDongTacGia_TheoEmail
    @MaNguoiDung INT,
    @SoBaiDaLienKet INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @EmailUser VARCHAR(150);

    SELECT @EmailUser = Email FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung;

    IF @EmailUser IS NULL
    BEGIN
        RAISERROR (N'LỖI NGHIỆP VỤ: Không tìm thấy tài khoản người dùng với mã cung cấp.', 16, 1);
        RETURN;
    END;

    UPDATE DongTacGia
    SET MaNguoiDung = @MaNguoiDung
    WHERE LOWER(LTRIM(RTRIM(Email))) = LOWER(LTRIM(RTRIM(@EmailUser)))
      AND MaNguoiDung IS NULL;

    SET @SoBaiDaLienKet = @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE sp_KiemTraDongTacGiaChuaLienKet
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @EmailUser VARCHAR(150);

    SELECT @EmailUser = Email FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung;

    SELECT 
        dtg.MaDongTacGia,
        dtg.MaBaiBao,
        bb.TieuDe AS TieuDeBaiBao,
        cn.TenChuyenNganh,
        dtg.HoTen AS HoTenSnapshot,
        dtg.DonVi AS DonViSnapshot,
        dtg.LaTacGiaLienHe,
        dtg.ThuTu,
        bb.NgayGui,
        bb.TrangThai AS TrangThaiBaiBao
    FROM DongTacGia dtg
    INNER JOIN BaiBao bb ON dtg.MaBaiBao = bb.MaBaiBao
    INNER JOIN ChuyenNganh cn ON bb.MaChuyenNganh = cn.MaChuyenNganh
    WHERE LOWER(LTRIM(RTRIM(dtg.Email))) = LOWER(LTRIM(RTRIM(@EmailUser)))
      AND dtg.MaNguoiDung IS NULL;
END;
GO
