using System.Text;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>Reads the manuscript, files and versioned screening dossier for the active workspace.</summary>
public static class ScreeningDossierService
{
    private const string Root = "/api/desktop-editorial/articles";
    private static long _roleGeneration;
    static ScreeningDossierService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    public static bool CanOpen => WorkspaceService.CanOpen(WorkspaceSection.Intake);
    private static bool CanRead => CanOpen || (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief
        && WorkspaceService.CanOpen(WorkspaceSection.Decisions));
    public static bool IsCurrent(ScreeningDossierSnapshot snapshot) => CanRead
        && snapshot.UserId == AuthService.CurrentUser?.MaNguoiDung
        && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && snapshot.RoleGeneration == Interlocked.Read(ref _roleGeneration);

    public static ScreeningDossierSnapshot Load(int articleId) => LoadCore(articleId, forEic: false);

    public static ScreeningDossierSnapshot LoadForEic(int articleId) => LoadCore(articleId, forEic: true);

    private static ScreeningDossierSnapshot LoadCore(int articleId, bool forEic)
    {
        int? user = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        bool CanLoad() => forEic ? AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief && CanRead : CanOpen;
        bool Current() => CanLoad() && user == AuthService.CurrentUser?.MaNguoiDung
            && session == JournalApiClient.CurrentSessionGeneration && role == Interlocked.Read(ref _roleGeneration);
        ScreeningDossierSnapshot Failed(string error) => new(articleId, null,
            ScreeningSection<ScreeningFileInfo>.NotLoaded(), ScreeningSection<ScreeningCoauthorInfo>.NotLoaded(),
            ScreeningSection<ScreeningHistoryInfo>.NotLoaded(), user, session, role, error);
        if (!CanLoad()) return Failed("Vai trò hiện tại không được mở hồ sơ sơ duyệt.");
        if (articleId <= 0) return Failed("Mã bản thảo không hợp lệ.");
        var wire = JournalApiClient.Read<ArticleWire>($"{Root}/{articleId}");
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        if (wire == null) return Failed(JournalApiClient.LastError ?? "Không tải được thông tin bản thảo.");
        if (wire.MaBaiBao != articleId) return Failed("Dữ liệu nhận về không khớp mã bài.");
        if (IntakeListService.GetGroupForStatus(wire.TrangThai) == null)
            return Failed("Bản thảo không còn thuộc bước sơ duyệt. Vui lòng tải lại danh sách công việc.");
        var article = new ScreeningArticleInfo(wire.MaBaiBao, wire.TieuDe ?? "", wire.TieuDeTiengAnh,
            wire.TomTat, wire.TomTatTiengAnh, wire.TuKhoa, wire.TrangThai!, wire.MaNguoiDung,
            wire.TenTacGia ?? "", wire.EmailTacGia, wire.DonViTacGia, wire.MaChuyenNganh,
            wire.TenChuyenNganh ?? "", wire.NgayGui, wire.NgayCapNhat);

        var files = ReadSection<FileWire, ScreeningFileInfo>($"{Root}/{articleId}/files", records =>
        {
            ValidateChildren(records.Select(r => (r.MaTapTin, r.MaBaiBao)), articleId);
            return records.OrderByDescending(r => r.SoVong).ThenByDescending(r => r.NgayTaiLen).ThenByDescending(r => r.MaTapTin)
                .Select(r => new ScreeningFileInfo(r.MaTapTin, r.MaBaiBao, r.TenTapTin ?? "", r.LoaiTapTin ?? "",
                    r.KichThuoc, r.SoVong, r.NgayTaiLen));
        });
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        var coauthors = ReadSection<CoauthorWire, ScreeningCoauthorInfo>($"{Root}/{articleId}/coauthors", records =>
        {
            ValidateChildren(records.Select(r => (r.MaDongTacGia, r.MaBaiBao)), articleId);
            return records.OrderBy(r => r.ThuTu).ThenBy(r => r.MaDongTacGia)
                .Select(r => new ScreeningCoauthorInfo(r.MaDongTacGia, r.MaBaiBao, r.HoTen ?? "", r.Email, r.DonVi, r.ThuTu));
        });
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        var history = ReadSection<HistoryWire, ScreeningHistoryInfo>($"{Root}/{articleId}/history", records =>
        {
            ValidateChildren(records.Select(r => (r.MaLichSu, r.MaBaiBao)), articleId);
            return records.OrderByDescending(r => r.NgayChuyen).ThenByDescending(r => r.MaLichSu)
                .Select(r => new ScreeningHistoryInfo(r.MaLichSu, r.MaBaiBao, r.TrangThaiCu,
                    r.TrangThaiMoi ?? "", r.NgayChuyen, r.TenNguoiThucHien, r.GhiChu));
        });
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        var workflow = ScreeningWorkflowReader.Load(articleId, article.Status);
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        ScreeningServerResult? flow = workflow.ScreeningFlowVersion >= 1 ? ScreeningServerService.Read(articleId) : null;
        if (!Current()) return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.");
        return new(articleId, article, files, coauthors, history, user, session, role, workflow: workflow,
            serverFlow: flow?.Document, serverFlowError: flow?.Error);
    }

