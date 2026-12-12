using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.Services
{
    public static class NetCompatibility
    {
        private const int EM_SETCUEBANNER = 0x1501;
        private static readonly ConditionalWeakTable<TextBox, ToolTip> PlaceholderTips = new();

        public static void SetSearchPlaceholder(TextBox textBox, string fullHint)
        {
            SetPlaceholder(textBox, fullHint);
            SetHint(textBox, fullHint);
        }

        private static void SetHint(TextBox textBox, string hint)
        {
            var tip = PlaceholderTips.GetValue(textBox, control =>
            {
                var value = new ToolTip { InitialDelay = 300, AutoPopDelay = 20000, ShowAlways = true };
                control.Disposed += (_, _) => value.Dispose();
                return value;
            });
            tip.SetToolTip(textBox, hint);
            textBox.AccessibleDescription = hint;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        public static void SetPlaceholder(TextBox textBox, string placeholder)
        {
            if (textBox == null) return;
            SetHint(textBox, placeholder);
#if NETFRAMEWORK
            if (textBox.IsHandleCreated)
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
            }
            else
            {
                textBox.HandleCreated += (s, e) =>
                {
                    SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
                };
            }
#else
            textBox.PlaceholderText = placeholder;
#endif
        }
    }
}

#if NETFRAMEWORK
namespace System
{
    public static class NetFrameworkStringExtensions
    {
        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            if (source == null) return false;
            return source.IndexOf(toCheck, comp) >= 0;
        }
    }
}
#endif
