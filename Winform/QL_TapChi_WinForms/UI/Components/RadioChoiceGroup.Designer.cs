namespace QL_TapChi_WinForms.UI.Components;

partial class RadioChoiceGroup
{
    private RadioButton choice0;
    private RadioButton choice1;
    private RadioButton choice2;
    private RadioButton choice3;
    private RadioButton choice4;
    private RadioButton choice5;
    private RadioButton choice6;
    private RadioButton choice7;

    private void InitializeComponent()
    {
        choice0 = new RadioButton();
        choice1 = new RadioButton();
        choice2 = new RadioButton();
        choice3 = new RadioButton();
        choice4 = new RadioButton();
        choice5 = new RadioButton();
        choice6 = new RadioButton();
        choice7 = new RadioButton();
        SuspendLayout();
        choice0.Name = "choice0";
        choice0.TabIndex = 0;
        choice0.UseMnemonic = false;
        choice0.UseVisualStyleBackColor = true;
        choice0.Visible = false;
        choice1.Name = "choice1";
        choice1.TabIndex = 1;
        choice1.UseMnemonic = false;
        choice1.UseVisualStyleBackColor = true;
        choice1.Visible = false;
        choice2.Name = "choice2";
        choice2.TabIndex = 2;
        choice2.UseMnemonic = false;
        choice2.UseVisualStyleBackColor = true;
        choice2.Visible = false;
        choice3.Name = "choice3";
        choice3.TabIndex = 3;
        choice3.UseMnemonic = false;
        choice3.UseVisualStyleBackColor = true;
        choice3.Visible = false;
        choice4.Name = "choice4";
        choice4.TabIndex = 4;
        choice4.UseMnemonic = false;
        choice4.UseVisualStyleBackColor = true;
        choice4.Visible = false;
        choice5.Name = "choice5";
        choice5.TabIndex = 5;
        choice5.UseMnemonic = false;
        choice5.UseVisualStyleBackColor = true;
        choice5.Visible = false;
        choice6.Name = "choice6";
        choice6.TabIndex = 6;
        choice6.UseMnemonic = false;
        choice6.UseVisualStyleBackColor = true;
        choice6.Visible = false;
        choice7.Name = "choice7";
        choice7.TabIndex = 7;
        choice7.UseMnemonic = false;
        choice7.UseVisualStyleBackColor = true;
        choice7.Visible = false;
        Controls.Add(choice0);
        Controls.Add(choice1);
        Controls.Add(choice2);
        Controls.Add(choice3);
        Controls.Add(choice4);
        Controls.Add(choice5);
        Controls.Add(choice6);
        Controls.Add(choice7);
        AccessibleRole = AccessibleRole.Grouping;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 11F);
        Name = "RadioChoiceGroup";
        Size = new Size(300, 40);
        TabStop = false;
        ResumeLayout(false);
    }
}
