-- Business datetime columns store Vietnam wall-clock time (UTC+7).
-- UTC-suffixed workflow/security timestamps remain UTC. Calendar dates do not shift.
-- Apply after the base schema/upgrade scripts. Safe to rerun; no historical row update.
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;
BEGIN TRY
    IF OBJECT_ID(N'dbo.BaiBao', N'U') IS NULL
        THROW 50001, 'BaiBao table is required before applying the time-zone patch.', 1;

    DECLARE @sql nvarchar(max) = N'
CREATE OR ALTER TRIGGER dbo.TRG_BaiBao_NgayCapNhat
ON dbo.BaiBao
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(OBJECT_ID(N''dbo.TRG_BaiBao_NgayCapNhat'')) > 1 RETURN;
    UPDATE b
    SET NgayCapNhat = CONVERT(datetime, DATEADD(HOUR, 7, SYSUTCDATETIME()))
    FROM dbo.BaiBao AS b
    INNER JOIN inserted AS i ON i.MaBaiBao = b.MaBaiBao;
END;';
    EXEC sys.sp_executesql @sql;

    DECLARE @schema sysname, @table sysname, @column sysname, @constraint sysname;
    DECLARE business_defaults CURSOR LOCAL FAST_FORWARD FOR
        SELECT SCHEMA_NAME(t.schema_id), t.name, c.name, dc.name
        FROM sys.default_constraints dc
        JOIN sys.tables t ON t.object_id = dc.parent_object_id
        JOIN sys.columns c ON c.object_id = t.object_id AND c.column_id = dc.parent_column_id
        WHERE SCHEMA_NAME(t.schema_id) = N'dbo'
          AND REPLACE(REPLACE(REPLACE(LOWER(dc.definition), N'(', N''), N')', N''), N' ', N'') = N'getdate'
          AND ((t.name = N'NguoiDung' AND c.name = N'NgayTao')
            OR (t.name = N'NguoiDung_ChuyenMon' AND c.name = N'NgayDangKy')
            OR (t.name = N'BaiBao' AND c.name IN (N'NgayGui', N'NgayCapNhat'))
            OR (t.name = N'ThuMucBaiBao' AND c.name = N'NgayTaiLen')
            OR (t.name = N'DonDangKyPhanBien' AND c.name = N'NgayDangKy')
            OR (t.name = N'PhanBienDeXuat' AND c.name = N'NgayTao')
            OR (t.name = N'PhanCongPhanBien' AND c.name = N'NgayPhanCong')
            OR (t.name = N'PhieuDanhGia' AND c.name = N'NgayDanhGia')
            OR (t.name = N'LichSuTrangThaiBaiBao' AND c.name = N'NgayChuyen'));
    OPEN business_defaults;
    FETCH NEXT FROM business_defaults INTO @schema, @table, @column, @constraint;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE ' + QUOTENAME(@schema) + N'.' + QUOTENAME(@table)
            + N' DROP CONSTRAINT ' + QUOTENAME(@constraint) + N'; ALTER TABLE '
            + QUOTENAME(@schema) + N'.' + QUOTENAME(@table) + N' ADD CONSTRAINT '
            + QUOTENAME(@constraint) + N' DEFAULT (DATEADD(HOUR, 7, SYSUTCDATETIME())) FOR '
            + QUOTENAME(@column) + N';';
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM business_defaults INTO @schema, @table, @column, @constraint;
    END;
    CLOSE business_defaults;
    DEALLOCATE business_defaults;
    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
