namespace QL_TapChi_WinForms.UI.Styles;
internal static class MailOperationLayout
{
 internal static DateTime ToMailVietnamTime(this DateTime utc)=>QL_TapChi_WinForms.Services.TimeZoneHelper.ToVietnamTime(DateTime.SpecifyKind(utc,DateTimeKind.Utc));
 internal static IEnumerable<Control> Descendants(Control parent){foreach(Control c in parent.Controls){yield return c;foreach(var child in Descendants(c))yield return child;}}
 internal static void Fit(Control root,Panel[] cards){
 foreach(var label in Descendants(root).OfType<Label>()){
  if(label.Parent is TableLayoutPanel table){int column=table.GetColumn(label);int[] widths=table.GetColumnWidths();label.AutoSize=true;label.MaximumSize=new Size(Math.Max(80,(column>=0&&column<widths.Length?widths[column]:table.Width)-label.Margin.Horizontal),0);label.Anchor=AnchorStyles.Left|AnchorStyles.Top;}
  else if(label.Dock==DockStyle.Top){label.MaximumSize=Size.Empty;EditorialDialogLayout.Wrap(label,Math.Max(120,label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal));}
 }
 foreach(var checkbox in Descendants(root).OfType<CheckBox>().Where(c=>c.Dock==DockStyle.Top)){checkbox.AutoSize=false;checkbox.Height=TextRenderer.MeasureText(checkbox.Text,checkbox.Font,new Size(Math.Max(100,checkbox.Parent!.Width-30),int.MaxValue),TextFormatFlags.WordBreak).Height+16;}
 foreach(var card in cards.Reverse()){if(card.Dock!=DockStyle.Top||!card.Visible)continue;card.AutoSize=false;card.PerformLayout();card.Height=card.Padding.Vertical+card.Controls.Cast<Control>().Where(c=>c.Visible&&c.Dock==DockStyle.Top).Sum(c=>c.Height);}
 }
}
