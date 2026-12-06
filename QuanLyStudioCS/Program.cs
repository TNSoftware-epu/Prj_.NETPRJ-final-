using QuanLyStudioCS.Tests;
using QuanLyStudioCS.UI.Forms;

namespace QuanLyStudioCS;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 2 && args[0].Equals("--capture-ui", StringComparison.OrdinalIgnoreCase))
        {
            SelfCheckSuite.CaptureUiScreenshots(args[1]);
            return 0;
        }

        if (args.Contains("--self-check", StringComparer.OrdinalIgnoreCase))
        {
            SelfCheckSuite.RunAll();
            return 0;
        }

        Application.Run(new LoginForm());
        return 0;
    }
}
