namespace MicMonitorToggle;

internal static class AudioMonitor
{
    private static readonly object Sync = new();
    private static MMDeviceEnumerator? _enumerator;
    private static MMDevice? _device;
    private static WasapiCapture? _capture;
    private static WasapiOut? _output;
    private static string? _deviceId;

    public static bool IsRunningFor(string deviceId)
    {
        lock (Sync) return _capture is not null && string.Equals(_deviceId, deviceId, StringComparison.OrdinalIgnoreCase);
    }

    public static void Start(string deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId)) throw new InvalidOperationException("Select an active microphone in Settings.");
        Stop();

        MMDeviceEnumerator? enumerator = null;
        MMDevice? device = null;
        WasapiCapture? capture = null;
        WasapiOut? output = null;
        try
        {
            enumerator = new MMDeviceEnumerator();
            device = enumerator.GetDevice(deviceId);
            capture = new WasapiCapture(device, true, 80);
            var buffer = new BufferedWaveProvider(capture.WaveFormat)
            {
                BufferDuration = TimeSpan.FromSeconds(1),
                DiscardOnBufferOverflow = true
            };
            capture.DataAvailable += (_, e) =>
            {
                if (e.BytesRecorded > 0) buffer.AddSamples(e.Buffer, 0, e.BytesRecorded);
            };

            output = new WasapiOut(AudioClientShareMode.Shared, 100);
            output.Init(buffer);
            output.Play();
            capture.StartRecording();

            lock (Sync)
            {
                _enumerator = enumerator; _device = device; _capture = capture; _output = output; _deviceId = deviceId;
            }
            enumerator = null; device = null; capture = null; output = null;
        }
        catch
        {
            try { capture?.StopRecording(); } catch { }
            try { output?.Stop(); } catch { }
            capture?.Dispose(); output?.Dispose(); device?.Dispose(); enumerator?.Dispose();
            throw;
        }
    }

    public static void Stop(string? deviceId = null)
    {
        lock (Sync)
        {
            if (deviceId is not null && !string.Equals(_deviceId, deviceId, StringComparison.OrdinalIgnoreCase)) return;
            var capture = _capture; var output = _output; var device = _device; var enumerator = _enumerator;
            _capture = null; _output = null; _device = null; _enumerator = null; _deviceId = null;
            try { capture?.StopRecording(); } catch { }
            try { output?.Stop(); } catch { }
            capture?.Dispose(); output?.Dispose(); device?.Dispose(); enumerator?.Dispose();
        }
    }
}