    public static ScreeningWorkflowAccess GetPermissions(ScreeningDossierSnapshot? snapshot)
    {
        bool view = snapshot?.Success == true && IsCurrent(snapshot);
        bool file = view && snapshot!.AllFiles.Count > 0;
        bool draft = view && AuthService.CurrentWorkRole == JournalWorkRole.Editor
            && snapshot!.Article!.Status is "Chờ sơ duyệt" or "Đang sơ duyệt";
        if (view && snapshot!.Workflow.ScreeningFlowVersion >= 1)
        {
            var server = ScreeningServerService.GetPermissions(snapshot.ServerFlow);
            return server with { CanView = view, CanOpenFile = file, CanDownloadFile = file,
                BlockReasonVi = snapshot.ServerFlowError ?? server.BlockReasonVi };
        }
        return new(view, file, file, draft, false, false, false, false,
            !view ? "Thông tin đăng nhập hoặc vai trò đang dùng không còn hợp lệ. Vui lòng mở lại hồ sơ."
                : "Chưa hỗ trợ lưu hoặc gửi tại đây. Các dấu xác nhận chưa được lưu.",
            !view ? "Session or role is no longer valid. Reopen the dossier."
                : "Versioned save and submission actions are not connected. Checks on this form have not been saved to the server.");
    }

    public static Task<ScreeningDownloadResult> DownloadFileAsync(ScreeningDossierSnapshot snapshot,
        int fileId, string targetPath, bool overwrite = false)
        => DownloadFileAsync(snapshot, $"desktop:{fileId}", targetPath, overwrite);

