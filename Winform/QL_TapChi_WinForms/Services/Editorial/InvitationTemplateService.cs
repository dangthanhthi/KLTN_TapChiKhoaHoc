using System.Text.Json;
using HuitJournal.Shared;
namespace QL_TapChi_WinForms.Services;

public sealed record InvitationTemplateVersion(Guid Id, string Kind, InvitationTemplate Template, int ActorId, string ActorName, DateTime AtUtc);
public sealed record InvitationTemplateDocument(string Kind, Guid Version, InvitationTemplate Template,
    InvitationTemplate DefaultTemplate, string Sender, InvitationFacts Sample, IReadOnlyList<InvitationTemplateVersion> History);
internal sealed record InvitationTemplateReply(InvitationTemplateDocument? Document, string? Error, bool Uncertain = false, bool Reload = false);
internal static class InvitationTemplateService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static InvitationTemplateService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    internal sealed record Session(int? Actor, long Generation, long Roles);
    internal static Session Capture() => new(AuthService.CurrentUser?.MaNguoiDung, JournalApiClient.CurrentSessionGeneration, Interlocked.Read(ref _roles));
    internal static bool CanOpen => AuthService.IsLoggedIn && AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief;
    internal static bool Current(Session s) => CanOpen && s == Capture();
    internal static async Task<InvitationTemplateReply> Read(string kind, Session session)
    {
        if (!Current(session)) return new(null, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại màn mẫu thư.");
        var read = await JournalApiClient.GetReadAsync("/api/workflows/invitation-templates/" + kind + "?workRole=EIC");
        if (!Current(session)) return new(null, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại màn mẫu thư.");
        try
        {
            var doc = read.Value?.Deserialize<InvitationTemplateDocument>(Json);
            if (doc != null && doc.Kind == kind && doc.Sample != null && doc.History != null
                && ReviewerInvitationTemplate.Validate(doc.Template) == doc.Template) return new(doc, null);
        }
        catch (Exception e) when (e is JsonException or ArgumentException) { }
        return new(null, read.StatusCode == 404 ? "Hệ thống chưa hỗ trợ mẫu thư mời. Liên hệ quản trị viên để cập nhật." : read.Error ?? "Chưa đọc được mẫu thư. Đóng rồi mở lại để thử lại.");
    }
    internal sealed record SaveRequest(Guid RequestId, Guid ExpectedVersion, InvitationTemplate Template, string WorkRole = "EIC");
    internal static async Task<InvitationTemplateReply> Save(string kind, SaveRequest command, Session session)
    {
        if (!Current(session)) return new(null, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại màn mẫu thư.");
        var response = await JournalApiClient.PostCommandAsync("/api/workflows/invitation-templates/" + kind, command);
        if (!Current(session)) return new(null, "Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy mở lại để kiểm tra mẫu đang dùng.", true, true);
        if (response.Value == null) return new(null, response.Error, response.OutcomeUncertain, response.ReloadRequired);
        try
        {
            var doc = response.Value.Value.Deserialize<InvitationTemplateDocument>(Json);
            if (doc != null && doc.Kind == kind && doc.Version != Guid.Empty && doc.Template == command.Template
                && doc.History.Any(h => h.Id == doc.Version && h.ActorId == session.Actor)) return new(doc, null);
        }
        catch (JsonException) { }
        return new(null, "Chưa xác nhận được kết quả lưu. Bấm kiểm tra lần lưu vừa rồi.", true);
    }
    internal sealed record TestRequest(Guid RequestId, string Recipient, InvitationTemplate Template, string WorkRole = "EIC");
    internal static async Task<(string Message, bool Uncertain)> Test(string kind, TestRequest command, Session session)
    {
        if (!Current(session)) return ("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại màn mẫu thư.", false);
        var response = await JournalApiClient.PostCommandAsync("/api/workflows/invitation-templates/" + kind + "/test", command);
        if (!Current(session)) return ("Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy mở lại màn mẫu thư.", true);
        if (response.Value == null) return (response.Error ?? "Chưa xác nhận được kết quả gửi thử.", response.OutcomeUncertain);
        var json = response.Value.Value;
        if (!json.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String
            || !id.TryGetGuid(out var receiptId) || receiptId != command.RequestId)
            return ("Chưa xác nhận được kết quả gửi thử. Bấm kiểm tra lần gửi vừa rồi.", true);
        string state = json.TryGetProperty("state", out var st) && st.ValueKind == JsonValueKind.String ? st.GetString() ?? "" : "";
        if (state is not ("Sent" or "NotSent" or "Processing" or "DeliveryUncertain")
            || !json.TryGetProperty("smtpAccepted", out var accepted)
            || accepted.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
            || accepted.GetBoolean() != (state == "Sent"))
            return ("Chưa xác nhận được kết quả gửi thử. Bấm kiểm tra lần gửi vừa rồi.", true);
        string message = json.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String
            ? msg.GetString() ?? "Đã kiểm tra yêu cầu gửi thử." : "Đã kiểm tra yêu cầu gửi thử.";
        return (message, state is "Processing" or "DeliveryUncertain");
    }
}
