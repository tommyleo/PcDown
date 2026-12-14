using System.Runtime.InteropServices;
namespace PcDown;
// Impedisce a Windows di andare in sospensione/standby mentre lo spegnimento è attivo.
public static class KeepAwake
{
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
    const uint ES_CONTINUOUS = 0x80000000, ES_SYSTEM_REQUIRED = 0x1, ES_DISPLAY_REQUIRED = 0x2;

    public static void On()
    {
        if (OperatingSystem.IsWindows()) SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
    }
    public static void Off()
    {
        if (OperatingSystem.IsWindows()) SetThreadExecutionState(ES_CONTINUOUS);
    }
}
