-- ==============================================================================
-- KHOA LUẬN CỬ NHÂN - TẠP CHÍ KHOA HỌC & CÔNG NGHỆ HUIT (JST-HUIT)
-- SCRIPT BỔ SUNG CÁC CỘT XÁC THỰC GMAIL / OTP CHO BẢNG NGUOIDUNG (AN TOÀN TUYỆT ĐỐI)
-- ==============================================================================
-- Hướng dẫn dành cho Nhóm trưởng:
-- 1. Script này sử dụng IF NOT EXISTS để kiểm tra trước từng cột, không làm mất dữ liệu.
-- 2. Tự động gán DaXacThucEmail = 1 cho tất cả tài khoản cũ để đảm bảo không ai bị gián đoạn.
-- 3. Web Portal và API backend có thể dùng 3 cột này để gửi mã OTP kích hoạt tài khoản qua Gmail.
-- ==============================================================================

USE [db70314]; -- Hoặc USE [QL_TapChiKhoaHoc]; tùy môi trường
GO

-- 1. Thêm cột DaXacThucEmail (1: Đã xác thực, 0: Chưa xác thực chờ OTP)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('NguoiDung') AND name = 'DaXacThucEmail'
)
BEGIN
    ALTER TABLE NguoiDung 
    ADD DaXacThucEmail BIT NOT NULL CONSTRAINT DF_NguoiDung_DaXacThucEmail DEFAULT 1;
    PRINT N'✓ Đã thêm cột DaXacThucEmail thành công.';
END
ELSE
BEGIN
    PRINT N'• Cột DaXacThucEmail đã tồn tại, bỏ qua.';
END
GO

-- 2. Thêm cột MaOTP (Mã OTP 6 số ngẫu nhiên gửi qua Gmail)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('NguoiDung') AND name = 'MaOTP'
)
BEGIN
    ALTER TABLE NguoiDung 
    ADD MaOTP VARCHAR(10) NULL;
    PRINT N'✓ Đã thêm cột MaOTP thành công.';
END
ELSE
BEGIN
    PRINT N'• Cột MaOTP đã tồn tại, bỏ qua.';
END
GO

-- 3. Thêm cột HanOTP (Thời hạn hết hạn của mã OTP, ví dụ sau 10-15 phút)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('NguoiDung') AND name = 'HanOTP'
)
BEGIN
    ALTER TABLE NguoiDung 
    ADD HanOTP DATETIME NULL;
    PRINT N'✓ Đã thêm cột HanOTP thành công.';
END
ELSE
BEGIN
    PRINT N'• Cột HanOTP đã tồn tại, bỏ qua.';
END
GO

-- 4. Đảm bảo toàn bộ tài khoản hiện tại đều được kích hoạt xác thực hợp lệ
UPDATE NguoiDung
SET DaXacThucEmail = 1
WHERE DaXacThucEmail IS NULL OR DaXacThucEmail = 0;
PRINT N'✓ Đã đồng bộ trạng thái DaXacThucEmail = 1 cho toàn bộ tài khoản hiện có.';
GO
