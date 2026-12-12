using System.Runtime.CompilerServices;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal static class WorkflowNoticeCenter
{
    private static readonly ConditionalWeakTable<Form, State> Owners = new();
    internal static void Publish(Form owner, string message)
    {
        if (owner.IsDisposed || string.IsNullOrWhiteSpace(message)) return;
        Owners.GetValue(owner, f => new State(f)).Publish(message);
    }
    internal static void Record(Form owner, string message)
    {
        if (owner.IsDisposed || string.IsNullOrWhiteSpace(message)) return;
        Owners.GetValue(owner, f => new State(f)).Publish(message, false);
    }

    private sealed class State
    {
        private readonly Form owner;
        private readonly WorkflowNoticeCard card;
        private readonly LinkLabel history;
        private readonly System.Windows.Forms.Timer timer = new() { Interval = 3000 };
        private readonly List<string> entries = [];
        private readonly Panel bar;

        internal State(Form form)
        {
            owner = form;
            card = new WorkflowNoticeCard { Name = "workflowCompletionNotice", Visible = false, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            history = new LinkLabel { Name = "workflowNoticeHistory", AutoSize = true, Font = new Font("Segoe UI", 11F),
                LinkColor = ButtonPalette.Primary, ActiveLinkColor = ButtonPalette.PrimaryHover, VisitedLinkColor = ButtonPalette.Primary,
                LinkBehavior = LinkBehavior.HoverUnderline, Visible = false };
            bar = new Panel { Name = "workflowNoticeBar", Dock = DockStyle.Bottom, Height = EditorialDialogLayout.Px(form, 36), BackColor = Color.White };
            form.Controls.Add(bar);
            bar.Controls.Add(history);
            form.Controls.Add(card);
            history.LinkClicked += (_, _) => { using var dialog = new WorkflowMessageDialog(string.Join(Environment.NewLine + Environment.NewLine, entries), false); dialog.ShowDialog(owner); };
            timer.Tick += (_, _) => { timer.Stop(); card.Visible = false; };
            foreach (Control control in card.Controls.Cast<Control>().Prepend(card))
            {
                control.MouseEnter += (_, _) => timer.Stop();
                control.MouseLeave += (_, _) => { if (card.Visible) { timer.Stop(); timer.Start(); } };
            }
            form.SizeChanged += (_, _) => Arrange();
            bar.SizeChanged += (_, _) => Arrange();
            LanguageService.OnLanguageChanged += Localize;
            AuthService.OnRoleModeChanged += Clear;
            JournalApiClient.OnSessionExpired += Clear;
            form.Disposed += (_, _) => { timer.Dispose(); LanguageService.OnLanguageChanged -= Localize; AuthService.OnRoleModeChanged -= Clear; JournalApiClient.OnSessionExpired -= Clear; };
        }

        internal void Publish(string message, bool showToast = true)
        {
            entries.Insert(0, message);
            if (entries.Count > 10) entries.RemoveAt(entries.Count - 1);
            card.Present(message);
            card.Visible = showToast;
            history.Visible = bar.Visible = false;
            Localize();
            Arrange();
            card.BringToFront();
            timer.Stop(); if (showToast) timer.Start();
        }

        private void Localize()
        {
            if (owner.IsDisposed) return;
            if (entries.Count > 0) card.Present(entries[0]);
            history.Text = LanguageService.CurrentLanguage == "en" ? $"Action notifications ({entries.Count})" : $"Thông báo thao tác ({entries.Count})";
            Arrange();
        }

        private void Arrange()
        {
            if (owner.IsDisposed) return;
            int P(int value) => EditorialDialogLayout.Px(owner, value);
            card.Width = Math.Max(1, Math.Min(P(440), owner.ClientSize.Width - P(32)));
            card.Location = new Point(Math.Max(0, owner.ClientSize.Width - card.Width - P(16)),
                Math.Max(P(8), owner.ClientSize.Height - bar.Height - card.Height - P(16)));
            history.Location = new Point(Math.Max(P(8), bar.ClientSize.Width - history.PreferredWidth - P(16)), Math.Max(0, (bar.ClientSize.Height - history.PreferredHeight) / 2));
        }

        private void Clear()
        {
            if (owner.IsDisposed) return;
            void Reset() { timer.Stop(); entries.Clear(); card.Visible = history.Visible = bar.Visible = false; }
            if (owner.InvokeRequired) { try { owner.BeginInvoke((Action)Reset); } catch (InvalidOperationException) { } }
            else Reset();
        }
    }
}
