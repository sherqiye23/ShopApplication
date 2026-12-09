using NAudio.Wave;

namespace ShopApplication.UI.Audio
{
    internal sealed class AudioEngine : ISampleProvider, IDisposable
    {
        private const float FadeSeconds = 0.35f;
        private const int MaxEffects = 8;

        private readonly object _lock = new();
        private readonly List<Voice> _effects = new();
        private readonly float _fadeStep = 1f / (FadeSeconds * SongBuilder.SampleRate);

        private WaveOutEvent? _output;
        private float[]? _music;
        private float[]? _pendingMusic;
        private bool _switching;
        private int _musicPosition;
        private float _fade;

        public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(SongBuilder.SampleRate, 1);

        public float MusicGain { get; set; } = 0.15f;
        public float EffectsGain { get; set; } = 0.35f;

        public bool Start()
        {
            try
            {
                _output = new WaveOutEvent { DesiredLatency = 90, NumberOfBuffers = 3 };
                _output.Init(this);
                _output.Play();
                return true;
            }
            catch (Exception)
            {
                _output?.Dispose();
                _output = null;
                return false;
            }
        }

        public void SetMusic(float[]? loop)
        {
            lock (_lock)
            {
                if (ReferenceEquals(loop, _music) && !_switching) return;
                _pendingMusic = loop;
                _switching = true;
            }
        }

        public void Play(float[] effect)
        {
            lock (_lock)
            {
                if (_effects.Count < MaxEffects) _effects.Add(new Voice(effect));
            }
        }

        public int Read(float[] buffer, int offset, int count)
        {
            lock (_lock)
            {
                for (int i = 0; i < count; i++)
                {
                    float sample = 0;

                    if (_switching)
                    {
                        _fade -= _fadeStep;
                        if (_fade <= 0 || _music is null)
                        {
                            _fade = 0;
                            _music = _pendingMusic;
                            _musicPosition = 0;
                            _switching = false;
                        }
                    }
                    else if (_fade < 1)
                    {
                        _fade = Math.Min(1, _fade + _fadeStep);
                    }

                    if (_music is not null)
                    {
                        sample += _music[_musicPosition] * _fade * MusicGain;
                        _musicPosition = (_musicPosition + 1) % _music.Length;
                    }

                    for (int e = _effects.Count - 1; e >= 0; e--)
                    {
                        var voice = _effects[e];
                        sample += voice.Data[voice.Position++] * EffectsGain;
                        if (voice.Position >= voice.Data.Length) _effects.RemoveAt(e);
                    }

                    buffer[offset + i] = Math.Clamp(sample, -1f, 1f);
                }
            }
            return count;
        }

        public void Dispose()
        {
            _output?.Stop();
            _output?.Dispose();
            _output = null;
        }

        private sealed class Voice
        {
            public Voice(float[] data) => Data = data;
            public float[] Data { get; }
            public int Position { get; set; }
        }
    }
}
