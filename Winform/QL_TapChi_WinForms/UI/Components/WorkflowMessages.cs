using System.Reflection;
using System.Runtime.CompilerServices;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal static class WorkflowMessages
{
    private static readonly ConditionalWeakTable<Form, Feedback> Registered = new();
    private static long scopeGeneration;
    static WorkflowMessages()
    {
        AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref scopeGeneration);
        JournalApiClient.OnSessionExpired += () => Interlocked.Increment(ref scopeGeneration);
    }
    internal static void Attach(Form form) { QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(form); Registered.GetValue(form, f => new Feedback(f)); }
    internal static void ShowStatus(Form form, string message) => Registered.GetValue(form, f => new Feedback(f)).ShowStatus(message);

    internal static bool ShowWriteResult(Control host, string? message, bool error = false)
    {
        if (host.IsDisposed) return false;
        if (string.IsNullOrWhiteSpace(message))
            message = error
                ? (LanguageService.CurrentLanguage == "en" ? "The operation could not be confirmed. Please check the information and try again." : "Thao tác chưa hoàn tất. Vui lòng kiểm tra lại thông tin và thử lại.")
                : (LanguageService.CurrentLanguage == "en" ? "The operation completed successfully." : "Thao tác đã được thực hiện thành công.");
        var form = host as Form ?? host.FindForm();
        if (form == null) return false;
        Form owner = QL_TapChi_WinForms.UI.Forms.FrmWorkflowWorkspace.Containing(form) ?? form;
        if (owner.IsDisposed || !owner.Visible || !owner.IsHandleCreated) return false;
        long session = JournalApiClient.CurrentSessionGeneration;
        long scope = Interlocked.Read(ref scopeGeneration);
        bool Current() => !owner.IsDisposed && session == JournalApiClient.CurrentSessionGeneration && scope == Interlocked.Read(ref scopeGeneration);
        using var dialog = new WorkflowMessageDialog(message, error);
        void Invalidate()
        {
            if (dialog.IsDisposed) return;
            if (dialog.InvokeRequired) { try { dialog.BeginInvoke((Action)(() => dialog.Close())); } catch (InvalidOperationException) { } }
            else dialog.Close();
        }
        AuthService.OnRoleModeChanged += Invalidate;
        JournalApiClient.OnSessionExpired += Invalidate;
        try { if (Current()) dialog.ShowDialog(owner); }
        finally { AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate; }
        return Current();
    }

    internal static Action? AfterFailure(Control host, string? message) =>
        AfterSuccess(host, "", false, string.IsNullOrWhiteSpace(message)
            ? (LanguageService.CurrentLanguage == "en" ? "The operation could not be confirmed. Please check the information and try again." : "Thao tác chưa hoàn tất. Vui lòng kiểm tra lại thông tin và thử lại.")
            : message, true);

    internal static Action? AfterSuccess(Control host, string reference, bool complete, string? message = null, bool error = false)
    {
        if (host is not Form form || form.IsDisposed) return null;
        var feedback = Registered.GetValue(form, f => new Feedback(f));
        string text = message ?? feedback.Outcome;
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (message != null && !error) feedback.ShowStatus(message);
        long session = JournalApiClient.CurrentSessionGeneration;
        long scope = Interlocked.Read(ref scopeGeneration);
        var role = AuthService.CurrentWorkRole;
        var actor = AuthService.CurrentUser?.MaNguoiDung;
        bool used = false;
        return () =>
        {
            if (used) return;
            used = true;
            bool Current() => !form.IsDisposed && scope == Interlocked.Read(ref scopeGeneration) && session == JournalApiClient.CurrentSessionGeneration
                && role == AuthService.CurrentWorkRole && actor == AuthService.CurrentUser?.MaNguoiDung;
            if (!Current() || !form.Visible || !form.IsHandleCreated) return;
            string result = string.IsNullOrWhiteSpace(reference) || text.Contains(reference, StringComparison.OrdinalIgnoreCase) ? text : text.TrimEnd() + "\n" + (LanguageService.CurrentLanguage == "en" ? "Manuscript: " : "Bài báo: ") + reference;
            if (!ShowWriteResult(form, result, error) || !Current() || error || !complete) return;
            if (QL_TapChi_WinForms.UI.Forms.FrmWorkflowWorkspace.Containing(form) is { } workspace)
            {
                if (!workspace.ScopeCurrent || workspace.Owner == null) return;
                var destination = workspace.Owner;
                if (!workspace.ScopeCurrent || destination.IsDisposed) return;
                workspace.Close();
                if (workspace.Visible && !workspace.IsDisposed) return;
                if (scope == Interlocked.Read(ref scopeGeneration) && session == JournalApiClient.CurrentSessionGeneration
                    && role == AuthService.CurrentWorkRole && actor == AuthService.CurrentUser?.MaNguoiDung)
                    WorkflowNoticeCenter.Record(destination, result);
                return;
            }
            if (form.Owner == null) return;
            var parent = form.Owner;
            if (parent.IsDisposed) return;
            form.Close();
            if (!form.IsDisposed && form.Visible) return;
            if (scope != Interlocked.Read(ref scopeGeneration) || session != JournalApiClient.CurrentSessionGeneration || role != AuthService.CurrentWorkRole
                || actor != AuthService.CurrentUser?.MaNguoiDung) return;
            WorkflowNoticeCenter.Record(parent, result);
        };
    }

    private sealed class Feedback
    {
        private readonly Form owner;
        private readonly List<(Label Label, bool Error)> labels = [];
        private readonly HashSet<Control> banners = [];
        private bool arranging, queued;
        private WorkflowNoticeCard? status;
        internal string Outcome => string.Join(Environment.NewLine, labels.Where(x => !x.Error).Select(x => x.Label.Text).Where(x => !string.IsNullOrWhiteSpace(x)));

        internal Feedback(Form form)
        {
            owner = form;
            foreach (var field in form.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => typeof(Panel).IsAssignableFrom(f.FieldType) && f.Name is "pnlErrorBanner" or "pnlOutcomeBanner"))
                if (field.GetValue(form) is Control panel) banners.Add(panel);
            var fields = form.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => typeof(Label).IsAssignableFrom(f.FieldType) && f.Name is "lblLoadError" or "lblErrorMessage" or "lblOutcomeMessage")
                .Select(f => (Label: f.GetValue(form) as Label, Error: f.Name != "lblOutcomeMessage"))
                .Where(x => x.Label != null).GroupBy(x => x.Label!).ToDictionary(x => x.Key, x => x.First().Error);
            foreach (var label in Children(form).OfType<Label>().Where(l => fields.ContainsKey(l) || l.Name is "lblLoadError" or "lblErrorMessage" or "lblOutcomeMessage"))
            {
                bool error = fields.TryGetValue(label, out bool fieldError) ? fieldError : label.Name != "lblOutcomeMessage";
                labels.Add((label, error));
                label.TextChanged += (_, _) => { if (error && string.IsNullOrWhiteSpace(label.Text)) InlineFieldErrors.Clear(owner); Refresh(); QueueInlineErrors(); };
                label.VisibleChanged += (_, _) => Refresh();
                if (label.Parent is { } panel && banners.Contains(panel)) panel.VisibleChanged += (_, _) => Refresh();
            }
            owner.Shown += (_, _) => { ReadableTabs.Apply(owner); Refresh(); QueueInlineErrors(); };
            owner.Disposed += (_, _) => { AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate; };
            AuthService.OnRoleModeChanged += Invalidate;
            JournalApiClient.OnSessionExpired += Invalidate;
            Refresh();
        }

        internal void ShowStatus(string text)
        {
            var outcome = labels.FirstOrDefault(x => !x.Error).Label;
            if (outcome != null) { outcome.Text = text; Refresh(); return; }
            if (status == null && string.IsNullOrWhiteSpace(text)) return;
            if (status == null)
            {
                status = new WorkflowNoticeCard { Name = "workflowInlineStatus", Dock = DockStyle.Top };
                owner.Controls.Add(status);
            }
            status.Present(text, false);
            status.Visible = !string.IsNullOrWhiteSpace(text);
        }

        private void Invalidate()
        {
            if (owner.IsDisposed) return;
            void Clear() { InlineFieldErrors.Clear(owner); if (status != null) status.Visible = false; }
            if (owner.InvokeRequired) { try { owner.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } }
            else Clear();
        }

        private void Refresh()
        {
            if (arranging || owner.IsDisposed) return;
            arranging = true;
            try
            {
                foreach (var (label, _) in labels)
                {
                    bool visible = !string.IsNullOrWhiteSpace(label.Text);
                    label.Visible = visible;
                    label.BackColor = Color.White;
                    if (label.Parent is { } panel && banners.Contains(panel))
                    {
                        panel.BackColor = Color.White;
                        panel.Visible = visible;
                    }
                }
            }
            finally { arranging = false; }
        }

        private void QueueInlineErrors()
        {
            if (queued || owner.IsDisposed || !owner.Visible || !owner.IsHandleCreated) return;
            queued = true;
            long session = JournalApiClient.CurrentSessionGeneration;
            owner.BeginInvoke((Action)(() =>
            {
                queued = false;
                if (owner.IsDisposed || session != JournalApiClient.CurrentSessionGeneration) return;
                foreach (var (label, error) in labels)
                    if (error && !string.IsNullOrWhiteSpace(label.Text) && InlineFieldErrors.TryShow(owner, label.Text))
                    {
                        arranging = true;
                        try { label.Visible = false; if (label.Parent != null && banners.Contains(label.Parent)) label.Parent.Visible = false; }
                        finally { arranging = false; }
                    }
            }));
        }
    }

    private static IEnumerable<Control> Children(Control parent)
    {
        foreach (Control child in parent.Controls) { yield return child; foreach (var nested in Children(child)) yield return nested; }
    }
}
