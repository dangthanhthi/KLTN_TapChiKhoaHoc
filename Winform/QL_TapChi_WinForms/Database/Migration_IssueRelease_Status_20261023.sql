-- Reviewable migration for the confirmed hosting error CHK_SoTapChi_TrangThai / SQL547.
-- Apply only to the database used by the intended API, after capturing its current definition.
-- The guarded application runner additionally pins store/constraint hashes and backs up schema.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lockResult int;
EXEC @lockResult = sys.sp_getapplock @Resource=N'Journal:IssueComposition',@LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=15000;
IF @lockResult<0 THROW 51000,N'Cannot acquire issue-composition maintenance lock.',1;
IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CHK_SoTapChi_TrangThai' AND parent_object_id=OBJECT_ID(N'dbo.SoTapChi') AND is_disabled=0 AND is_not_trusted=0)
    THROW 51001,N'Expected enabled, trusted issue-state constraint was not found.',1;
IF EXISTS(SELECT 1 FROM dbo.SoTapChi WHERE TrangThai NOT IN(N'Đang biên tập',N'Đã đóng',N'Chờ duyệt phát hành',N'Đã duyệt phát hành',N'Yêu cầu chỉnh sửa',N'Cần chỉnh sửa',N'Đã xuất bản',N'Đã phát hành'))
    THROW 51002,N'Unexpected existing issue states require manual review.',1;
ALTER TABLE dbo.SoTapChi DROP CONSTRAINT CHK_SoTapChi_TrangThai;
ALTER TABLE dbo.SoTapChi WITH CHECK ADD CONSTRAINT CHK_SoTapChi_TrangThai
    CHECK(TrangThai IN(N'Đang biên tập',N'Đã đóng',N'Chờ duyệt phát hành',N'Đã duyệt phát hành',N'Yêu cầu chỉnh sửa',N'Cần chỉnh sửa',N'Đã xuất bản',N'Đã phát hành'));
ALTER TABLE dbo.SoTapChi CHECK CONSTRAINT CHK_SoTapChi_TrangThai;
COMMIT TRANSACTION;
