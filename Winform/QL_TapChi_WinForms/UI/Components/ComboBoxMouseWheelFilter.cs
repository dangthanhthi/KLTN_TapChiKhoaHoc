using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Components
{
    /// <summary>
    /// Cuộn vùng dưới con trỏ và chuyển lên khung cha khi vùng con không thể cuộn tiếp.
    /// ComboBox đang đóng không thay đổi lựa chọn bằng con lăn.
    /// </summary>
    public class ComboBoxMouseWheelFilter : IMessageFilter
    {
        private const int WM_MOUSEWHEEL = 0x020A;

        public bool PreFilterMessage(ref Message m)
        {
            return m.Msg == WM_MOUSEWHEEL && MouseWheelScrollRouter.Route(ref m);
        }
    }
}
