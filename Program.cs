namespace MicMonitorToggle;

internal static class Program
{
    internal const int ShowFromTrayMessage = 0x8000 + 0x46;
    internal static AppSettings Settings = AppSettings.Load();

    [STAThread]
    private static void Main(string[] args)
    {
        using var mutex = new Mutex(true, "Local\\MicMonitorV2", out bool first);
        if (!first)
        {
            IntPtr hwnd = FindWindow(null, "Mic Monitor");
            if (hwnd != IntPtr.Zero) PostMessage(hwnd, ShowFromTrayMessage, IntPtr.Zero, IntPtr.Zero);
            return;
        }
        ApplicationConfiguration.Initialize();
        Application.Run(new MonitorForm(args.Contains("--tray", StringComparer.OrdinalIgnoreCase)));
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern IntPtr FindWindow(string? className, string windowName);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool PostMessage(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam);
}
