namespace DoraCrap32;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowStartupError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowStartupError(ex);
        };

        try
        {
            using var desktop = new DesktopForm();
            desktop.ShowInTaskbar = true;
            desktop.StartPosition = FormStartPosition.CenterScreen;
            Application.Run(desktop);
        }
        catch (Exception ex)
        {
            ShowStartupError(ex);
        }
    }

    private static void ShowStartupError(Exception ex)
    {
        try
        {
            MessageBox.Show(
                ex.ToString(),
                "DoraCrap32 failed to start",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch { }
    }
}
