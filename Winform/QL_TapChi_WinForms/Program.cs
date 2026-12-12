using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        EnsureApplicationDirectories();
        if (args.Contains("--recover-bak", StringComparer.OrdinalIgnoreCase))
        {
            Application.Run(new FrmNativeBak(recoveryMode: true));
            return;
        }
        Application.AddMessageFilter(new ComboBoxMouseWheelFilter());

        ThreadPool.QueueUserWorkItem(_ =>
        {
            try { JournalApiClient.Get("/api/system/environment", false); }
            catch { }
        });

        while (true)
        {
            using (var login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK) break;
            }
            using (var main = new FrmMain()) Application.Run(main);
            if (AuthService.CurrentUser != null) break;
        }
    }

    private static void EnsureApplicationDirectories()
    {
        try
        {
            foreach (string directory in new[] { "Uploads", Path.Combine("Uploads", "Manuscripts"), "Covers", "Logs" })
                Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, directory));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }
}
