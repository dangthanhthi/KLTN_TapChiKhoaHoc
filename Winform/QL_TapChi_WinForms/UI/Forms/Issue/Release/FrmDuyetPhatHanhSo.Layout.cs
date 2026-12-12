using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmDuyetPhatHanhSo
{
    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1020, 720);

        // Apply grid styles
        UITheme.ApplyModernGridStyle(dgvArticles, enableContentSizing: false);
        dgvArticles.RowTemplate.MinimumHeight = 30;
        dgvArticles.RowTemplate.Height = 36;
        dgvArticles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvFindings, enableContentSizing: false);
        dgvFindings.RowTemplate.MinimumHeight = 30;
        dgvFindings.RowTemplate.Height = 36;
        dgvFindings.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvActions, enableContentSizing: false);
        dgvActions.RowTemplate.MinimumHeight = 30;
        dgvActions.RowTemplate.Height = 36;
        dgvActions.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistoryArticles, enableContentSizing: false);
        dgvHistoryArticles.RowTemplate.MinimumHeight = 30;
        dgvHistoryArticles.RowTemplate.Height = 36;
        dgvHistoryArticles.ColumnHeadersHeight = 34;

        foreach (var grid in new[] { dgvArticles, dgvFindings, dgvActions, dgvHistoryArticles })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                {
                    col.MinimumWidth = col.Name.Contains("Title") ? 200
                        : col.Name.Contains("Doi") ? 140
                        : col.Name.Contains("Note") ? 160
                        : 80;
                }
            }
        }

        flpHeaderButtons.Dock = DockStyle.Top;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        lblFooterHint.Dock = DockStyle.Top;
        lblFooterHint.AutoSize = true;

        pnlArticlesHeader.AutoSize=true;pnlArticlesHeader.AutoSizeMode=AutoSizeMode.GrowAndShrink;
        flpArtButtons.Dock=DockStyle.Top;flpArtButtons.FlowDirection=FlowDirection.LeftToRight;
        lblArticlesTitle.Dock=DockStyle.Top;
        flpDossierToggle.Dock=DockStyle.Top;
        pnlHistorySplit.SizeChanged+=(_,_)=>{if(pnlHistorySplit.Height>300)pnlHistorySplit.SplitterDistance=pnlHistorySplit.Height/2;};
        pnlHistoryDetailCard.AutoScroll=true;
        dgvHistoryArticles.Dock=DockStyle.Top;dgvHistoryArticles.Height=180;
        flpHistoryActions.Dock=DockStyle.Top;flpHistoryActions.AutoSize=true;
        Resize+=(_,_)=>HandleFormResize();
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        if(pnlHistoryDetailCard.Width>100){lblHistActionNote.MaximumSize=new Size(pnlHistoryDetailCard.ClientSize.Width-40,0);lblHistDetailTitle.MaximumSize=new Size(pnlHistoryDetailCard.ClientSize.Width-40,0);}
        if(pnlHistorySplit.Height>400)pnlHistorySplit.SplitterDistance=pnlHistorySplit.Height/2;
        if (pnlHeader.Width > 280)
        {
            lblIssueTitle.MaximumSize = new Size(Math.Max(200, pnlHeader.ClientSize.Width - 220), 0);
        }
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Journal Issue Release & Editorial Approval"
            : "Duyệt và phát hành số tạp chí";

        // Header buttons
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // Tabs
        tabDossier.Text = isEn ? "Issue Contents" : "Nội dung số báo";
        tabVerification.Text = isEn ? "Verification and Findings" : "Kiểm tra và lưu ý";
        tabHistory.Text = isEn ? "Submission History and Audits" : "Lịch sử gửi duyệt";

        // Tab 1: Dossier Card
        lblDossierHeader.Text = isEn
            ? "Closed Issue Composition Dossier:"
            : "Hồ sơ đã lưu để gửi duyệt:";
        radSubmissionDossier.Text = isEn
            ? "Submitted Dossier (Editor-in-Chief Current Review)"
            : "Hồ sơ gửi Tổng biên tập duyệt";
        radCurrentDossier.Text = isEn
            ? "Active Issue Preparation (Editor Draft)"
            : "Bản Biên tập viên đang chuẩn bị";

        lblMetaDossierVersionTitle.Text = isEn ? "Dossier Version:" : "Phiên bản hồ sơ:";
        lblMetaSubmissionInfoTitle.Text = isEn ? "Submission Details:" : "Thông tin gửi duyệt:";
        lblMetaDecisionInfoTitle.Text = isEn ? "Editor-in-Chief Decision:" : "Quyết định Tổng biên tập:";
        lblMetaPublicationInfoTitle.Text = isEn ? "Publication Status:" : "Tình trạng xuất bản:";
        lblDossierNoteTitle.Text = isEn ? "Internal Procedural Note:" : "Ghi chú nội bộ:";

        // Articles Card
        lblArticlesTitle.Text = isEn
            ? "Articles in Selected Dossier:"
            : "Bài trong số:";
        btnOpenFile.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadFile.Text = isEn ? "Download PDF" : "Tải về";

        colArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colArtTitle.HeaderText = isEn ? "Article Title" : "Tiêu đề bài báo";
        colArtPages.HeaderText = isEn ? "Pages" : "Trang";
        colArtDoi.HeaderText = isEn ? "DOI Code" : "Mã DOI";
        colArtDoiState.HeaderText = isEn ? "DOI Status" : "Trạng thái DOI";
        colArtPdf.HeaderText = isEn ? "Proof File" : "Bản in thử";

        // Action Card
        lblActionCardTitle.Text = isEn
            ? "Editorial Action on Current Issue Dossier:"
            : "Xử lý hồ sơ:";
        radSubmit.Text = isEn ? "Send for approval" : "Trình Tổng biên tập duyệt phát hành";
        radApprove.Text = isEn ? "Approve Release" : "Duyệt phát hành";
        radPublish.Text = isEn ? "Publish Issue" : "Phát hành số";
        radReturn.Text = isEn ? "Request dossier updates" : "Trả hồ sơ yêu cầu điều chỉnh";

        lblNoteTitle.Text = isEn
            ? "Internal Grounds and Decision Note (10 – 2000 chars):"
            : "Ý kiến xử lý nội bộ:";

        // Tab 2: Findings Card
        lblFindingsHeader.Text = isEn
            ? "Issue Integrity Checks and Procedural Findings:"
            : "Kết quả kiểm tra trước phát hành";
        colFindCode.HeaderText = isEn ? "Category" : "Phân loại";
        colFindArticle.HeaderText = isEn ? "Related Article" : "Bài liên quan";
        colFindMessage.HeaderText = isEn ? "Finding Message" : "Nội dung cần kiểm tra";

        // Tab 3: History & Audits
        lblActionsHeader.Text = isEn
            ? "Immutable Editorial Decision Audits:"
            : "Lịch sử xử lý";
        colActAt.HeaderText = isEn ? "Time" : "Thời điểm";
        colActName.HeaderText = isEn ? "Action" : "Thao tác";
        colActActor.HeaderText = isEn ? "Actor" : "Người thực hiện";
        colActRole.HeaderText = isEn ? "Role" : "Vai trò";
        colActNote.HeaderText = isEn ? "Decision Note" : "Ghi chú";

        lblHistDetailTitle.Text = isEn
            ? "Articles in the saved dossier:"
            : "Chi tiết thành phần hồ sơ tại thời điểm quyết định:";
        colHistArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colHistArtTitle.HeaderText = isEn ? "Article Title" : "Tiêu đề bài báo";
        colHistArtPages.HeaderText = isEn ? "Pages" : "Trang";
        colHistArtDoi.HeaderText = isEn ? "DOI Code" : "Mã DOI";
        btnOpenFileHistory.Text = isEn ? "Open Selected PDF" : "Mở PDF bài đã chọn";
        btnDownloadHistoryFile.Text = isEn ? "Download Selected PDF" : "Tải PDF bài đã chọn";

        // Footer
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";

        UpdateVerificationCheckboxText();
        UpdateCounters();

        if (_snapshot != null)
        {
            UpdateHeaderInfo();
            UpdateStageBadge();
            UpdateControlPermissions();
            RenderDossier();
            RenderFindingsGrid();
            RenderActionsGrid();
            RenderHistoryDetails();
        }

        UpdateFooterButton();
    }

    private void UpdateVerificationCheckboxText()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        chkContentsChecked.Text = action switch
        {
            "Submit" => isEn
                ? "I have verified all articles, page numbering continuity, DOIs, and galley proofs"
                : "Đã đối chiếu đầy đủ thành phần số báo, phân trang liên tục, mã DOI và PDF bản in thử",
            "Return" => isEn
                ? "I have reviewed and confirmed the grounds for returning this dossier to the Editor"
                : "Đã kiểm tra lý do và yêu cầu chỉnh sửa gửi Biên tập viên",
            "Approve" => isEn
                ? "I have reviewed the closed submission dossier and approved release (not yet published)"
                : "Tôi đã kiểm tra và đồng ý hồ sơ phát hành",
            "Publish" => isEn
                ? "I confirm the planned publication date and authorize public release of this issue"
                : "Đã kiểm tra thời điểm và xác nhận công bố phát hành số báo ra công chúng",
            _ => isEn
                ? "I have reviewed and confirmed the contents of this dossier"
                : "Đã rà soát và xác nhận nội dung bộ hồ sơ này"
        };
    }

    private void UpdateCounters()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblNoteCounter.Text = $"{txtActionNote.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
    }

    private string TranslateStage(string? stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return stage switch
        {
            "Draft" => isEn ? "Draft Preparation" : "Chuẩn bị",
            "Pending" => isEn ? "Pending Editor-in-Chief Review" : "Chờ Tổng biên tập duyệt",
            "Approved" => isEn ? "Release Approved (Unpublished)" : "Đã duyệt, chưa công bố",
            "Returned" => isEn ? "Changes Requested" : "Yêu cầu bổ sung",
            "Published" => isEn ? "Published" : "Đã phát hành",
            _ => stage ?? "—"
        };
    }

    private string TranslateAction(string? action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return action switch
        {
            "Submit" => isEn ? "Send for approval" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
            "Approve" => isEn ? "Approve Release" : "Duyệt phát hành",
            "Publish" => isEn ? "Publish Issue" : "Phát hành số",
            "Schedule" => isEn ? "Schedule publication" : "Hẹn phát hành",
            _ => action ?? "—"
        };
    }

    private string TranslateDoiState(string? state)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return state switch
        {
            "Verified" => isEn ? "Assigned" : "Đã gán",
            "Pending" => isEn ? "Assigned" : "Đã gán",
            "Failed" => isEn ? "Assigned; registry not confirmed" : "Đã nhập DOI, chưa xác nhận đăng ký",
            "Superseded" => isEn ? "Superseded" : "Đã thay thế",
            "Unassigned" => isEn ? "Unassigned" : "Chưa cấp",
            _ => state ?? "—"
        };
    }

    private string TranslateFindingCode(string? code)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return code switch
        {
            "Empty" => isEn ? "No Articles" : "Thiếu bài",
            "Proof" => isEn ? "Galley Proof" : "Chế bản",
            "MissingPages" => isEn ? "Missing Pages" : "Thiếu trang",
            "Doi" => isEn ? "Missing or invalid DOI" : "DOI thiếu hoặc sai định dạng",
            "DuplicateDoi" => isEn ? "Duplicate DOI" : "Trùng DOI",
            "InvalidPages" => isEn?"Invalid pages":"Trang không hợp lệ",
            "PageSequence" => isEn?"Page sequence":"Trang chưa liên tục",
            "PageOverlap" => isEn ? "Page Overlap" : "Các bài trùng số trang",
            "PageGap" => isEn ? "Page Gap" : "Thiếu số trang giữa các bài",
            "SourceChanged" => isEn ? "Source Changed" : "Nguồn đã thay đổi",
            "NotDue" => isEn ? "Planned Date in Future" : "Chưa đến ngày dự kiến",
            _ => code ?? "—"
        };
    }

    private void UpdateHeaderInfo()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblIssueTitle.Text = isEn
            ? $"Issue: {_snapshot.Title}"
            : $"Số tạp chí: {_snapshot.Title}";

        var currentOrSub = GetActiveDossierContents();
        string plannedStr = currentOrSub?.PlannedDate.HasValue == true
            ? (isEn ? $" · Planned: {currentOrSub.PlannedDate:dd/MM/yyyy}" : $" · Ngày dự kiến: {currentOrSub.PlannedDate:dd/MM/yyyy}")
            : "";

        int vol = currentOrSub?.Volume ?? 0;
        int num = currentOrSub?.IssueNumber ?? 0;
        int year = currentOrSub?.Year ?? 0;

        lblIssueMeta.Text = currentOrSub == null
            ? (isEn ? "Issue contents have not been saved." : "Chưa lưu hồ sơ nội dung số.")
            : isEn
            ? $"Volume {vol}, Issue {num} ({year}){plannedStr}"
            : $"Tập {vol}, Số {num} ({year}){plannedStr}";
    }

    private void UpdateStageBadge()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        string stageText = TranslateStage(_snapshot.Stage);
        bool oldPublished=IssueWorkflowPolicy.GetStage(_snapshot.Status)==IssueWorkflowStage.Published&&_snapshot.Submission==null;
        lblStageBadge.Text = oldPublished?(isEn?"Published":"Đã xuất bản"):stageText;

        switch (_snapshot.Stage)
        {
            case "Pending":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Approved":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Returned":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Published":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            default:
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
        }

        lblStatusBadge.Text = isEn ? $"STATUS: {_snapshot.Status.ToUpperInvariant()}" : $"TRẠNG THÁI: {_snapshot.Status.ToUpperInvariant()}";
        lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
        lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        string role = _snapshot.WorkRole;
        lblRoleBadge.Text = role == "Editor" ? "Biên tập viên" : role == "EIC" ? "Tổng biên tập" : role;
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
    }

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        var access = IssueReleaseService.GetPermissions(_snapshot);

        // Radio enablement
        bool canOperate = !_busy && _recovery == IssueReleaseRecovery.None && tabControl.SelectedTab!=tabHistory;

        radSubmit.Enabled = canOperate && access.CanSubmit;
        radReturn.Enabled = canOperate && access.CanReturn;
        radApprove.Enabled = canOperate && access.CanApprove;
        radPublish.Enabled = canOperate && (access.CanPublish || access.CanSchedule);
        radPublish.Text = access.CanSchedule ? (isEn ? "Schedule publication" : "Hẹn phát hành") : (isEn ? "Publish Issue" : "Phát hành số");
        radSubmit.Visible=access.CanSubmit;radReturn.Visible=access.CanReturn;radApprove.Visible=access.CanApprove;radPublish.Visible=access.CanPublish || access.CanSchedule;

        // Auto-select preferred action if current selection is not enabled
        string selectedAction = GetSelectedAction();
        bool selectedEnabled = selectedAction switch
        {
            "Submit" => radSubmit.Enabled,
            "Return" => radReturn.Enabled,
            "Approve" => radApprove.Enabled,
            "Publish" or "Schedule" => radPublish.Enabled,
            _ => false
        };

        if (!selectedEnabled && canOperate && !_rendering)
        {
            // Preselect only when a single action is possible; with a real choice the user picks explicitly.
            var actionRadios = new[] { radPublish, radApprove, radSubmit, radReturn };
            var enabledActions = actionRadios.Where(r => r.Enabled).ToArray();
            if (enabledActions.Length == 1) enabledActions[0].Checked = true;
            else foreach (var radio in actionRadios) radio.Checked = false;
        }

        bool hasAnyAction = access.CanSubmit || access.CanReturn || access.CanApprove || access.CanPublish || access.CanSchedule;
        chkContentsChecked.Enabled=canOperate && hasAnyAction;
        txtActionNote.ReadOnly=!(canOperate && hasAnyAction);
        btnRetry.Enabled=!_busy && _recovery==IssueReleaseRecovery.RetryPending;
        radCurrentDossier.Enabled=radSubmissionDossier.Enabled=canOperate;
        pnlActionCard.Visible = hasAnyAction;

        // Recovery / Notice Banners
        if (_recovery == IssueReleaseRecovery.RetryPending)
        {
            pnlRecoveryBanner.Visible = true;
            btnRetry.Visible = true;
            lblRecoveryMessage.Text = isEn
                ? "A command confirmation is pending from the server. Click Retry to re-verify safely."
                : "Chưa rõ kết quả thao tác. Bấm Thử lại để kiểm tra yêu cầu trước.";
        }
        else if (_recovery == IssueReleaseRecovery.ReloadRequired)
        {
            pnlRecoveryBanner.Visible = true;
            btnRetry.Visible = false;
            lblRecoveryMessage.Text = isEn
                ? "Dossier or session generation has changed. Close and reopen the dossier before continuing."
                : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.";
        }
        else
        {
            pnlRecoveryBanner.Visible = false;
        }

        // Informational notice banner
        pnlNoticeBanner.Visible = false;
        if(_snapshot!=null&&IssueWorkflowPolicy.GetStage(_snapshot.Status)==IssueWorkflowStage.Published&&_snapshot.Submission==null)
        {
            pnlNoticeBanner.Visible=true;lblNoticeMessage.Text=isEn?"Published issue. No saved release dossier is available for this issue.":"Số đã xuất bản. Chưa có hồ sơ phát hành được lưu cho số này.";
        }
        else if (_snapshot?.Stage == "Approved")
        {
            pnlNoticeBanner.Visible = true;
            var cur = _snapshot.Submission?.Contents ?? _snapshot.CurrentContents;
            if (_snapshot.ScheduledAtUtc.HasValue)
            {
                lblNoticeMessage.Text = isEn ? $"Publication scheduled for {_snapshot.ScheduledAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}." : $"Đã hẹn phát hành lúc {_snapshot.ScheduledAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}.";
            }
            else if (cur?.PlannedDate.HasValue == true && cur.PlannedDate.Value > TimeZoneHelper.VietnamNow)
            {
                lblNoticeMessage.Text = isEn
                    ? $"Notice: Release is approved, but Planned Publication Date is {cur.PlannedDate:dd/MM/yyyy}. Publishing is blocked until that date."
                    : $"Lưu ý: Số báo đã được duyệt phát hành, nhưng ngày dự kiến là {cur.PlannedDate:dd/MM/yyyy}. Tổng biên tập có thể chọn Hẹn phát hành.";
            }
            else
            {
                lblNoticeMessage.Text = isEn
                    ? "Notice: Release is approved. The issue is NOT yet published to the public. Execute 'Publish Issue' to release."
                    : "Số đã được duyệt nhưng chưa công bố. Tổng biên tập bấm 'Phát hành số' để công bố.";
            }
        }
        else if (_snapshot?.Stage == "Returned" && _snapshot?.WorkRole == "Editor")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: Editor-in-Chief returned this dossier for revision. Update composition in Issue Preparation, verify sources, and submit a new dossier."
                : "Tổng biên tập yêu cầu chỉnh sửa hồ sơ. Biên tập viên sửa ở màn Chuẩn bị số, kiểm tra nguồn và gửi duyệt lại.";
        }

        // Toggle row visibility in dossier card
        bool hasSubmission = _snapshot?.Submission != null;
        bool hasCurrent = _snapshot?.CurrentContents != null;
        pnlDossierToggleRow.Visible = hasSubmission && hasCurrent && _snapshot?.Stage == "Returned";

        if (!pnlDossierToggleRow.Visible)
        {
            if (hasSubmission) radSubmissionDossier.Checked = true;
            else if (hasCurrent) radCurrentDossier.Checked = true;
        }

        UpdateFooterButton();
    }

    private void UpdateFooterButton()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        btnExecute.Text = action switch
        {
            "Submit" => isEn ? "Send for approval" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
            "Approve" => isEn ? "Approve Release" : "Duyệt phát hành",
            "Publish" => isEn ? "Publish Issue" : "Phát hành số báo",
            "Schedule" => isEn ? "Schedule publication" : "Hẹn phát hành",
            _ => isEn ? "Choose an action" : "Chọn cách xử lý"
        };

        if (tabControl.SelectedTab == tabHistory)
        {
            btnExecute.Enabled = false;
            lblFooterHint.Text = isEn
                ? "Viewing immutable history audit log. Switch to 'Issue Dossier' tab to execute current actions."
                : "Đang xem lịch sử. Chuyển sang “Nội dung số báo” để xử lý.";
            return;
        }

        var access = _snapshot == null ? new IssueReleaseAccess(false, false, false, false, false, false, null) : IssueReleaseService.GetPermissions(_snapshot);
        bool canAct = action switch
        {
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Approve" => access.CanApprove,
            "Publish" => access.CanPublish,
            "Schedule" => access.CanSchedule,
            _ => false
        };

        bool canOperate = !_busy && _recovery == IssueReleaseRecovery.None;
        btnExecute.Enabled = canOperate && canAct && pnlActionCard.Visible && ViewingActionDossier;

        if (!pnlActionCard.Visible)
        {
            lblFooterHint.Text = isEn
                ? "No pending editorial actions available for your current role on this dossier."
                : "Hiện bạn chỉ có thể xem hồ sơ này.";
        }
        else if (_recovery != IssueReleaseRecovery.None)
        {
            lblFooterHint.Text = isEn
                ? "The previous result still needs checking. Click Retry before starting another action."
                : "Chưa xác nhận được kết quả thao tác trước. Kiểm tra lại trước khi tiếp tục.";
        }
        else
        {
            lblFooterHint.Text = isEn
                ? "Verify the dossier contents and confirmation checkbox before executing."
                : "Vui lòng kiểm tra kỹ bộ hồ sơ và đánh dấu xác nhận trước khi thực hiện.";
        }
    }

    private bool ViewingActionDossier => GetSelectedAction()=="Submit" ? radCurrentDossier.Checked : !radCurrentDossier.Checked;

    private IssuePreparationVersion? GetActiveDossierContents()
    {
        if (_snapshot == null) return null;
        if (radCurrentDossier.Checked && _snapshot.CurrentContents != null)
            return _snapshot.CurrentContents;
        return _snapshot.Submission?.Contents ?? _snapshot.CurrentContents;
    }

    private void RenderDossier()
    {
        if (_snapshot == null)
        {
            lblMetaDossierVersionValue.Text = "—";
            lblMetaSubmissionInfoValue.Text = "—";
            lblMetaDecisionInfoValue.Text = "—";
            lblMetaPublicationInfoValue.Text = "—";
            txtSubmissionNote.Text = string.Empty;
            dgvArticles.Rows.Clear();
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        var contents = GetActiveDossierContents();

        if (contents != null)
        {
            lblMetaDossierVersionValue.Text = isEn
                ? $"Ver #{contents.Number} (Editor: {contents.EditorName}, {contents.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm})"
                : $"Phiên bản #{contents.Number} (Biên tập viên: {contents.EditorName}, lưu lúc {contents.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm})";
        }
        else
        {
            lblMetaDossierVersionValue.Text = "—";
        }

        if (_snapshot.Submission != null)
        {
            var sub = _snapshot.Submission;
            lblMetaSubmissionInfoValue.Text = isEn
                ? $"Submission #{sub.Number} by {sub.EditorName} at {sub.SubmittedUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} · State: {TranslateStage(sub.State)}"
                : $"Lần gửi duyệt #{sub.Number} bởi {sub.EditorName} lúc {sub.SubmittedUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} · Trạng thái: {TranslateStage(sub.State)}";

            if (sub.DecisionActorId.HasValue && sub.DecisionUtc.HasValue)
            {
                lblMetaDecisionInfoValue.Text = isEn
                    ? $"{sub.DecisionActorName} at {sub.DecisionUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}: {sub.DecisionNote}"
                    : $"{sub.DecisionActorName} lúc {sub.DecisionUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}: {sub.DecisionNote}";
            }
            else
            {
                lblMetaDecisionInfoValue.Text = isEn ? "Pending Editor-in-Chief Review" : "Đang chờ Tổng biên tập thẩm định";
            }

            if (sub.PublishedUtc.HasValue)
            {
                lblMetaPublicationInfoValue.Text = isEn
                    ? $"Published at {sub.PublishedUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}"
                    : $"Đã phát hành lúc {sub.PublishedUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblMetaPublicationInfoValue.Text = isEn ? "Not yet published" : "Chưa xuất bản / công bố";
            }

            txtSubmissionNote.Text = radCurrentDossier.Checked && _snapshot.CurrentContents != null
                ? _snapshot.CurrentContents.Note
                : sub.Note;
        }
        else
        {
            lblMetaSubmissionInfoValue.Text = isEn ? "Not yet submitted to Editor-in-Chief" : "Chưa trình hồ sơ lên Tổng biên tập";
            lblMetaDecisionInfoValue.Text = "—";
            lblMetaPublicationInfoValue.Text = isEn ? "Not yet published" : "Chưa xuất bản / công bố";
            txtSubmissionNote.Text = contents?.Note ?? string.Empty;
        }

        // Render articles
        int? selected=(dgvArticles.CurrentRow?.Tag as IssuePreparationArticle)?.ArticleId;
        dgvArticles.Rows.Clear();
        var articles = contents?.Articles ?? [];
        foreach (var art in articles)
        {
            string pages = art.StartPage.HasValue && art.EndPage.HasValue
                ? $"{art.StartPage}–{art.EndPage}"
                : "—";

            string doiState = TranslateDoiState(art.DoiState);
            string pdfName = string.IsNullOrEmpty(art.PdfName) ? "—" : System.IO.Path.GetFileName(art.PdfName.Replace('\\', '/'));

            int rowIndex = dgvArticles.Rows.Add(
                art.ArticleCode,
                art.Title,
                pages,
                art.Doi ?? "—",
                doiState,
                pdfName,
                art.FileKey ?? string.Empty
            );

            dgvArticles.Rows[rowIndex].Tag = art;
        }

        RestoreArticle(dgvArticles,selected);
        UpdateHeaderInfo();
        UpdateArticleButtons();
    }

    private void UpdateArticleButtons()
    {
        var progressArticle = IssueReleaseService.GetPermissions(_snapshot).CanView
            ? dgvArticles.CurrentRow?.Tag as IssuePreparationArticle : null;
        articleProgress.Bind(progressArticle?.ArticleId ?? 0, null, readStatusOnExpand: true, sourceVersion: _snapshot?.Revision);

        var access = _snapshot == null ? new IssueReleaseAccess(false, false, false, false, false, false, null) : IssueReleaseService.GetPermissions(_snapshot);
        var currentArt = dgvArticles.CurrentRow?.Tag as IssuePreparationArticle;
        bool hasFile = !string.IsNullOrEmpty(currentArt?.FileKey);
        bool canDownload = access.CanDownloadFile && hasFile && !_busy && _recovery == IssueReleaseRecovery.None;

        btnOpenFile.Enabled = canDownload;
        btnDownloadFile.Enabled = canDownload;
    }

    private void RenderFindingsGrid()
    {
        dgvFindings.Rows.Clear();
        if (_snapshot == null) return;

        foreach (var f in _snapshot.Findings)
        {
            int rowIndex = dgvFindings.Rows.Add(
                TranslateFindingCode(f.Code),
                f.ArticleId.HasValue ? $"#{f.ArticleId.Value}" : "—",
                f.Message
            );
            dgvFindings.Rows[rowIndex].Tag = f;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot.Findings.Count == 0)
        {
            lblStageNotice.Text = isEn
                ? (_snapshot.CurrentContents==null&&_snapshot.Submission==null?"No contents available for checking.":"No findings reported for this dossier.")
                : (_snapshot.CurrentContents==null&&_snapshot.Submission==null?"Chưa có nội dung để kiểm tra.":"Không phát hiện lỗi khi kiểm tra hồ sơ.");
            pnlStageNotice.BackColor = System.Drawing.Color.White;
            lblStageNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        }
        else
        {
            lblStageNotice.Text = isEn
                ? $"Found {_snapshot.Findings.Count} procedural warning(s). Review carefully before proceeding."
                : $"Phát hiện {_snapshot.Findings.Count} mục cần kiểm tra. Cần kiểm tra kỹ trước khi quyết định.";
            pnlStageNotice.BackColor = System.Drawing.Color.White;
            lblStageNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        }
    }

    private void RenderActionsGrid()
    {
        var selected=dgvActions.CurrentRow?.Tag as IssueReleaseAudit;
        dgvActions.Rows.Clear();
        if (_snapshot == null) return;

        foreach (var act in _snapshot.Actions)
        {
            int rowIndex = dgvActions.Rows.Add(
                act.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateAction(act.Action),
                act.ActorName,
                act.WorkRole == "Editor" ? "Biên tập viên" : act.WorkRole == "EIC" ? "Tổng biên tập" : act.WorkRole,
                act.Note
            );
            dgvActions.Rows[rowIndex].Tag = act;
        }

        var row=dgvActions.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Tag is IssueReleaseAudit a&&selected!=null&&a.Submission.Id==selected.Submission.Id&&a.Action==selected.Action&&a.AtUtc==selected.AtUtc&&a.ActorId==selected.ActorId);
        dgvActions.ClearSelection();dgvActions.CurrentCell=null;
        if(row!=null){dgvActions.CurrentCell=row.Cells[0];row.Selected=true;}
        RenderHistoryDetails();
    }

    private static void RestoreArticle(DataGridView grid,int? id)
    {
        grid.ClearSelection();grid.CurrentCell=null;
        var row=grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Tag is IssuePreparationArticle a&&a.ArticleId==id);
        if(row!=null){grid.CurrentCell=row.Cells[0];row.Selected=true;}
    }
    private void RenderHistoryDetails()
    {
        int? selected=(dgvHistoryArticles.CurrentRow?.Tag as IssuePreparationArticle)?.ArticleId;
        dgvHistoryArticles.Rows.Clear();
        var selectedAudit = dgvActions.CurrentRow?.Tag as IssueReleaseAudit;
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (selectedAudit == null)
        {
            lblHistDetailTitle.Text = isEn
                ? "Articles in the saved dossier: (None selected)"
                : "Chi tiết thành phần hồ sơ tại thời điểm quyết định: (Chưa chọn)";
            lblHistActionNote.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
            return;
        }

        lblHistDetailTitle.MaximumSize=lblHistActionNote.MaximumSize=new Size(Math.Max(400,pnlHistorySplit.Panel2.ClientSize.Width-48),0);
        string actionName = TranslateAction(selectedAudit.Action);
        lblHistDetailTitle.Text = isEn
            ? $"Snapshot of {actionName} by {selectedAudit.ActorName} at {selectedAudit.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm}:"
            : $"Hồ sơ lúc {actionName} bởi {selectedAudit.ActorName} lúc {selectedAudit.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm}:";

        lblHistActionNote.Text = $"{selectedAudit.Submission.Contents.IssueTitle} · {selectedAudit.Submission.Contents.Volume}/{selectedAudit.Submission.Contents.IssueNumber}/{selectedAudit.Submission.Contents.Year}\r\n" + (isEn
            ? $"Grounds and Note: {selectedAudit.Note}"
            : $"Căn cứ và Ghi chú: {selectedAudit.Note}");

        var articles = selectedAudit.Submission?.Contents?.Articles ?? [];
        foreach (var art in articles)
        {
            string pages = art.StartPage.HasValue && art.EndPage.HasValue
                ? $"{art.StartPage}–{art.EndPage}"
                : "—";

            int rowIndex = dgvHistoryArticles.Rows.Add(
                art.ArticleCode,
                art.Title,
                pages,
                art.Doi ?? "—",
                art.FileKey ?? string.Empty
            );
            dgvHistoryArticles.Rows[rowIndex].Tag = art;
        }

        RestoreArticle(dgvHistoryArticles,selected);
        UpdateHistoryArticleButtons();
    }

    private void UpdateHistoryArticleButtons()
    {
        var access = _snapshot == null ? new IssueReleaseAccess(false, false, false, false, false, false, null) : IssueReleaseService.GetPermissions(_snapshot);
        var currentArt = dgvHistoryArticles.CurrentRow?.Tag as IssuePreparationArticle;
        bool hasFile = !string.IsNullOrEmpty(currentArt?.FileKey);
        bool canDownload = access.CanDownloadFile && hasFile && !_busy && _recovery == IssueReleaseRecovery.None;

        btnOpenFileHistory.Enabled = canDownload;
        btnDownloadHistoryFile.Enabled = canDownload;
    }
}
