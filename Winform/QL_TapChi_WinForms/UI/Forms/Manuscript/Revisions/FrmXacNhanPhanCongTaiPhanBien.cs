using QL_TapChi_WinForms.UI.Styles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhanCongTaiPhanBien : Form
{
    private readonly RereviewAssignmentSnapshot? _snapshot, _sourceSnapshot;
    private readonly RereviewAssignmentDraft? _draft, _sourceDraft;
    private readonly string _action = "";
    public FrmXacNhanPhanCongTaiPhanBien() : this(null, null, "") { }

    public FrmXacNhanPhanCongTaiPhanBien(RereviewAssignmentSnapshot? snapshot, RereviewAssignmentDraft? draft, string action)
    {
        _sourceSnapshot = snapshot; _sourceDraft = draft; _action = action;
        _draft = draft == null ? null : draft with { ReviewerIds = draft.ReviewerIds?.ToArray() ?? [] };
        _snapshot = snapshot == null ? null : snapshot with { Candidates = snapshot.Candidates?.ToArray() ?? [],
            Plan = snapshot.Plan == null ? null : snapshot.Plan with { ReviewerIds = snapshot.Plan.ReviewerIds?.ToArray() ?? [] } };
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureAssignmentConfirmationLayout(); ConfigureAssignmentConfirmationGuard();
        LanguageService.OnLanguageChanged += Relocalize;
        Disposed += (_, _) => LanguageService.OnLanguageChanged -= Relocalize;
        Relocalize();
    }

    private void BindAction(RereviewAssignmentSnapshot snapshot, RereviewAssignmentDraft draft, string action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string code = string.IsNullOrWhiteSpace(snapshot.ArticleCode) ? $"#{snapshot.ArticleId}" : snapshot.ArticleCode;

        lblSubtitle.Text = isEn
            ? $"Article: {code} · Round {snapshot.SourceReviewRound} Reviews → Round {snapshot.TargetReviewRound} Re-review"
            : $"Mã bài: {code} · Nhận xét vòng {snapshot.SourceReviewRound} → Tái phản biện vòng {snapshot.TargetReviewRound}";

        lblTitleValue.Text = !string.IsNullOrWhiteSpace(snapshot.Title) ? snapshot.Title : "—";
        lblRoundValue.Text = isEn
            ? $"Round {snapshot.SourceReviewRound} → Round {snapshot.TargetReviewRound}"
            : $"Vòng {snapshot.SourceReviewRound} → Vòng {snapshot.TargetReviewRound}";

        IReadOnlyList<int> reviewerIds;
        DateTime responseDue;
        DateTime completionDue;
        string reason;

        if (action == "Propose")
        {
            reviewerIds = draft.ReviewerIds ?? Array.Empty<int>();
            responseDue = draft.ResponseDue;
            completionDue = draft.CompletionDue;
            reason = draft.Reason ?? string.Empty;

            bool hasNewReviewer = reviewerIds.Any(id =>
            {
                var candidate = snapshot.Candidates?.FirstOrDefault(c => c.ReviewerId == id);
                return candidate != null && !candidate.PreviousReviewer;
            });

            if (hasNewReviewer)
            {
                lblDialogTitle.Text = isEn
                    ? "Confirm Submitting Reviewer List to Editor-in-Chief"
                    : "Xác nhận trình danh sách chuyên gia lên Tổng biên tập";
                lblNoticeText.Text = isEn
                    ? "Notice: Roster contains new reviewers and will be submitted for Editor-in-Chief approval. No invitation created yet."
                    : "Lưu ý: Gửi danh sách để Tổng biên tập duyệt; chưa tạo lời mời.";
                btnConfirm.Text = isEn ? "Confirm Submit" : "Xác nhận trình Tổng biên tập";
            }
            else
            {
                lblDialogTitle.Text = isEn
                    ? "Confirm Saving Source Round Reviewers List"
                    : "Xác nhận lưu danh sách phản biện";
                lblNoticeText.Text = isEn
                    ? "Notice: Roster contains only source round reviewers. No invitation created yet."
                    : "Lưu danh sách phản biện, chưa tạo lời mời.";
                btnConfirm.Text = isEn ? "Confirm Save List" : "Xác nhận lưu danh sách";
            }
        }
        else if (action == "Approve")
        {
            var plan = snapshot.Plan;
            reviewerIds = plan?.ReviewerIds ?? Array.Empty<int>();
            responseDue = plan?.ResponseDue ?? default;
            completionDue = plan?.CompletionDue ?? default;
            reason = plan?.Reason ?? string.Empty;

            lblDialogTitle.Text = isEn
                ? "Confirm Approval of Re-review Reviewer List"
                : "Xác nhận duyệt danh sách chuyên gia tái phản biện";
            lblNoticeText.Text = isEn
                ? "Notice: Approves the proposed re-review roster. The editor will be authorized to create invitations."
                : "Lưu ý: Xác nhận duyệt danh sách chuyên gia tái phản biện. Biên tập viên sẽ có quyền tạo lời mời.";
            btnConfirm.Text = isEn ? "Confirm Approval" : "Xác nhận duyệt danh sách";
        }
        else if (action == "Return")
        {
            var plan = snapshot.Plan;
            reviewerIds = plan?.ReviewerIds ?? Array.Empty<int>();
            responseDue = plan?.ResponseDue ?? default;
            completionDue = plan?.CompletionDue ?? default;
            reason = draft.Reason ?? string.Empty;

            lblDialogTitle.Text = isEn
                ? "Confirm Returning Reviewer List to Editor"
                : "Xác nhận trả danh sách chuyên gia cho Biên tập viên";
            lblNoticeText.Text = isEn
                ? "Notice: Roster is returned to the editor for adjustment with specified reason."
                : "Lưu ý: Xác nhận trả lại danh sách cho Biên tập viên kèm lý do.";
            btnConfirm.Text = isEn ? "Confirm Return" : "Xác nhận trả Biên tập viên";
        }
        else // "Invite"
        {
            var plan = snapshot.Plan;
            reviewerIds = plan?.ReviewerIds ?? Array.Empty<int>();
            responseDue = plan?.ResponseDue ?? default;
            completionDue = plan?.CompletionDue ?? default;
            reason = plan?.Reason ?? string.Empty;

            lblDialogTitle.Text = isEn
                ? "Confirm Creating Re-review Assignments and Invitations"
                : "Xác nhận tạo phân công và gửi lời mời tái phản biện";
            lblNoticeText.Text = isEn
                ? "Notice: Assignments and invitation requests will be created. Email delivery is pending."
                : "Lưu ý: Tạo phân công và yêu cầu gửi lời mời; chưa xác nhận email đã gửi.";
            btnConfirm.Text = isEn ? "Confirm Invitations" : "Xác nhận tạo lời mời";
        }

        // Render Reviewers Table
        tblReviewers.SuspendLayout();
        var previousLabels = tblReviewers.Controls.Cast<Control>().ToArray();
        tblReviewers.Controls.Clear();
        foreach (var label in previousLabels) label.Dispose();
        tblReviewers.RowStyles.Clear();
        tblReviewers.RowCount = reviewerIds.Count;

        for (int i = 0; i < reviewerIds.Count; i++)
        {
            int reviewerId = reviewerIds[i];
            var candidate = snapshot.Candidates?.FirstOrDefault(c => c.ReviewerId == reviewerId);

            string roleText = i switch
            {
                0 => isEn ? "Primary Reviewer 1:" : "Phản biện 1:",
                1 => isEn ? "Primary Reviewer 2:" : "Phản biện 2:",
                2 => isEn ? "Alternate Reviewer 1:" : "Dự phòng 1:",
                3 => isEn ? "Alternate Reviewer 2:" : "Dự phòng 2:",
                _ => isEn ? $"Reviewer {i + 1}:" : $"Chuyên gia {i + 1}:"
            };

            var lblRole = new Label
            {
                Text = roleText,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 3, 6, 3)
            };

            string name = candidate?.Name ?? (isEn ? "Name unavailable" : "Chưa có tên chuyên gia");
            string extra = string.Empty;
            if (candidate != null)
            {
                var extras = new List<string>();
                if (candidate.PreviousReviewer) extras.Add(isEn ? "Source round reviewer" : "Đã phản biện vòng trước");
                if (!string.IsNullOrWhiteSpace(candidate.Affiliation)) extras.Add(candidate.Affiliation);
                if (extras.Count > 0) extra = " (" + string.Join(" · ", extras) + ")";
            }

            var lblName = new Label
            {
                Text = name + extra,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 3, 0, 3),
                UseMnemonic = false
            };

            tblReviewers.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblReviewers.Controls.Add(lblRole, 0, i);
            tblReviewers.Controls.Add(lblName, 1, i);
        }
        tblReviewers.ResumeLayout(false);
        tblReviewers.PerformLayout();

        // Render Dates
        lblResponseDueValue.Text = responseDue != default ? responseDue.ToString("dd/MM/yyyy") : "—";
        lblCompletionDueValue.Text = completionDue != default ? completionDue.ToString("dd/MM/yyyy") : "—";

        // Render Reason
        if (!string.IsNullOrWhiteSpace(reason))
        {
            lblReasonHeader.Visible = true;
            txtReason.Visible = true;
            txtReason.Text = reason;
        }
        else
        {
            lblReasonHeader.Visible = false;
            txtReason.Visible = false;
            txtReason.Clear();
        }
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Confirm Re-review Assignment · JST HUIT"
            : "Xác nhận phân công tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        lblTitleLabel.Text = isEn ? "Article Title:" : "Tên bản thảo:";
        lblRoundLabel.Text = isEn ? "Review Round:" : "Vòng phản biện:";
        lblReviewersHeader.Text = isEn ? "Reviewer Roster:" : "Danh sách chuyên gia:";
        lblDatesHeader.Text = isEn ? "Expected Deadlines:" : "Thời hạn dự kiến:";
        lblResponseDueLabel.Text = isEn ? "Invitation Response Due:" : "Hạn trả lời:";
        lblCompletionDueLabel.Text = isEn ? "Review Completion Due:" : "Hạn nộp nhận xét:";
        lblReasonHeader.Text = isEn ? "Reason / Comments:" : "Lý do / Căn cứ:";
        btnCancel.Text = isEn ? "Back" : "Quay lại";
    }
    private void Relocalize()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { try { BeginInvoke((Action)Relocalize); } catch (InvalidOperationException) { } return; }
        if (!CanConfirmAssignment()) { InvalidateAssignment(); return; }
        ApplyLocalizedTexts();
        if (_snapshot != null && _draft != null) BindAction(_snapshot, _draft, _action);
        SetAssignmentCommandCaption(); btnConfirm.Enabled = true; ConfigureReadableConfirmation(); FitAssignmentContent();
    }

    private void ConfigureReadableConfirmation()
    {
        UI.Styles.AccountDialogLayout.Button(btnConfirm,true,success:_action=="Approve");
        UI.Styles.AccountDialogLayout.Button(btnCancel);
    }

}
