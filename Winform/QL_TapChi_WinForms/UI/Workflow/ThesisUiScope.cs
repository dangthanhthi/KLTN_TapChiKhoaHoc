using System.Runtime.CompilerServices;
using System.Reflection;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

// The agreed desktop scope. This hides optional UI; it never changes server
// permissions, stored evidence, holds, or concurrency/version checks.
internal static class ThesisUiScope
{
    internal static bool? OverrideExtensionsEnabled { get; set; }
    internal static bool ExtensionsEnabled => OverrideExtensionsEnabled ?? DesktopFeatureScope.ExtendedEditorialWorkflows;
    internal static bool HistoryEnabled => false;
    internal static bool IncludesCase(int value) => value is not (100 or >= 110 and <= 124 or >= 160 and <= 165 or 2000 or 2001);
    internal static bool IncludesDossier(string? kind) => kind is not
        ("WithdrawalDossier" or "ConcernIntake" or "ConcernResolution" or "PublicationAmendment");
    internal static bool IncludesNotification(QL_TapChi_WinForms.Services.NotificationItem item) => IncludesDossier(item.LoaiThongBao);
    internal static bool IncludesSection(WorkspaceSection section) => section is not
        (WorkspaceSection.AuditLog or WorkspaceSection.Operations or WorkspaceSection.Correspondence);

    private static readonly ConditionalWeakTable<Control, object> Applied = new();
    private static readonly HashSet<string> RemovedActions = new(StringComparer.OrdinalIgnoreCase)
    {
        "btnWithdrawal", "btnConcern", "btnConcernResolution", "btnPublicationAmendment",
        "btnViewAllAudit", "pnlRecentActivity", "pnlRecentAudit",
        "workflowNoticeHistory", "workflowNoticeBar", "historyBar"
    };
    internal static bool IncludesAction(Control control) => !RemovedActions.Contains(control.Name)
        && !control.Name.Contains("History", StringComparison.OrdinalIgnoreCase);
    private static readonly ConditionalWeakTable<Control, object> Suppressed = new();

    private static void Suppress(Control control)
    {
        if (Suppressed.TryGetValue(control, out _)) return;
        Suppressed.Add(control, new object());
        control.Visible = false;
        control.TabStop = false;
        control.VisibleChanged += (_, _) => { if (!control.IsDisposed && control.Visible) control.Visible = false; };
    }

    internal static void Apply(Control root)
    {
        if (root.IsDisposed || Applied.TryGetValue(root, out _)) return;
        Applied.Add(root, new object());
        // Some older Designer fields have no Control.Name. Match their field
        // identities as well, without relying on translated captions.
        if (root is Form or UserControl)
            foreach (var field in root.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (typeof(Control).IsAssignableFrom(field.FieldType)
                    && field.Name.Contains("History", StringComparison.OrdinalIgnoreCase)
                    && field.GetValue(root) is Control historyControl && historyControl is not TabControl)
                    Suppress(historyControl);
        if (root is TabControl tabs)
        {
            foreach (TabPage page in tabs.TabPages.Cast<TabPage>().ToArray())
                if (page.Name.Contains("History", StringComparison.OrdinalIgnoreCase)
                    || page.Name.Contains("Audit", StringComparison.OrdinalIgnoreCase))
                    tabs.TabPages.Remove(page);
        }
        bool history = root is Button && root.Name.Contains("History", StringComparison.OrdinalIgnoreCase)
            || root.Name is "pnlHistory";
        if (history || RemovedActions.Contains(root.Name))
        {
            Suppress(root);
        }
        if (root is DataGridView grid)
        {
            void HideTechnicalColumns()
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    if (column.Name.Contains("Hash", StringComparison.OrdinalIgnoreCase)
                        || column.Name is "Revision" or "RequestId" or "BasisHash") column.Visible = false;
            }
            HideTechnicalColumns();
            grid.ColumnAdded += (_, _) => HideTechnicalColumns();
        }
        root.ControlAdded += (_, e) => { if (e.Control != null) Apply(e.Control); };
        foreach (Control child in root.Controls.Cast<Control>().ToArray()) Apply(child);
    }
}

internal static class ThesisWorkflowText
{
    internal static string Describe(WorkflowListState? state, bool en) => state == null ? ""
        : string.Join(" · ", state.Cases.Where(c => ThesisUiScope.IncludesCase((int)c))
            .Select(c => WorkflowListText.Caption(c, en, state)).Where(t => t.Length > 0));
    internal static string Append(string status, WorkflowListState? state, bool en)
    {
        string work = Describe(state, en);
        return work.Length == 0 ? status : status + Environment.NewLine + work;
    }
    internal static string Describe(IssueListState? state, bool en) => WorkflowListText.Describe(state, en);
}
