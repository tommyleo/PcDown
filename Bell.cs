using System.Diagnostics;
namespace PcDown;
public static class Bell
{
    static string? _file;

    // Genera un suono tipo campanella (WAV) e lo riproduce con il player del sistema.
    public static void Play()
    {
        try
        {
            _file ??= CreateWav();
            if (OperatingSystem.IsWindows())
                Start("powershell", $"-NoProfile -WindowStyle Hidden -Command \"(New-Object Media.SoundPlayer '{_file}').PlaySync()\"");
            else if (!Start("paplay", $"\"{_file}\"")) Start("aplay", $"-q \"{_file}\"");
        }
        catch { }
    }

    static bool Start(string exe, string args)
    {
        try { Process.Start(new ProcessStartInfo(exe, args) { UseShellExecute = false, CreateNoWindow = true }); return true; }
        catch { return false; }
    }

    static string CreateWav()
    {
        const int rate = 44100;
        double[] strikes = { 0.0, 0.6, 1.2 };
        int n = (int)(rate * 3.2);
        var samples = new short[n];
        double[] freqs = { 1046.5, 2093, 2637, 3136 };
        double[] amps = { 1.0, 0.5, 0.3, 0.2 };
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / rate, v = 0;
            foreach (var s in strikes)
            {
                double dt = t - s;
                if (dt < 0) continue;
                for (int k = 0; k < freqs.Length; k++)
                    v += amps[k] * Math.Exp(-dt * (3 + k * 2)) * Math.Sin(2 * Math.PI * freqs[k] * dt);
            }
            samples[i] = (short)Math.Clamp(v * 9000, short.MinValue, short.MaxValue);
        }
        var path = Path.Combine(Path.GetTempPath(), "pcdown_bell.wav");
        using var bw = new BinaryWriter(File.Create(path));
        bw.Write("RIFF"u8); bw.Write(36 + n * 2); bw.Write("WAVE"u8);
        bw.Write("fmt "u8); bw.Write(16); bw.Write((short)1); bw.Write((short)1);
        bw.Write(rate); bw.Write(rate * 2); bw.Write((short)2); bw.Write((short)16);
        bw.Write("data"u8); bw.Write(n * 2);
        foreach (var s in samples) bw.Write(s);
        return path;
    }
}
