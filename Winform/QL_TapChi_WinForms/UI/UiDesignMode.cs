using System;
using System.ComponentModel;
using System.Diagnostics;

namespace QL_TapChi_WinForms.UI
{
    public static class UiDesignMode
    {
        private static readonly bool _isDesign = DetectDesignMode();

        /// <summary>
        /// Nhận diện chính xác môi trường Designer của Visual Studio (cả In-Process và Out-Of-Process .NET 8 DesignToolsServer).
        /// Tránh gọi API/dịch vụ runtime khi đang kéo thả giao diện trong Visual Studio.
        /// </summary>
        public static bool IsActive => _isDesign || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        private static bool DetectDesignMode()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return true;

            try
            {
                using var currentProcess = Process.GetCurrentProcess();
                string procName = currentProcess.ProcessName ?? string.Empty;
                if (procName.IndexOf("DesignToolsServer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    procName.IndexOf("devenv", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }

                string domainName = AppDomain.CurrentDomain.FriendlyName ?? string.Empty;
                if (domainName.IndexOf("DesignToolsServer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    domainName.IndexOf("devenv", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            catch
            {
                // Bỏ qua ngoại lệ bảo mật
            }

            return false;
        }
    }
}
