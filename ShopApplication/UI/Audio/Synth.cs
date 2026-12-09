namespace ShopApplication.UI.Audio
{
    internal delegate double Oscillator(double phase, double time);

    internal sealed record Instrument(
        Oscillator Wave, double Attack, double Decay, double Sustain, double Release, double Gain);

    internal static class Instruments
    {
        private static double Sin(double phase) => Math.Sin(2 * Math.PI * phase);

        private static double Triangle(double phase)
        {
            double p = phase + 0.25;
            return 1 - 4 * Math.Abs(p - Math.Floor(p) - 0.5);
        }

        private static double Saw(double phase)
        {
            double sum = 0;
            for (int k = 1; k <= 6; k++) sum += Sin(k * phase) / k;
            return sum * 0.55;
        }

        private static double Square(double phase)
        {
            double sum = 0;
            for (int k = 1; k <= 9; k += 2) sum += Sin(k * phase) / k;
            return sum * 0.9;
        }

        public static readonly Instrument Keys = new(
            (p, t) => Sin(p) + 0.35 * Sin(2 * p) * Math.Exp(-t * 5) + 0.12 * Sin(3 * p) * Math.Exp(-t * 9),
            0.005, 1.5, 0.15, 0.3, 0.20);

        public static readonly Instrument Bell = new(
            (p, t) => Sin(p) + 0.4 * Sin(2.76 * p) * Math.Exp(-t * 4) + 0.2 * Sin(5.4 * p) * Math.Exp(-t * 7),
            0.002, 1.0, 0.0, 0.4, 0.17);

        public static readonly Instrument Pluck = new(
            (p, _) => 0.8 * Triangle(p) + 0.2 * Sin(2 * p),
            0.002, 0.35, 0.0, 0.1, 0.20);

        public static readonly Instrument Pad = new(
            (p, _) => (Saw(p) + Saw(p * 1.006) + Saw(p * 0.994)) / 3,
            0.8, 1.0, 0.8, 1.2, 0.10);

        public static readonly Instrument Bass = new(
            (p, _) => Math.Tanh(1.5 * (Sin(p) + 0.3 * Sin(2 * p))) * 0.8,
            0.005, 0.6, 0.6, 0.08, 0.34);

        public static readonly Instrument Chip = new(
            (p, _) => Square(p),
            0.002, 0.15, 0.5, 0.05, 0.09);

        public static readonly Instrument ChipLead = new(
            (p, t) => Square(p * (1 + 0.003 * Sin(5.5 * t))),
            0.004, 0.3, 0.6, 0.06, 0.11);

        public static readonly Instrument ChipBass = new(
            (p, _) => Triangle(p),
            0.002, 0.2, 0.7, 0.03, 0.30);

        public static readonly Instrument Flute = new(
            (p, t) => Triangle(p * (1 + 0.004 * Sin(5 * t))),
            0.03, 0.4, 0.55, 0.12, 0.17);

        public static readonly Instrument Blip = new(
            (p, _) => Sin(p),
            0.002, 0.05, 0.0, 0.02, 0.5);

        public static readonly Instrument Buzz = new(
            (p, _) => Square(p),
            0.002, 0.12, 0.4, 0.04, 0.35);
    }

    internal sealed class SongBuilder
    {
        public const int SampleRate = 44100;

        private readonly float[] _buffer;
        private readonly double _secondsPerBeat;
        private readonly bool _loop;
        private readonly Random _noise = new(1234);

        public SongBuilder(double bpm, double beats, bool loop = true)
        {
            _secondsPerBeat = 60.0 / bpm;
            _loop = loop;
            _buffer = new float[(int)(beats * _secondsPerBeat * SampleRate)];
        }

        public static double Frequency(int midi) => 440.0 * Math.Pow(2, (midi - 69) / 12.0);

        public void Note(double beat, double lengthBeats, int midi, Instrument instrument, double velocity = 1)
        {
            double frequency = Frequency(midi);
            double length = lengthBeats * _secondsPerBeat;
            int total = (int)((length + instrument.Release) * SampleRate);
            int start = SampleAt(beat);

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / SampleRate;
                double value = instrument.Wave(frequency * t, t) * Envelope(instrument, t, length);
                Add(start + i, value * instrument.Gain * velocity);
            }
        }

        public void Chord(double beat, double lengthBeats, IEnumerable<int> notes, Instrument instrument, double velocity = 1)
        {
            foreach (int midi in notes) Note(beat, lengthBeats, midi, instrument, velocity);
        }

        public void Kick(double beat, double velocity = 1)
        {
            int start = SampleAt(beat);
            double phase = 0;
            for (int i = 0; i < SampleRate * 0.3; i++)
            {
                double t = (double)i / SampleRate;
                phase += (45 + 75 * Math.Exp(-t * 30)) / SampleRate;
                Add(start + i, Math.Sin(2 * Math.PI * phase) * Math.Exp(-t * 9) * 0.7 * velocity);
            }
        }

        public void Snare(double beat, double velocity = 1)
        {
            int start = SampleAt(beat);
            for (int i = 0; i < SampleRate * 0.2; i++)
            {
                double t = (double)i / SampleRate;
                double noise = _noise.NextDouble() * 2 - 1;
                double body = Math.Sin(2 * Math.PI * 185 * t) * Math.Exp(-t * 25) * 0.25;
                Add(start + i, (noise * Math.Exp(-t * 20) * 0.3 + body) * velocity);
            }
        }

        public void Hat(double beat, double velocity = 1)
        {
            int start = SampleAt(beat);
            double previous = 0;
            for (int i = 0; i < SampleRate * 0.05; i++)
            {
                double t = (double)i / SampleRate;
                double noise = _noise.NextDouble() * 2 - 1;
                Add(start + i, (noise - previous) * Math.Exp(-t * 70) * 0.10 * velocity);   // crude high-pass
                previous = noise;
            }
        }

        public float[] Build(double lowPassHz = 0, float peak = 0.8f)
        {
            if (lowPassHz > 0) LowPass(lowPassHz);

            float max = 0;
            foreach (float s in _buffer) max = Math.Max(max, Math.Abs(s));
            if (max > 0)
            {
                float scale = peak / max;
                for (int i = 0; i < _buffer.Length; i++) _buffer[i] *= scale;
            }
            return _buffer;
        }

        private static double Envelope(Instrument instrument, double t, double length)
        {
            double Level(double time)
            {
                if (time < instrument.Attack) return time / instrument.Attack;
                double decayed = (time - instrument.Attack) / instrument.Decay;
                return instrument.Sustain + (1 - instrument.Sustain) * Math.Exp(-5 * decayed);
            }

            if (t <= length) return Level(t);
            double released = (t - length) / instrument.Release;
            return released >= 1 ? 0 : Level(length) * (1 - released);
        }

        private void LowPass(double cutoffHz)
        {
            var input = (float[])_buffer.Clone();
            double a = 1 - Math.Exp(-2 * Math.PI * cutoffHz / SampleRate);
            double y = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    y += a * (input[i] - y);
                    if (pass == 1) _buffer[i] = (float)y;
                }
            }
        }

        private int SampleAt(double beat) => (int)(beat * _secondsPerBeat * SampleRate);

        private void Add(int index, double value)
        {
            if (index >= _buffer.Length)
            {
                if (!_loop) return;
                index %= _buffer.Length;
            }
            _buffer[index] += (float)value;
        }
    }
}