    public static async Task<ScreeningDownloadResult> DownloadFileAsync(ScreeningDossierSnapshot snapshot,
        string fileKey, string targetPath, bool overwrite = false)
    {
        if (!GetPermissions(snapshot).CanDownloadFile)
            return new(false, "Không có quyền hoặc chưa tải được danh sách file của hồ sơ.");
        var file = snapshot.AllFiles.SingleOrDefault(f => f.Key == fileKey && f.ArticleId == snapshot.ArticleId);
        if (file == null) return new(false, "File không thuộc hồ sơ đang mở.");
        string? temporary = null;
        try
        {
            if (string.IsNullOrWhiteSpace(targetPath)) return new(false, "Chưa chọn nơi lưu file.");
            string target = Path.GetFullPath(targetPath);
            string? directory = Path.GetDirectoryName(target);
            if (directory == null || !Directory.Exists(directory)) return new(false, "Thư mục lưu file không tồn tại.");
            if (!overwrite && File.Exists(target)) return new(false, "File đích đã tồn tại. Hãy chọn tên khác hoặc xác nhận ghi đè.");
            temporary = Path.Combine(directory, $".jst-download-{Guid.NewGuid():N}.partial");
            string endpoint = file.WorkflowFileId.HasValue ? $"/api/workflows/files/{file.WorkflowFileId:D}"
                : $"/api/desktop-editorial/files/{file.FileId}/download";
            bool downloaded = await JournalApiClient.DownloadFileAsync(endpoint, temporary).ConfigureAwait(false);
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Kết quả tải đã bị loại bỏ.");
            if (!downloaded) return new(false, JournalApiClient.LastError ?? "Không tải được file đính kèm.");
            if (new FileInfo(temporary).Length == 0) return new(false, "File tải về không có nội dung.");
            if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                using var stream = File.OpenRead(temporary);
                byte[] signature = new byte[5];
                if (stream.Read(signature, 0, signature.Length) != 5 || Encoding.ASCII.GetString(signature) != "%PDF-")
                    return new(false, "Nội dung trả về không phải file PDF hợp lệ.");
            }
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại hồ sơ.");
            File.Move(temporary, target, overwrite);
            temporary = null;
            return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Không lưu được file: " + ex.Message); }
        finally
        {
            if (temporary != null)
            {
                try { File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }

    private static ScreeningSection<T> ReadSection<TWire, T>(string path, Func<List<TWire>, IEnumerable<T>> project) where TWire : class
    {
        var records = JournalApiClient.Read<List<TWire>>(path);
        if (records == null) return ScreeningSection<T>.Failed(JournalApiClient.LastError ?? "Không tải được dữ liệu hồ sơ.");
        try { return ScreeningSection<T>.Loaded(project(records)); }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or NullReferenceException)
        { return ScreeningSection<T>.Failed("Dữ liệu hồ sơ không hợp lệ: " + ex.Message); }
    }
    private static void ValidateChildren(IEnumerable<(int Id, int ArticleId)> records, int articleId)
    {
        var items = records.ToArray();
        if (items.Any(r => r.Id <= 0 || r.ArticleId != articleId) || items.Select(r => r.Id).Distinct().Count() != items.Length)
            throw new InvalidOperationException("Mã dữ liệu trùng, thiếu hoặc không thuộc bản thảo đang mở.");
    }

    private sealed class ArticleWire
    {
        public ArticleWire() { }
        public int MaBaiBao { get; set; } public string? TieuDe { get; set; } public string? TieuDeTiengAnh { get; set; }
        public string? TomTat { get; set; } public string? TomTatTiengAnh { get; set; } public string? TuKhoa { get; set; }
        public string? TrangThai { get; set; } public int MaNguoiDung { get; set; } public string? TenTacGia { get; set; }
        public string? EmailTacGia { get; set; } public string? DonViTacGia { get; set; } public int MaChuyenNganh { get; set; }
        public string? TenChuyenNganh { get; set; } public DateTime? NgayGui { get; set; } public DateTime? NgayCapNhat { get; set; }
    }
    private sealed class FileWire
    {
        public FileWire() { }
        public int MaTapTin { get; set; } public int MaBaiBao { get; set; } public string? TenTapTin { get; set; }
        public string? DuongDan { get; set; } public string? LoaiTapTin { get; set; } public long KichThuoc { get; set; }
        public int? SoVong { get; set; } public DateTime? NgayTaiLen { get; set; }
    }
    private sealed class CoauthorWire
    {
        public CoauthorWire() { }
        public int MaDongTacGia { get; set; } public int MaBaiBao { get; set; } public string? HoTen { get; set; }
        public string? Email { get; set; } public string? DonVi { get; set; } public int ThuTu { get; set; }
    }
    private sealed class HistoryWire
    {
        public HistoryWire() { }
        public int MaLichSu { get; set; } public int MaBaiBao { get; set; } public string? TrangThaiCu { get; set; }
        public string? TrangThaiMoi { get; set; } public DateTime? NgayChuyen { get; set; }
        public string? TenNguoiThucHien { get; set; } public string? GhiChu { get; set; }
    }
}
