using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTiepNhanVuViec
{
    private sealed record DropdownItem(string Value, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record DecisionItem(Guid Id, string Kind, string Decision, int ActorId, string ActorName, DateTime AtUtc)
    {
        public override string ToString() => $"{Kind} ({Decision}) - {ActorName} ({AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm})";
    }

    private sealed record AuthorityItem(int Id, string Name, string Email)
    {
        public override string ToString() => $"{Name} ({Email})";
    }

    private sealed record ParticipantItem(int Id, string Name, string Email)
    {
        public override string ToString() => $"{Name} ({Email})";
    }

    private void ConfigureCustomLayout()
    {
        foreach(var flow in new[]{flpEvidenceButtons}) WorkflowFileActionsLayout.Configure(flow);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1020, 720);

        // Apply modern grid styling
        UITheme.ApplyModernGridStyle(dgvAuthors, enableContentSizing: false);
        dgvAuthors.RowTemplate.MinimumHeight = 30;
        dgvAuthors.RowTemplate.Height = 36;
        dgvAuthors.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvActions, enableContentSizing: false);
        dgvActions.RowTemplate.MinimumHeight = 30;
        dgvActions.RowTemplate.Height = 36;
        dgvActions.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistoryImplicated, enableContentSizing: false);
        dgvHistoryImplicated.RowTemplate.MinimumHeight = 30;
        dgvHistoryImplicated.RowTemplate.Height = 36;
        dgvHistoryImplicated.ColumnHeadersHeight = 34;

        foreach (var grid in new[] { dgvAuthors, dgvActions, dgvHistoryImplicated })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                {
                    col.MinimumWidth = col.Name.Contains("Name") ? 180
                        : col.Name.Contains("Email") ? 180
                        : col.Name.Contains("Note") ? 160
                        : 80;
                }
            }
        }

        dgvActions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (DataGridViewColumn col in dgvActions.Columns) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dgvActions.Font = new Font("Segoe UI", 11F);
        dgvActions.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvActions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvActions.RowTemplate.Height = 38;

        flpHeaderButtons.Dock = DockStyle.Top;
        flpEvidenceButtons.WrapContents = false;
        flpLocalEvidenceButtons.WrapContents = false;
        flpHistEvidenceButtons.WrapContents = false;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        lblFooterHint.Dock = DockStyle.Top;
        lblFooterHint.AutoSize = true;

        txtReporterName.MaxLength = 200;
        txtContactInfo.MaxLength = 300;
        txtReportContent.MaxLength = 4000;
        txtVerificationNote.MaxLength = 4000;
        txtSaveNote.MaxLength = 4000;
        txtSubmitNote.MaxLength = 4000;
        txtAssessNote.MaxLength = 4000;

        PopulateDropdownItems();
        SizeChanged += (_, _) => HandleFormResize();

        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;
        pnlHistorySplit.SizeChanged += (_, _) =>
        {
            if (pnlHistorySplit.Height > 360)
                pnlHistorySplit.SplitterDistance = pnlHistorySplit.Height / 2;
        };

        pnlHistDetailScroll.AutoScroll = true;

        foreach (var label in ControlsRecursive(this).OfType<Label>())
            label.UseMnemonic = false;

        HandleFormResize();
    }

    private static System.Collections.Generic.IEnumerable<Control> ControlsRecursive(Control c)
    {
        foreach (Control child in c.Controls)
        {
            yield return child;
            foreach (var descendant in ControlsRecursive(child))
                yield return descendant;
        }
    }

    private void PopulateDropdownItems()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        int prevCaseIdx = cboCaseType.SelectedIndex;
        int prevAssessIdx = cboAssessment.SelectedIndex;

        cboCaseType.Items.Clear();
        cboCaseType.Items.Add(new DropdownItem("Appeal", isEn ? "Decision Appeal" : "Khiếu nại quyết định"));
        cboCaseType.Items.Add(new DropdownItem("Conflict", isEn ? "Authorship / Conflict of Interest" : "Xung đột / tranh chấp"));
        cboCaseType.Items.Add(new DropdownItem("Ethics", isEn ? "Publication Ethics Concern" : "Nghi vấn đạo đức xuất bản"));
        cboCaseType.SelectedIndex = prevCaseIdx >= 0 && prevCaseIdx < cboCaseType.Items.Count ? prevCaseIdx : 1;

        cboAssessment.Items.Clear();
        cboAssessment.Items.Add(new DropdownItem("NeedClarification", isEn ? "Request Clarification Statement" : "Yêu cầu giải trình"));
        cboAssessment.Items.Add(new DropdownItem("ReferInvestigation", isEn ? "Refer to Investigation" : "Chuyển xác minh"));
        cboAssessment.Items.Add(new DropdownItem("ReadyForIndependentDecision", isEn ? "Ready for Independent Decision" : "Đủ hồ sơ trình duyệt"));
        cboAssessment.SelectedIndex = prevAssessIdx >= 0 && prevAssessIdx < cboAssessment.Items.Count ? prevAssessIdx : 0;
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
        foreach (var label in new[] { lblHistMetaInfo, lblHistDetailTitle, lblHistAssessment, lblHistEvidenceInfo, lblNoticeMessage, lblOutcomeMessage, lblErrorMessage, lblRecoveryMessage })
        {
            label.MaximumSize = new Size(Math.Max(300, ClientSize.Width - 60), 0);
        }
        lblFooterHint.MaximumSize = new Size(Math.Max(300, ClientSize.Width - 50), 0);
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var preserved=_bindFresh?null:Draft;
        _rendering = true;
        try
        {
            Text = isEn
                ? "Concern Intake Dossier & Independent Triage"
                : "Tiếp nhận phản ánh";

            // Header buttons
            btnClose.Text = isEn ? "Close" : "Đóng";
            btnReload.Text = isEn ? "Reload" : "Tải lại";
            btnRetry.Text = isEn ? "Retry" : "Thử lại";
            btnCloseFooter.Text = isEn ? "Close" : "Đóng";

            // Tabs
            tabIntakeSource.Text = isEn ? "Intake and Source" : "Thông tin phản ánh";
            tabVerification.Text = isEn ? "Verification and Triage" : "Kiểm tra ban đầu";
            tabHistory.Text = isEn ? "Processing history" : "Lịch sử xử lý";

            // Tab 1: Source Card
            lblSourceCardTitle.Text = isEn
                ? "Manuscript Source and Associated Editorial Decisions:"
                : "Thông tin bài báo";
            lblMetaArticleStatusTitle.Text = isEn ? "Article Workflow Status:" : "Trạng thái bài hiện tại:";
            lblMetaSourceRevisionTitle.Text = isEn ? "Source comparison:" : "Kiểm tra thông tin bài:";
            lblAuthorsTitle.Text = isEn ? "Article Authors and Co-Authors:" : "Tác giả bài báo:";
            colAuthorName.HeaderText = isEn ? "Full Name" : "Họ và tên";
            colAuthorEmail.HeaderText = isEn ? "Email" : "Email";
            lblDecisionsTitle.Text = isEn
                ? "Appealed Editorial Decision (Required if type is Appeal):"
                : "Quyết định bị khiếu nại:";

            // Tab 1: Reporter Card
            lblReporterCardTitle.Text = isEn
                ? "Intake Reporter and Stated Concern Details:"
                : "Nội dung phản ánh";
            lblReporterNameTitle.Text = isEn ? "Reporter / Intake Source Name (3 – 200 chars):" : "Người phản ánh:";
            lblContactInfoTitle.Text = isEn ? "Contact Information (5 – 300 chars):" : "Thông tin liên hệ:";
            lblReportContentTitle.Text = isEn ? "Stated Concern Report Content (20 – 4000 chars):" : "Nội dung phản ánh:";

            // Tab 1: Evidence Card
            lblEvidenceCardTitle.Text = isEn
                ? "Intake Evidence Document (PDF max 30 MB):"
                : "File bằng chứng (PDF, tối đa 30 MB)";
            btnOpenFile.Text = isEn ? "Open PDF" : "Mở PDF";
            btnDownloadFile.Text = isEn ? "Download PDF" : "Tải về";
            lblLocalEvidenceTitle.Text = isEn
                ? "Select New Local Evidence PDF (max 30 MB):"
                : "Thay file bằng chứng:";
            btnBrowseLocalPdf.Text = isEn ? "Browse PDF..." : "Chọn file";
            btnClearLocalPdf.Text = isEn ? "Clear" : "Bỏ chọn";

            // Tab 2: Classification Card
            lblClassificationCardTitle.Text = isEn
                ? "Case Classification and Initial Editor Verification:"
                : "Kiểm tra ban đầu";
            lblCaseTypeTitle.Text = isEn ? "Concern Classification Type:" : "Loại phản ánh:";
            lblVerificationNoteTitle.Text = isEn
                ? "Initial Verification Findings of Editor (20 – 4000 chars):"
                : "Kết quả kiểm tra ban đầu:";

            // Tab 2: Implicated People Card
            lblImplicatedTitle.Text = isEn
                ? "Select Implicated Participants in System:"
                : "Người liên quan:";
            lblImplicatedHint.Text = isEn
                ? "Notice: Selected individuals will be automatically excluded from independent Editor-in-Chief assignment."
                : "Người liên quan không được duyệt hồ sơ này.";

            // Tab 2: Authority Card
            lblAuthorityTitle.Text = isEn
                ? "Assign Independent Editor-in-Chief for Triage:"
                : "Chỉ định Tổng biên tập thẩm định:";

            // Tab 2: Action Card
            lblActionCardTitle.Text = isEn
                ? "Editorial Action on Concern Case Dossier:"
                : "Xử lý phản ánh";
            radSave.Text = isEn ? "Save Evidence Dossier" : "Lưu hồ sơ xác minh";
            radSubmit.Text = isEn ? "Send for investigation" : "Trình hồ sơ thẩm tra";
            radReturn.Text = isEn ? "Request dossier updates" : "Trả hồ sơ yêu cầu xác minh lại";
            radAssess.Text = isEn ? "Record investigation direction" : "Ghi nhận hướng xử lý";

            lblAssessmentTitle.Text = isEn
                ? "Triage and Processing Direction by Independent Editor-in-Chief:"
                : "Hướng xử lý:";
            lblNoteTitle.Text = isEn
                ? "Action Grounds / Directive Note (10 – 4000 chars):"
                : "Căn cứ / Ghi chú:";

            chkAcknowledged.Text = isEn
                ? "I have verified the intake source, evidence documents, and procedural independence"
                : "Tôi đã kiểm tra hồ sơ và bằng chứng";

            // Tab 3: History & Audits
            lblActionsHeader.Text = isEn
                ? "Immutable Actions and Decision Audit Log:"
                : "Lịch sử xử lý hồ sơ:";
            colActAt.HeaderText = isEn ? "Time" : "Thời điểm";
            colActName.HeaderText = isEn ? "Action" : "Thao tác";
            colActActor.HeaderText = isEn ? "Actor" : "Người thực hiện";
            colActRole.HeaderText = isEn ? "Role" : "Vai trò";
            colActNote.HeaderText = isEn ? "Note" : "Ghi chú";

            lblHistDetailTitle.Text = isEn
                ? "Concern dossier at the time of this action:"
                : "Chi tiết lần xử lý";
            lblHistReportTitle.Text = isEn ? "Reported Concern Content at That Time:" : "Nội dung phản ánh lúc đó:";
            lblHistVerificationTitle.Text = isEn ? "Verification Note at That Time:" : "Kết quả kiểm tra:";
            lblHistImplicatedTitle.Text = isEn ? "Implicated Participants Locked at That Time:" : "Người liên quan trong hồ sơ lúc đó:";
            colHistImpName.HeaderText = isEn ? "Full Name" : "Họ và tên";
            colHistImpEmail.HeaderText = isEn ? "Email" : "Email";
            btnOpenFileHistory.Text = isEn ? "Open PDF" : "Mở PDF";
            btnDownloadHistoryFile.Text = isEn ? "Download PDF" : "Tải về";

            lblFooterHint.Text = isEn
                ? ""
                : "";

            PopulateDropdownItems();

            if (_snapshot != null)
            {
                UpdateStageBadge(_snapshot.Stage);
                RenderIntakeSource();
                RenderVerification();
                RenderActionsGrid();
            }

            if(preserved!=null)RestoreInput(preserved);
            UpdateControlPermissions();
            UpdateCounters();
            UpdateFooterButton();
        }
        finally
        {
            _rendering = false;
        }
    }

    private void RestoreInput(ConcernDraft d)
    {
        void Pick(ComboBox box,Func<object,bool> match){box.SelectedIndex=-1;for(int i=0;i<box.Items.Count;i++)if(match(box.Items[i]!)){box.SelectedIndex=i;break;}}
        void PickChoice(QL_TapChi_WinForms.UI.Components.RadioChoiceGroup box,Func<object,bool> match){box.SelectedIndex=-1;for(int i=0;i<box.Items.Count;i++)if(match(box.Items[i]!)){box.SelectedIndex=i;break;}}
        PickChoice(cboCaseType,o=>o is DropdownItem item&&item.Value==d.Type);
        Pick(cboDecisions,o=>o is DecisionItem item&&item.Id==d.DecisionId);
        for(int i=0;i<clbImplicated.Items.Count;i++)if(clbImplicated.Items[i] is ParticipantItem item)clbImplicated.SetItemChecked(i,d.ImplicatedIds.Contains(item.Id));
        PopulateAuthoritiesDropdown();Pick(cboAuthorities,o=>o is AuthorityItem item&&item.Id==d.AuthorityId);
        PickChoice(cboAssessment,o=>o is DropdownItem item&&item.Value==d.Assessment);
        chkAcknowledged.Checked=d.Acknowledged;
    }

    private void UpdateStageBadge(string stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        (string text, Color bg, Color fg) = stage switch
        {
            "Resolved" => (isEn?"CASE RESOLVED":"ĐÃ XỬ LÝ",Color.FromArgb(220,252,231),Color.FromArgb(22,101,52)),
            "NoCase" => (isEn ? "NO CASE OPENED" : "CHƯA TIẾP NHẬN", Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105)),
            "Editing" => (isEn ? "INTAKE IN PROGRESS" : "Biên tập viên ĐANG LẬP HỒ SƠ", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161)),
            "PendingAuthority" => (isEn ? "PENDING INDEPENDENT Editor-in-Chief" : "CHỜ DUYỆT", Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
            "Returned" => (isEn ? "RETURNED FOR REVISION" : "Tổng biên tập TRẢ BỔ SUNG", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
            "AwaitingIndependentResolution" => (isEn ? "TRIAGE RECORDED · HOLD" : "ĐÃ GHI NHẬN HƯỚNG KIỂM TRA · TẠM DỪNG", Color.FromArgb(238, 242, 255), Color.FromArgb(67, 56, 202)),
            _ => (stage, Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105))
        };

        lblStageBadge.Text = text;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        string role = _snapshot?.WorkRole ?? (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "EIC" : "Editor");
        lblRoleBadge.Text = role == "EIC"
            ? (isEn ? "ROLE: INDEPENDENT Editor-in-Chief" : "TỔNG BIÊN TẬP")
            : (isEn ? "ROLE: EDITOR" : "BIÊN TẬP VIÊN");
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        if (_snapshot != null)
        {
            lblArticleCodeAndStatus.Text = isEn
                ? $"{_snapshot.ArticleCode} · Article Status: {_snapshot.Source.ArticleStatus}"
                : $"{_snapshot.ArticleCode} · Trạng thái bài hiện tại: {_snapshot.Source.ArticleStatus}";
            lblArticleTitle.Text = _snapshot.Source.Title;
        }
    }

    private void PopulateAuthoritiesDropdown()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null) return;

        var selectedImplicated = GetSelectedImplicatedIds();
        string caseType = (cboCaseType.SelectedItem as DropdownItem)?.Value ?? "Conflict";
        Guid? appealedDecisionId = (caseType == "Appeal" && cboDecisions.SelectedItem is DecisionItem di) ? di.Id : null;
        int? appealedActorId = appealedDecisionId.HasValue
            ? _snapshot.Source.Decisions.FirstOrDefault(d => d.Id == appealedDecisionId.Value)?.ActorId
            : null;
        string contact = txtContactInfo.Text.Trim().ToLowerInvariant();


        cboAuthorities.Items.Clear();
        foreach (var auth in _snapshot.Authorities)
        {
            // 1. Exclude implicated
            if (selectedImplicated.Contains(auth.Id)) continue;
            // 2. Exclude actor of appealed decision
            if (appealedActorId.HasValue && auth.Id == appealedActorId.Value) continue;
            // 3. Exclude email matching contact
            if (!string.IsNullOrEmpty(contact) && (!string.IsNullOrEmpty(auth.Email) && contact.Contains(auth.Email.ToLowerInvariant()))) continue;

            cboAuthorities.Items.Add(new AuthorityItem(auth.Id, auth.Name, auth.Email));
        }


        int authorityId=GetSelectedAuthorityId();
        cboAuthorities.SelectedIndex=-1;
        for(int index=0;index<cboAuthorities.Items.Count;index++)
            if(cboAuthorities.Items[index] is AuthorityItem item && item.Id==authorityId){cboAuthorities.SelectedIndex=index;break;}
        pnlAuthorityCard.Visible=false;
        lblAuthorityStatus.Text=string.Empty;
        lblAuthorityStatus.Visible=false;
}

    private void RenderIntakeSource()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblMetaArticleStatusValue.Text = _snapshot.Source.ArticleStatus;
        lblMetaSourceRevisionValue.Text = _snapshot.Version==null?(isEn?"Not yet compared":"Chưa lưu đối chiếu"):_snapshot.Source.Revision==_snapshot.Version.Source.Revision?(isEn?"Matches saved source":"Khớp dữ liệu đã lưu"):(isEn?"Source changed":"Thông tin bài đã thay đổi");

        bool sourceChanged = _snapshot.Version != null && _snapshot.Source.Revision != _snapshot.Version.Source.Revision;
        lblMetaSourceRevisionTitle.Visible = lblMetaSourceRevisionValue.Visible = sourceChanged;

        dgvAuthors.Rows.Clear();
        foreach (var author in _snapshot.Source.Authors)
        {
            dgvAuthors.Rows.Add(author.Name, author.Email);
        }

        // Decisions dropdown
        var selectedDecision=GetSelectedDecisionId();
        cboDecisions.Items.Clear();
        foreach (var dec in _snapshot.Source.Decisions)
        {
            cboDecisions.Items.Add(new DecisionItem(dec.Id, dec.Kind, dec.Decision, dec.ActorId, dec.ActorName, dec.AtUtc));
        }

        var requestedDecision=_snapshot.Version?.DecisionId??selectedDecision;
        if (requestedDecision != null)
        {
            for (int i = 0; i < cboDecisions.Items.Count; i++)
            {
                if (cboDecisions.Items[i] is DecisionItem item && item.Id == requestedDecision.Value)
                {
                    cboDecisions.SelectedIndex = i;
                    break;
                }
            }
        }

        // Case type locking
        if (_snapshot.Version != null)
        {
            for (int i = 0; i < cboCaseType.Items.Count; i++)
            {
                if (cboCaseType.Items[i] is DropdownItem item && item.Value == _snapshot.Version.Type)
                {
                    cboCaseType.SelectedIndex = i;
                    break;
                }
            }
            cboCaseType.Enabled = false;
            cboDecisions.Enabled = false;
        }
        else
        {
            cboCaseType.Enabled = true;
            string currentCaseType = (cboCaseType.SelectedItem as DropdownItem)?.Value ?? "Conflict";
            cboDecisions.Enabled = currentCaseType == "Appeal";
        }

        // Evidence server info
        var access = ConcernService.GetPermissions(_snapshot);
        if (_snapshot.Version?.Evidence != null)
        {
            var ev = _snapshot.Version.Evidence;
            lblServerEvidenceInfo.Text = isEn
                ? $"{ev.Name} ({ev.Size / 1024} KB) · Stored on server"
                : $"{ev.Name} ({ev.Size / 1024} KB) · Đã lưu trên hệ thống";
            btnOpenFile.Enabled = access.CanDownloadFile;
            btnDownloadFile.Enabled = access.CanDownloadFile;
        }
        else
        {
            lblServerEvidenceInfo.Text = isEn
                ? "No evidence document stored on server yet."
                : "Chưa có file bằng chứng lưu trên hệ thống.";
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
        }

        // Local PDF row
        UpdateLocalPdfStatus();
    }

    private void UpdateLocalPdfStatus()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (!string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath))
        {
            var fi = new FileInfo(_localPdfPath);
            lblLocalPdfStatus.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "New local file selected" : "File mới chọn trên máy")})";
            btnClearLocalPdf.Enabled = true;
        }
        else
        {
            lblLocalPdfStatus.Text = _snapshot?.Version?.Evidence != null
                ? (isEn ? "Keeping server stored evidence PDF" : "Giữ file bằng chứng đã lưu trên hệ thống")
                : (isEn ? "No local file selected (Required for initial intake)" : "Chọn file PDF để lập hồ sơ.");
            btnClearLocalPdf.Enabled = false;
        }
    }

    private void RenderVerification()
    {
        if (_snapshot == null) return;

        clbImplicated.Items.Clear();
        var savedImplicated = _snapshot.Version?.ImplicatedIds ?? Array.Empty<int>();

        foreach (var p in _snapshot.Participants)
        {
            int idx = clbImplicated.Items.Add(new ParticipantItem(p.Id, p.Name, p.Email));
            if (savedImplicated.Contains(p.Id))
            {
                clbImplicated.SetItemChecked(idx, true);
            }
        }

        PopulateAuthoritiesDropdown();
    }

    private void RenderActionsGrid()
    {
        if (_snapshot == null) return;
        var selected=dgvActions.CurrentRow?.Tag as ConcernAudit;
        dgvActions.Rows.Clear();

        foreach (var audit in _snapshot.Actions)
        {
            int idx = dgvActions.Rows.Add(
                audit.AtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateActionName(audit.Action),
                audit.ActorName,
                audit.Version?.AuthorityId == audit.ActorId ? (LanguageService.CurrentLanguage=="en"?"Editor-in-Chief":"Tổng biên tập") : (LanguageService.CurrentLanguage=="en"?"Editor":"Biên tập viên"),
                audit.Note
            );
            dgvActions.Rows[idx].Tag = audit;
        }

        if (dgvActions.Rows.Count > 0)
        {
            dgvActions.ClearSelection();dgvActions.CurrentCell=null;
            if(selected!=null)foreach(DataGridViewRow row in dgvActions.Rows)if(row.Tag is ConcernAudit audit&&audit.AtUtc==selected.AtUtc&&audit.Action==selected.Action&&audit.Version.Id==selected.Version.Id)dgvActions.CurrentCell=row.Cells[0];
            RenderHistoryDetails(dgvActions.CurrentRow?.Tag as ConcernAudit);
        }
        else
        {
            RenderHistoryDetails(null);
        }
    }

    private void RenderHistoryDetails(ConcernAudit? audit)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (audit == null || audit.Version == null)
        {
            lblHistMetaInfo.Text = "—";
            txtHistReport.Text = string.Empty;
            txtHistVerificationNote.Text = string.Empty;
            lblHistAssessment.Text = isEn ? "Triage Direction: —" : "Hướng thẩm tra: —";
            lblHistEvidenceInfo.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
            dgvHistoryImplicated.Rows.Clear();
            return;
        }

        var v = audit.Version;
        lblHistMetaInfo.Text = isEn
            ? $"Version #{v.Number} · Saved by {v.EditorName} at {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · State: {StageName(v.State,isEn)}"
            : $"Phiên bản #{v.Number} · Lưu bởi {v.EditorName} lúc {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · Trạng thái: {StageName(v.State,isEn)}";

        lblHistMetaInfo.Text += $"\n{v.Source.Title} · {v.Source.ArticleStatus}\n{TypeName(v.Type,isEn)} · {v.Reporter} ({v.Contact})\n{v.AuthorityName}\n{string.Join("; ",v.Source.Authors.Select(a=>a.Name+" ("+a.Email+")"))}\n{audit.Note}\n{v.SubmissionNote}\n{v.AssessmentNote}";
        if(v.DecisionId is Guid decisionId&&v.Source.Decisions.FirstOrDefault(d=>d.Id==decisionId) is {} dec)lblHistMetaInfo.Text+=$"\n{dec.Decision} · {dec.ActorName} · {dec.AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm}";
        txtHistReport.Text = v.Report;
        txtHistVerificationNote.Text = v.VerificationNote;

        lblHistAssessment.Text = isEn
            ? $"Triage Direction: {TranslateAssessment(v.Assessment, true)}"
            : $"Hướng thẩm tra: {TranslateAssessment(v.Assessment, false)}";

        var access = ConcernService.GetPermissions(_snapshot);
        if (v.Evidence != null)
        {
            lblHistEvidenceInfo.Text = $"{v.Evidence.Name} ({v.Evidence.Size / 1024} KB)";
            btnOpenFileHistory.Enabled = access.CanDownloadFile;
            btnDownloadHistoryFile.Enabled = access.CanDownloadFile;
        }
        else
        {
            lblHistEvidenceInfo.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
        }

        dgvHistoryImplicated.Rows.Clear();
        if (v.ImplicatedPeople != null)
        {
            foreach (var p in v.ImplicatedPeople)
            {
                dgvHistoryImplicated.Rows.Add(p.Name, p.Email);
            }
        }
    }

    private void UpdateCounters()
    {
        lblReportCounter.Text = $"{txtReportContent.Text.Length} / 4000";
        lblVerificationNoteCounter.Text = $"{txtVerificationNote.Text.Length} / 4000";
        lblNoteCounter.Text = $"{GetSelectedNote().Length} / 4000";
    }

    private void UpdateControlPermissions()
    {
        if (_snapshot == null){foreach(var box in new[]{txtReporterName,txtContactInfo,txtReportContent,txtVerificationNote,txtSaveNote,txtSubmitNote,txtAssessNote})box.ReadOnly=true;foreach(var combo in new Control[]{cboCaseType,cboDecisions,cboAuthorities,cboAssessment})combo.Enabled=false;clbImplicated.Enabled=false;chkAcknowledged.Enabled=false;btnBrowseLocalPdf.Enabled=btnClearLocalPdf.Enabled=btnOpenFile.Enabled=btnDownloadFile.Enabled=btnOpenFileHistory.Enabled=btnDownloadHistoryFile.Enabled=false;return;}
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = ConcernService.GetPermissions(_snapshot);

        bool isLocked = _busy || _recovery != ConcernRecovery.None || tabControl.SelectedTab == tabHistory;
        bool isDirty = IsDirtyComparedToSavedVersion();

        // Radios
        radSave.Enabled = access.CanSave && !isLocked;
        radSubmit.Enabled = access.CanSubmit && !isLocked && !isDirty && cboAuthorities.Items.Count > 0;
        radReturn.Enabled = access.CanReturn && !isLocked;
        radAssess.Enabled = access.CanAssess && !isLocked;
        radSave.Visible=access.CanSave;radSubmit.Visible=access.CanSubmit;radReturn.Visible=access.CanReturn;radAssess.Visible=access.CanAssess;

        // Auto select available action if none selected
        if (!_rendering && !isLocked && !ConcernService.Permitted(_snapshot,GetSelectedAction()))
        {
            if (radSave.Enabled) radSave.Checked = true;
            else if (radSubmit.Enabled) radSubmit.Checked = true;
            else if (radReturn.Enabled) radReturn.Checked = true;
            else if (radAssess.Enabled) radAssess.Checked = true;
        }

        // Visible note textbox switching
        txtSaveNote.Visible = radSave.Checked;
        txtSubmitNote.Visible = radSubmit.Checked;
        txtAssessNote.Visible = radReturn.Checked || radAssess.Checked;

        // Assessment section
        pnlAssessmentSection.Visible = radAssess.Checked;

        // Editable fields
        bool canEditIntake = access.CanSave && !isLocked;
        txtReporterName.ReadOnly = !canEditIntake;
        txtContactInfo.ReadOnly = !canEditIntake;
        txtReportContent.ReadOnly = !canEditIntake;
        txtVerificationNote.ReadOnly = !canEditIntake;
        btnBrowseLocalPdf.Enabled = canEditIntake;
        btnClearLocalPdf.Enabled = canEditIntake && !string.IsNullOrEmpty(_localPdfPath);
        clbImplicated.Enabled = canEditIntake;
        cboAuthorities.Enabled = canEditIntake;

        cboCaseType.Enabled=canEditIntake&&_snapshot.Version==null;cboDecisions.Enabled=cboCaseType.Enabled&&GetSelectedCaseType()=="Appeal";cboAssessment.Enabled=!isLocked&&access.CanAssess&&radAssess.Checked;
        foreach(var box in new[]{txtSaveNote,txtSubmitNote,txtAssessNote})box.ReadOnly=isLocked||!ConcernService.Permitted(_snapshot,GetSelectedAction());
        bool download=!isLocked&&access.CanDownloadFile;
        btnOpenFile.Enabled=btnDownloadFile.Enabled=download&&_snapshot.Version?.Evidence!=null;
        btnOpenFileHistory.Enabled=btnDownloadHistoryFile.Enabled=download&&dgvActions.CurrentRow?.Tag is ConcernAudit;
        // Banners & Dirty Notice
        if (isDirty && access.CanSave && _snapshot.Version != null)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Dossier details have unsaved modifications. Please save evidence before submitting to Editor-in-Chief."
                : "Lưu thay đổi trước khi trình duyệt.";
        }
        else if (_snapshot.Version != null && _snapshot.Source.Revision != _snapshot.Version.Source.Revision)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: The article source has been updated since this dossier version was saved."
                : "Thông tin bài báo đã thay đổi. Kiểm tra lại trước khi tiếp tục.";
        }
        else if (_snapshot.Stage == "AwaitingIndependentResolution")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Independent triage direction has been recorded. The manuscript remains on hold pending independent resolution ."
                : "Đã lưu hướng xử lý. Bài vẫn đang tạm dừng.";
        }
        else
        {
            pnlNoticeBanner.Visible = false;
        }

        // Recovery Banner
        pnlRecoveryBanner.Visible = _recovery != ConcernRecovery.None;
        btnRetry.Visible=_recovery==ConcernRecovery.RetryPending;
        btnRetry.Enabled=!_busy&&_recovery==ConcernRecovery.RetryPending;
        if(_recovery==ConcernRecovery.ReloadRequired)lblRecoveryMessage.Text=isEn?"The dossier changed. Close and reopen the dossier before a new action.":"Hồ sơ đã thay đổi. Đóng và mở lại hồ sơ trước khi thao tác mới.";
        if (_recovery == ConcernRecovery.RetryPending)
        {
            lblRecoveryMessage.Text = isEn
                ? "An operation is pending retry due to uncertain outcome. Please click Retry."
                : "Chưa xác nhận được kết quả. Bấm “Thử lại” để kiểm tra.";
            btnRetry.Enabled = !_busy;
        }

        chkAcknowledged.Enabled = (radSave.Checked || radSubmit.Checked || radReturn.Checked || radAssess.Checked) && !isLocked;
    }

    private void UpdateFooterButton()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        lblFooterHint.Text=tabControl.SelectedTab==tabHistory?(isEn?"Viewing a saved historical dossier. Return to the current version to continue.":"Đang xem hồ sơ đã đóng. Mở lại hồ sơ hiện tại để xử lý."):_snapshot?.Access.BlockReason??(isEn?"Review the dossier and acknowledge the current action.":"");
        btnExecute.Text = action switch
        {
            "Save" => isEn ? "Save Evidence Dossier" : "Lưu",
            "Submit" => isEn ? "Send for investigation" : "Gửi thẩm tra",
            "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
            "Assess" => isEn ? "Record investigation direction" : "Ghi nhận hướng xử lý",
            _ => isEn ? "Execute" : "Thực hiện"
        };

        if (_busy || _recovery != ConcernRecovery.None || tabControl.SelectedTab == tabHistory || string.IsNullOrEmpty(action))
        {
            btnExecute.Enabled = false;
            return;
        }

        var access = ConcernService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit && !IsDirtyComparedToSavedVersion() && cboAuthorities.Items.Count > 0,
            "Return" => access.CanReturn,
            "Assess" => access.CanAssess,
            _ => false
        };

        btnExecute.Enabled = permitted;
    }

    private static string StageName(string value,bool en)=>value switch{"Editing"=>en?"Editing":"Đang lập hồ sơ","PendingAuthority"=>en?"Pending independent authority":"Chờ duyệt","Returned"=>en?"Returned":"Đã trả bổ sung","AwaitingIndependentResolution"=>en?"Awaiting independent resolution":"Chờ xử lý",_=>value};
    private static string TypeName(string value,bool en)=>value switch{"Appeal"=>en?"Decision appeal":"Khiếu nại quyết định","Conflict"=>en?"Conflict":"Xung đột/tranh chấp","Ethics"=>en?"Ethics concern":"Nghi vấn đạo đức",_=>value};
    private static string TranslateActionName(string action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return action switch
        {
            "Save" => isEn ? "Save Evidence" : "Lưu",
            "Submit" => isEn ? "Submit to Editor-in-Chief" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
            "Assess" => isEn ? "Record Assessment" : "Ghi hướng thẩm tra",
            _ => action
        };
    }

    private static string TranslateAssessment(string? assessment, bool isEn) => assessment switch
    {
        "NeedClarification" => isEn ? "Request Clarification Statement" : "Yêu cầu giải trình",
        "ReferInvestigation" => isEn ? "Refer to Investigation" : "Chuyển xác minh",
        "ReadyForIndependentDecision" => isEn ? "Ready for Independent Decision" : "Đủ hồ sơ trình duyệt",
        _ => assessment ?? "—"
    };
}

