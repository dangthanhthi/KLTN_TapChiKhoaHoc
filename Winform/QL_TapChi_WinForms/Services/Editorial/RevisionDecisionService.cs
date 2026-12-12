using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class RevisionDecisionService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static RevisionDecisionService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch {
        JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/revision-decision";
    public static bool IsCurrent(RevisionDecisionSnapshot s) => CanOpen && s.WorkRole == WorkRole
        && s.ActorId == AuthService.CurrentUser?.MaNguoiDung && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static RevisionDecisionAccess GetPermissions(RevisionDecisionSnapshot? s)
    {
        if (s == null || !IsCurrent(s)) return new(false, false, false, false, false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        return s.Access with { CanSaveProposal = s.Access.CanSaveProposal && WorkRole == "Editor", CanSubmit = s.Access.CanSubmit && WorkRole == "Editor",
            CanReturnToEditor = s.Access.CanReturnToEditor && WorkRole == "EIC"&&s.Proposal?.State=="PendingEic", CanAccept = s.Access.CanAccept && WorkRole == "EIC"&&s.EvidenceCurrent&&s.Proposal?.State=="PendingEic",
            CanReject = s.Access.CanReject && WorkRole == "EIC"&&s.EvidenceCurrent&&s.Proposal?.State=="PendingEic", CanRequestRevision = s.Access.CanRequestRevision && WorkRole == "EIC"&&s.EvidenceCurrent&&s.Proposal?.State=="PendingEic",
            CanRequireRereview = s.Access.CanRequireRereview && WorkRole == "EIC"&&s.EvidenceCurrent&&s.Proposal?.State=="PendingEic" };
    }
    private static bool ValidIntake(RevisionIntakeSnapshot? s,int id)=>s!=null&&s.ArticleId==id&&s.Access!=null&&s.Files!=null&&s.SourceReviews!=null&&s.Checks!=null&&s.Decisions!=null&&s.MissingItems!=null
        &&s.Files.All(f=>f!=null&&f.FileId>0&&f.Size>=0)&&s.Files.Select(f=>f.FileId).Distinct().Count()==s.Files.Count
        &&s.SourceReviews.All(r=>r!=null&&r.AssignmentId>0&&r.ReviewerId>0&&r.EvaluationId>0)
        &&s.SourceReviews.Select(r=>r.AssignmentId).Distinct().Count()==s.SourceReviews.Count&&s.SourceReviews.Select(r=>r.ReviewerId).Distinct().Count()==s.SourceReviews.Count&&s.SourceReviews.Select(r=>r.EvaluationId).Distinct().Count()==s.SourceReviews.Count
        &&s.Checks.All(c=>c!=null&&c.Id!=Guid.Empty&&c.SubmissionId!=Guid.Empty&&c.EditorId>0&&c.Draft!=null)&&s.Checks.Select(c=>c.Id).Distinct().Count()==s.Checks.Count;
    private static bool ValidProposal(RevisionProposal? p,int id)=>p!=null&&p.Id!=Guid.Empty&&p.EditorId>0&&p.Draft!=null&&ValidIntake(p.Evidence,id)
        &&(p.Decision==null||p.Decision.ActorId>0&&p.Decision.Draft!=null&&(p.Decision.Draft.Decision!="RequestRevision"||p.Decision.Draft.RevisionDue is {Year:>=1753 and <=9998}&&p.Decision.Draft.RevisionScope is "Minor" or "Major"&&p.Decision.Draft.RereviewRequired.HasValue));
    private static bool Valid(RevisionDecisionSnapshot s, int id) => s.ArticleId == id&&ValidIntake(s.Intake,id)
        &&!string.IsNullOrWhiteSpace(s.Revision)&&s.Access!=null&&s.History!=null
        &&(s.Proposal==null||ValidProposal(s.Proposal,id))&&s.History.All(p=>ValidProposal(p,id))&&s.History.Select(p=>p.Id).Distinct().Count()==s.History.Count
        &&(s.Stage!="PendingEic"||s.Proposal?.State=="PendingEic");
    public static RevisionDecisionResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở tờ trình.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var value = JournalApiClient.Read<RevisionDecisionSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được tờ trình bản sửa.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    public static RevisionDecisionQueueResult GetQueue()
    {
        if (WorkRole != "EIC") return new(false, "Chỉ Tổng biên tập xem hàng đợi quyết định.", Array.Empty<RevisionDecisionQueueItem>());
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles); int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var value = JournalApiClient.Read<List<RevisionDecisionQueueItem>>("/api/workflows/revision-decision-queue");
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hàng đợi.", Array.Empty<RevisionDecisionQueueItem>());
        if (WorkRole != "EIC" || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles)
            || actor != AuthService.CurrentUser?.MaNguoiDung || value.Any(v => v.ArticleId <= 0 || v.ProposalId == Guid.Empty)
            || value.Select(v => v.ArticleId).Distinct().Count() != value.Count)
            return new(false, "Danh sách hoặc thông tin đăng nhập không còn khớp.", Array.Empty<RevisionDecisionQueueItem>());
        return new(true, null, value);
    }
    public static Task<RevisionDecisionResult> ExecuteAsync(RevisionDecisionSnapshot s, string action,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision, Guid requestId) => SendAsync(s, action, proposal, decision, requestId, false);
    internal static Task<RevisionDecisionResult> RetryAsync(RevisionDecisionSnapshot s, string action,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision, Guid requestId) => SendAsync(s, action, proposal, decision, requestId, true);
    private static async Task<RevisionDecisionResult> SendAsync(RevisionDecisionSnapshot s, string action,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision, Guid requestId, bool replay)
    {
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.", null);
        var access = GetPermissions(s);
        bool allowed = action switch { "SaveProposal" => access.CanSaveProposal, "Submit" => access.CanSubmit,
            "Decide" => decision?.Decision switch { "ReturnToEditor" => access.CanReturnToEditor, "Accept" => access.CanAccept,
                "Reject" => access.CanReject, "RequestRevision" => access.CanRequestRevision, "RequireRereview" => access.CanRequireRereview, _ => false }, _ => false };
        if (requestId == Guid.Empty || s.Intake.SubmissionId == null || !replay && !allowed)
            return new(false, access.BlockReason ?? "Không được thực hiện thao tác này.", null);
        if (action is "SaveProposal" or "Submit" && (proposal == null || proposal.Recommendation is not("Accept" or "Reject" or "RequestRevision" or "RequireRereview" or "SeekGuidance")||proposal.Summary?.Trim().Length is not >= 10 or > 4000))
            return new(false, "Nhập nội dung tổng hợp từ 10 đến 4000 ký tự.", null);
        if(action=="Decide")
        {
            if(decision==null||s.Proposal==null)return new(false,"Thiếu quyết định hoặc tờ trình nguồn.",null);
            decision=decision with{InternalReason=(decision.InternalReason??"").Trim(),AuthorNotice=(decision.AuthorNotice??"").Trim(),RereviewInstructions=decision.RereviewInstructions?.Trim()};
            bool author=decision.Decision is "Accept" or "Reject" or "RequestRevision",needsRereview=decision.Decision=="RequireRereview"||decision.RereviewRequired==true;
            if(decision.InternalReason.Length is <10 or >4000||decision.AuthorNotice.Length>2000||author&&decision.AuthorNotice.Length<10||!author&&decision.AuthorNotice.Length>0
                ||decision.Decision=="RequestRevision"&&(decision.RevisionScope is not("Minor" or "Major")||decision.RevisionDue==null||decision.RevisionDue.Value.Date<=TimeZoneHelper.VietnamToday||decision.RereviewRequired==null||decision.RevisionScope=="Major"&&decision.RereviewRequired!=true)
                ||decision.Decision!="RequestRevision"&&(decision.RevisionScope!=null||decision.RevisionDue!=null||decision.RereviewRequired!=null)
                ||needsRereview&&(decision.RereviewInstructions?.Length is not >=10 or >4000)||!needsRereview&&!string.IsNullOrEmpty(decision.RereviewInstructions))
                return new(false,"Kiểm tra ý kiến nội bộ, thông báo tác giả và yêu cầu sửa/tái phản biện trước khi lưu.",null);
        }
        var response = await JournalApiClient.PostCommandAsync(Root(s.ArticleId), new {
            RequestId = requestId, ExpectedRevision = s.Revision, WorkRole = s.WorkRole, Action = action,
            SubmissionId = s.Intake.SubmissionId, ProposalId = s.Proposal?.Id, Proposal = proposal, Decision = decision }).ConfigureAwait(false);
        if (response.Value == null) return new(false, response.Error, null, response.OutcomeUncertain, response.ReloadRequired);
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ để kiểm tra.", null, true, true);
        try
        {
            var value = response.Value.Value.Deserialize<RevisionDecisionSnapshot>(Json);
            if (value == null || !Valid(value, s.ArticleId) || value.Intake.SubmissionId != s.Intake.SubmissionId)
                return new(false, "Chưa xác nhận được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true);
            if(action is "SaveProposal" or "Submit" && (value.Proposal is not{} saved||saved.EditorId!=s.ActorId||saved.AtUtc==default
                ||saved.Draft!=proposal! with{Summary=proposal!.Summary.Trim()}||saved.State!=(action=="Submit"?"PendingEic":"Editing")
                ||saved.Evidence.SubmissionId!=s.Intake.SubmissionId||saved.Evidence.Revision!=s.Intake.Revision
                ||!value.History.Any(p=>p.Id==saved.Id&&p.State==saved.State&&p.Draft==saved.Draft)))
                return new(false,"Chưa xác nhận được tờ trình đã lưu đúng nội dung. Hãy thử lại yêu cầu này.",null,true);
            if(action=="Decide")
            {
                var recorded=value.Proposal?.Decision;string expectedState=decision!.Decision switch{"ReturnToEditor"=>"Returned","Accept"=>"Accepted","Reject"=>"Rejected","RequestRevision"=>"RevisionRequested",_=>"RereviewRequired"};
                string expectedArticle=decision.Decision switch{"Accept"=>"Đã chấp nhận","Reject"=>"Từ chối","RequestRevision"=>"Chờ chỉnh sửa",_=>s.ArticleStatus};
                int? target=decision.Decision=="RequireRereview"||decision.RereviewRequired==true?s.Intake.SourceReviewRound+1:null;
                if(recorded==null||value.Proposal!.Id!=s.Proposal!.Id||value.Proposal.State!=expectedState||value.ArticleStatus!=expectedArticle
                    ||recorded.ActorId!=s.ActorId||recorded.AtUtc==default||recorded.Draft!=decision||recorded.TargetReviewRound!=target
                    ||value.Proposal.EditorId!=s.Proposal.EditorId||value.Proposal.Draft!=s.Proposal.Draft||value.Proposal.AtUtc!=s.Proposal.AtUtc
                    ||JsonSerializer.Serialize(value.Proposal.Evidence,Json)!=JsonSerializer.Serialize(s.Proposal.Evidence,Json)
                    ||!value.History.Any(p=>p.Id==value.Proposal.Id&&p.State==expectedState&&p.Decision?.Draft==decision&&p.Decision.ActorId==recorded.ActorId&&p.Decision.TargetReviewRound==target))
                    return new(false,"Chưa xác nhận được quyết định đã lưu đúng tờ trình và nội dung. Hãy thử lại yêu cầu này.",null,true);
            }
            return new(true, null, value with { ActorId = s.ActorId, SessionGeneration = s.SessionGeneration, RoleGeneration = s.RoleGeneration, WorkRole = s.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true); }
    }
    public static async Task<ScreeningDownloadResult> DownloadAsync(RevisionDecisionSnapshot s, int fileId, string target, bool overwrite = false)
    {
        // For TBT the available files are those frozen into the submitted proposal, never a newer dossier.
        var files = s.WorkRole == "EIC" && s.Proposal != null ? s.Proposal.Evidence.Files : s.Intake.Files;
        if (!GetPermissions(s).CanDownloadFile || !files.Any(f => f.FileId == fileId)) return new(false, "File không thuộc hồ sơ đang xem.");
        string? temp = null;
        try
        {
            string path = Path.GetFullPath(target); string directory = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(directory) || !overwrite && File.Exists(path)) return new(false, "Kiểm tra thư mục hoặc chọn tên file khác.");
            temp = Path.Combine(directory, ".jst-proposal-" + Guid.NewGuid().ToString("N") + ".partial");
            if (!await JournalApiClient.DownloadFileAsync($"/api/desktop-editorial/files/{fileId}/download", temp).ConfigureAwait(false))
                return new(false, JournalApiClient.LastError ?? "Chưa tải được file.");
            if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi trong khi tải.");
            File.Move(temp, path, overwrite); temp = null; return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Chưa lưu được file: " + ex.Message); }
        finally { if (temp != null) { try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
