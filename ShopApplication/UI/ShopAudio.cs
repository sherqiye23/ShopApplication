using ShopApplication.UI.Audio;

namespace ShopApplication.UI;

internal enum SoundCue { Move, Select, Back, Success, Error, Tick }

internal sealed class ShopAudio : IDisposable
{
    private readonly AudioSettings _settings = AudioSettings.Load();
    private readonly AudioEngine? _engine;
    private readonly object _previewLock = new();
    private readonly Dictionary<string, Task<float[]>> _tracks = new();
    private string? _previewTrack;
    private bool _disposed;

    public ShopAudio()
    {
        if (!OperatingSystem.IsWindows())
            return;

        var engine = new AudioEngine();
        if (!engine.Start())
            return;

        _engine = engine;
        ApplyVolumes();
        Preview(CurrentTrack);
    }

    public bool Available => _engine is not null;
    public MusicTrack CurrentTrack => MusicLibrary.Find(_settings.TrackId);

    public int MusicVolume
    {
        get => _settings.MusicVolume;
        set
        {
            _settings.MusicVolume = Math.Clamp(value, 0, 100);
            ApplyVolumes();
            _settings.Save();
        }
    }

    public int EffectsVolume
    {
        get => _settings.EffectsVolume;
        set
        {
            _settings.EffectsVolume = Math.Clamp(value, 0, 100);
            ApplyVolumes();
            _settings.Save();
        }
    }

    public void SelectTrack(MusicTrack track)
    {
        _settings.TrackId = track.Id;
        _settings.Save();
        Preview(track);
    }

    public void Preview(MusicTrack track)
    {
        if (_engine is null)
            return;

        lock (_previewLock)
        {
            if (_disposed || _previewTrack == track.Id)
                return;

            _previewTrack = track.Id;
            if (track.Render is not { } render)
            {
                _engine.SetMusic(null);
                return;
            }

            if (!_tracks.TryGetValue(track.Id, out var samples))
            {
                samples = Task.Run(render);
                _tracks.Add(track.Id, samples);
            }

            _ = ApplyPreview(track.Id, samples);
        }
    }

    public void Play(SoundCue cue)
    {
        if (_engine is null || EffectsVolume == 0)
            return;

        _engine.Play(cue switch
        {
            SoundCue.Move => SoundEffects.Move,
            SoundCue.Select => SoundEffects.Select,
            SoundCue.Back => SoundEffects.Back,
            SoundCue.Success => SoundEffects.Success,
            SoundCue.Error => SoundEffects.Error,
            SoundCue.Tick => SoundEffects.Tick,
            _ => throw new ArgumentOutOfRangeException(nameof(cue))
        });
    }

    public void Dispose()
    {
        lock (_previewLock)
        {
            _disposed = true;
            _engine?.Dispose();
        }
    }

    private async Task ApplyPreview(string trackId, Task<float[]> samples)
    {
        var music = await samples.ConfigureAwait(false);
        lock (_previewLock)
        {
            if (!_disposed && _previewTrack == trackId)
                _engine?.SetMusic(music);
        }
    }

    private void ApplyVolumes()
    {
        if (_engine is null)
            return;

        float music = MusicVolume / 100f;
        float effects = EffectsVolume / 100f;
        _engine.MusicGain = music * music * 0.9f;
        _engine.EffectsGain = effects * effects;
    }
}