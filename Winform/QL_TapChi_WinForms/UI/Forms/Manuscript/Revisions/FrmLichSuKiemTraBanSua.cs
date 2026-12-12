using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmLichSuKiemTraBanSua : Form
{
    private readonly Guid? _currentSubmissionId;
    private RevisionIntakeCheck[]? _checks;
    private readonly int _articleId,_revisionNumber;
    private readonly string _articleCode;
    private readonly int? _actor;
    private readonly JournalWorkRole _role;
    private readonly long _session;
    private bool _bindingHistory;

    public FrmLichSuKiemTraBanSua() : this(0, "", 0, Array.Empty<RevisionIntakeCheck>(), null) { }

    public FrmLichSuKiemTraBanSua(int articleId, string articleCode, int revisionNumber,
        IReadOnlyList<RevisionIntakeCheck> checks, Guid? currentSubmissionId)
    {
        InitializeComponent();
        _currentSubmissionId = currentSubmissionId;
        _articleId=articleId;_articleCode=articleCode;_revisionNumber=revisionNumber;_checks=checks?.ToArray();
        _actor=AuthService.CurrentUser?.MaNguoiDung;_role=AuthService.CurrentWorkRole;_session=JournalApiClient.CurrentSessionGeneration; if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

        UITheme.ApplyModernGridStyle(dgvChecks, enableContentSizing: false);
        dgvChecks.RowTemplate.Height = 32;
        dgvChecks.ColumnHeadersHeight = 34;

        btnClose.Click += (s, e) => Close();
        dgvChecks.CurrentCellChanged += DgvChecks_SelectionChanged;

        colTime.Name = nameof(colTime); colEditor.Name = nameof(colEditor); colScope.Name = nameof(colScope);
        colOutcome.Name = nameof(colOutcome); colFiles.Name = nameof(colFiles); colResponse.Name = nameof(colResponse); colComments.Name = nameof(colComments);
        ConfigureReadableCheckHistory();
        LanguageService.OnLanguageChanged+=RefreshCheckHistory;AuthService.OnRoleModeChanged+=RefreshCheckHistory;JournalApiClient.OnSessionExpired+=RefreshCheckHistory;
        Disposed+=(_,_)=>{LanguageService.OnLanguageChanged-=RefreshCheckHistory;AuthService.OnRoleModeChanged-=RefreshCheckHistory;JournalApiClient.OnSessionExpired-=RefreshCheckHistory;_checks=null;};
        RefreshCheckHistory();
    }

    private void RefreshCheckHistory()
    {
        if(IsDisposed||Disposing)return;if(InvokeRequired){try{BeginInvoke(RefreshCheckHistory);}catch(InvalidOperationException){}return;}
        ApplyLocalizedTexts();
        if(_articleId<=0||_checks==null||_currentSubmissionId==Guid.Empty||!AuthService.IsLoggedIn||_actor is not >0||AuthService.CurrentUser?.MaNguoiDung!=_actor
            ||AuthService.CurrentWorkRole!=_role||_role is not(JournalWorkRole.Editor or JournalWorkRole.EditorInChief)||JournalApiClient.CurrentSessionGeneration!=_session
            ||_checks.Any(c=>c==null||c.Id==Guid.Empty||c.SubmissionId==Guid.Empty||c.EditorId<=0||c.Draft==null)||_checks.Select(c=>c.Id).Distinct().Count()!=_checks.Length)
        {
            _checks=null;dgvChecks.Rows.Clear();UpdateDetails(null);bool en=LanguageService.CurrentLanguage=="en";
            lblSubtitle.Text=en?"Source or session changed. Reopen the dossier.":"Tài liệu hoặc thông tin đăng nhập đã thay đổi. Hãy mở lại hồ sơ.";
            lblDetailsHeader.Text=en?"History unavailable":"Không thể hiển thị lịch sử";txtFindings.Clear();
        }
        else BindChecks(_articleCode,_revisionNumber,_checks);
        FitReadableCheckHistory();
    }
    private static string HistoryDate(DateTime value)=>value==default?"—":(value.Kind==DateTimeKind.Unspecified?DateTime.SpecifyKind(value,DateTimeKind.Utc):value).ToVietnamTime().ToString("dd/MM/yyyy HH:mm");

    private void BindChecks(string articleCode, int revisionNumber, IReadOnlyList<RevisionIntakeCheck> checks)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string code = string.IsNullOrWhiteSpace(articleCode) ? "—" : articleCode;

        string number=revisionNumber>0?revisionNumber.ToString():"—";
        lblSubtitle.Text = isEn
            ? $"Article: {code} · Current revision: {number} · Checks: {checks?.Count ?? 0}"
            : $"Mã bài: {code} · Bản sửa hiện tại: {number} · Lượt kiểm tra: {checks?.Count ?? 0}";
        Guid? selected=(dgvChecks.CurrentRow?.Tag as RevisionIntakeCheck)?.Id;
        _bindingHistory=true;
        try{
        dgvChecks.Rows.Clear();
        UpdateDetails(null);
        if (checks == null || checks.Count == 0)
        {
            txtFindings.Text = isEn
                ? "(No revision checks recorded yet)"
                : "(Chưa có lượt kiểm tra nào được ghi nhận)";
            return;
        }

        var ordered = checks.OrderByDescending(c => c.AtUtc).ThenByDescending(c=>c.Id).ToList();
        foreach (var c in ordered)
        {
            bool isCurrent = _currentSubmissionId.HasValue && c.SubmissionId == _currentSubmissionId.Value;
            string scope = isCurrent
                ? (isEn ? "Current" : "Hiện tại")
                : (isEn ? (_currentSubmissionId.HasValue?"Prior":"Other") : (_currentSubmissionId.HasValue?"Trước đó":"Khác"));

            int idx = dgvChecks.Rows.Add(
                HistoryDate(c.AtUtc),
                c.EditorName+Environment.NewLine+HistoryDate(c.AtUtc),
                scope,
                TranslateOutcome(c.Draft.Outcome),
                c.Draft.FilesChecked ? (isEn ? "Yes" : "Đạt") : "—",
                c.Draft.ResponseChecked ? (isEn ? "Yes" : "Đạt") : "—",
                c.Draft.CommentsCompared ? (isEn ? "Yes" : "Đạt") : "—"
            );

            var row = dgvChecks.Rows[idx];
            row.Tag = c;

            if (isCurrent)
            {
                row.Cells[colScope.Index].Style.Font = new Font(dgvChecks.Font, FontStyle.Bold);
            }
        }

        var target=dgvChecks.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>(r.Tag as RevisionIntakeCheck)?.Id==selected);
        if (selected.HasValue&&target!=null)
        {
            dgvChecks.CurrentCell=target.Cells[colEditor.Index];target.Selected=true;
            UpdateDetails(target.Tag as RevisionIntakeCheck);
        }
        else {dgvChecks.CurrentCell=null;dgvChecks.ClearSelection();}
        }finally{_bindingHistory=false;}
    }

    private void DgvChecks_SelectionChanged(object? sender, EventArgs e)
    {
        if(_bindingHistory)return;
        UpdateDetails(dgvChecks.CurrentRow?.Tag as RevisionIntakeCheck);
        FitReadableCheckHistory();
    }

    private void UpdateDetails(RevisionIntakeCheck? check)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (check == null)
        {
            lblDetailsHeader.Text = isEn
                ? "Select a check to view findings"
                : "Chọn lượt kiểm tra để xem nhận xét";
            txtFindings.Text = string.Empty;
            lblCheckFilesStatus.Text = isEn ? "Files: —" : "File bản đã sửa: —";
            lblCheckResponseStatus.Text = isEn ? "Response: —" : "Bản giải trình: —";
            lblCheckCommentsStatus.Text = isEn ? "Comments compared: —" : "Đối chiếu nhận xét: —";
            return;
        }

        bool isCurrent = _currentSubmissionId.HasValue && check.SubmissionId == _currentSubmissionId.Value;
        string scopeNotice = isCurrent
            ? (isEn ? "[Current Submission]" : "[Bản sửa hiện tại]")
            : (isEn ? (_currentSubmissionId.HasValue?"[Prior submission]":"[Other submission]") : (_currentSubmissionId.HasValue?"[Lần nộp trước]":"[Lần nộp khác]"));

        lblDetailsHeader.Text = isEn
            ? $"{check.EditorName} · {HistoryDate(check.AtUtc)} · {TranslateOutcome(check.Draft.Outcome)} {scopeNotice}"
            : $"{check.EditorName} · {HistoryDate(check.AtUtc)} · {TranslateOutcome(check.Draft.Outcome)} {scopeNotice}";

        lblCheckFilesStatus.Text = isEn
            ? $"Files checked: {(check.Draft.FilesChecked ? "Yes" : "No")}"
            : $"File bản đã sửa: {(check.Draft.FilesChecked ? "Đã kiểm tra" : "Chưa")}";

        lblCheckResponseStatus.Text = isEn
            ? $"Response checked: {(check.Draft.ResponseChecked ? "Yes" : "No")}"
            : $"Bản giải trình: {(check.Draft.ResponseChecked ? "Đã kiểm tra" : "Chưa")}";

        lblCheckCommentsStatus.Text = isEn
            ? $"Comments compared: {(check.Draft.CommentsCompared ? "Yes" : "No")}"
            : $"Đối chiếu nhận xét: {(check.Draft.CommentsCompared ? "Đã đối chiếu" : "Chưa")}";

        txtFindings.Text = !string.IsNullOrWhiteSpace(check.Draft.Findings)
            ? check.Draft.Findings
            : (isEn ? "(No detailed findings provided)" : "(Không có nhận xét chi tiết)");
    }

    private static string TranslateOutcome(string outcome)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (outcome, isEn) switch
        {
            ("Complete", true) => "Fully addressed / Complete",
            ("Complete", false) => "Đã đối chiếu đủ nội dung",
            ("NeedsSupplement", true) => "Needs revision / Supplement",
            ("NeedsSupplement", false) => "Còn thiếu / Yêu cầu bổ sung",
            ("NeedsEicClarification", true) => "Needs Editor-in-Chief clarification",
            ("NeedsEicClarification", false) => "Cần Tổng biên tập làm rõ",
            _ => outcome
        };
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        Text = isEn ? "Revision Check History · JST HUIT" : "Lịch sử kiểm tra bản sửa · Tạp chí Khoa học và Công nghệ HUIT";
        lblDialogTitle.Text = isEn ? "Revision check history" : "Lịch sử kiểm tra bản sửa";
        lblGridTitle.Text = isEn ? "Recorded revision check attempts:" : "Các lần đối chiếu:";
        btnClose.Text = isEn ? "Close" : "Đóng";

        colTime.HeaderText = isEn ? "Timestamp" : "Thời gian";
        colEditor.HeaderText = isEn ? "Checked by" : "Người kiểm tra";
        colScope.HeaderText = isEn ? "Submission" : "Lần nộp";
        colOutcome.HeaderText = isEn ? "Outcome" : "Kết quả kiểm tra";
        colFiles.HeaderText = isEn ? "Files" : "File";
        colResponse.HeaderText = isEn ? "Response" : "Giải trình";
        colComments.HeaderText = isEn ? "Comments" : "Nhận xét";
    }
}
