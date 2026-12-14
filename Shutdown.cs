using System.Diagnostics;
namespace PcDown;
public static class Shutdown
{
    // Imposta PCDOWN_DRYRUN=1 per test: non spegne davvero.
    public static void Execute()
    {
        if (Environment.GetEnvironmentVariable("PCDOWN_DRYRUN") == "1") return;
        if (OperatingSystem.IsWindows())
            Process.Start(new ProcessStartInfo("shutdown", "/s /f /t 0") { UseShellExecute = false, CreateNoWindow = true });
        else
            Process.Start(new ProcessStartInfo("systemctl", "poweroff") { UseShellExecute = false });
    }
}
