namespace QL_TapChi_WinForms.UI.Components
{
    partial class WorkflowMessageDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            footer = new Panel();
            close = new ActionButton();
            content = new Panel();
            body = new TextBox();
            heading = new Label();
            footer.SuspendLayout();
            content.SuspendLayout();
            SuspendLayout();
            // 
            // footer
            // 
            footer.Name = "footer";
            footer.Dock = DockStyle.Bottom;
            footer.Height = 64;
            footer.Padding = new Padding(16, 10, 16, 12);
            footer.BackColor = Color.FromArgb(248, 250, 252);
            footer.Controls.Add(close);
            // 
            // close
            // 
            close.Name = "btnCloseMessage";
            close.Text = "Đóng";
            close.DialogResult = DialogResult.OK;
            close.Width = 110;
            close.Height = 36;
            close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            close.UseVisualStyleBackColor = true;
            close.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // content
            // 
            content.Name = "content";
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(20, 16, 20, 12);
            content.Controls.Add(body);
            content.Controls.Add(heading);
            heading.Name = "lblMessageHeading";
            heading.Text = "Thông báo thao tác";
            heading.Dock = DockStyle.Top;
            heading.AutoSize = true;
            heading.Padding = new Padding(0, 0, 0, 12);
            heading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(30, 41, 59);
            // 
            // body
            // 
            body.Name = "txtMessage";
            body.ReadOnly = true;
            body.Multiline = true;
            body.WordWrap = true;
            body.BorderStyle = BorderStyle.None;
            body.BackColor = Color.White;
            body.ForeColor = Color.Black;
            body.Dock = DockStyle.Fill;
            body.Font = new Font("Segoe UI", 11F);
            // 
            // 
            // WorkflowMessageDialog
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(540, 220);
            MinimumSize = new Size(420, 180);
            MaximumSize = new Size(900, 650);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WorkflowMessageDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông báo";
            Controls.Add(content);
            Controls.Add(footer);
            AcceptButton = close;
            CancelButton = close;
            footer.ResumeLayout(false);
            content.ResumeLayout(false);
            content.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel footer;
        private ActionButton close;
        private Panel content;
        private TextBox body;
        private Label heading;
    }
}
