namespace MicMonitorToggle;

internal static class CuePlayer
{
    public static void Play(AppSettings settings)
    {
        if(settings.CueMode=="off")return;
        string path=settings.CueMode=="custom"?settings.CustomCuePath:Path.Combine(AppContext.BaseDirectory,"soft-glass.wav");
        if(!File.Exists(path))throw new FileNotFoundException("The selected cue file could not be found.");
        WaveStream reader=Path.GetExtension(path).Equals(".mp3",StringComparison.OrdinalIgnoreCase)?new Mp3FileReader(path):new WaveFileReader(path);
        WaveOutEvent output=new();
        try
        {
            output.Init(reader); output.PlaybackStopped+=(_,_)=>{output.Dispose();reader.Dispose();}; output.Play();
        }
        catch{output.Dispose();reader.Dispose();throw;}
    }
}
