namespace ShopApplication.UI.Audio
{
    internal sealed record MusicTrack(string Id, string Name, string Description, Func<float[]>? Render);

    internal static class MusicLibrary
    {
        public const string OffId = "off";

        public static readonly IReadOnlyList<MusicTrack> Tracks = new[]
        {
            new MusicTrack("lofi-shop", "Lo-fi Shop", "Slow, warm electric piano with a soft swing beat.", LofiShop),
            new MusicTrack("morning-coffee", "Morning Coffee", "Bright and light, a friendly flute melody.", MorningCoffee),
            new MusicTrack("night-market", "Night Market", "Moody minor pads and plucked arpeggios.", NightMarket),
            new MusicTrack("retro-arcade", "Retro Arcade", "Upbeat 8-bit chiptune.", RetroArcade),
            new MusicTrack("calm-ambient", "Calm Ambient", "No drums. Slow pads and distant bells.", CalmAmbient),
            new MusicTrack(OffId, "Off", "No background music.", null)
        };

        public static MusicTrack Find(string? id) =>
            Tracks.FirstOrDefault(t => t.Id == id) ?? Tracks[0];

        private static float[] LofiShop()
        {
            var s = new SongBuilder(bpm: 76, beats: 32);
            int[][] chords = { new[] { 57, 60, 64, 67 }, new[] { 53, 57, 60, 64 }, new[] { 55, 59, 60, 64 }, new[] { 55, 59, 62, 65 } };
            int[] roots = { 45, 41, 48, 43 };

            for (int bar = 0; bar < 8; bar++)
            {
                double b = bar * 4;
                var chord = chords[bar % 4];
                s.Chord(b, 1.5, chord, Instruments.Keys, 0.9);
                s.Chord(b + 2.5, 1.2, chord, Instruments.Keys, 0.6);
                s.Note(b, 1.5, roots[bar % 4], Instruments.Bass);
                s.Note(b + 2.5, 0.4, roots[bar % 4], Instruments.Bass, 0.8);
                s.Note(b + 3, 0.9, roots[bar % 4] + 7, Instruments.Bass, 0.7);

                s.Kick(b); s.Kick(b + 2.5, 0.8);
                s.Snare(b + 1, 0.7); s.Snare(b + 3, 0.7);
                for (int h = 0; h < 8; h++) s.Hat(b + h * 0.5 + (h % 2 == 1 ? 0.07 : 0), h % 2 == 0 ? 0.6 : 0.4);
            }

            Melody(s, seed: 7, firstBar: 4, bars: 4, scale: new[] { 69, 72, 74, 76, 79, 81, 84 },
                chordAt: bar => chords[bar % 4], rhythm: new[] { 0, 0.75, 1.5, 2.5, 3 }, length: 0.5, Instruments.Bell);

            return s.Build(lowPassHz: 3500);
        }

        private static float[] MorningCoffee()
        {
            var s = new SongBuilder(bpm: 104, beats: 32);
            int[][] chords = { new[] { 55, 59, 62 }, new[] { 54, 57, 62 }, new[] { 55, 59, 64 }, new[] { 55, 60, 64 } };
            int[] roots = { 43, 50, 52, 48 };

            for (int bar = 0; bar < 8; bar++)
            {
                double b = bar * 4;
                var chord = chords[bar % 4];
                foreach (double off in new[] { 0.5, 1.5, 2.5, 3.5 }) s.Chord(b + off, 0.4, chord, Instruments.Keys, 0.55);
                s.Note(b, 1.5, roots[bar % 4], Instruments.Bass);
                s.Note(b + 2, 1.5, roots[bar % 4], Instruments.Bass, 0.8);

                s.Kick(b, 0.8); s.Kick(b + 2, 0.7);
                s.Snare(b + 1, 0.5); s.Snare(b + 3, 0.5);
                for (int h = 0; h < 8; h++) s.Hat(b + h * 0.5, 0.4);
            }

            Melody(s, seed: 21, firstBar: 0, bars: 8, scale: new[] { 67, 69, 71, 74, 76, 79, 81 },
                chordAt: bar => chords[bar % 4], rhythm: new[] { 0, 1, 1.5, 2.5, 3 }, length: 0.5, Instruments.Flute);

            return s.Build(lowPassHz: 5000);
        }

        private static float[] NightMarket()
        {
            var s = new SongBuilder(bpm: 88, beats: 32);
            int[][] chords = { new[] { 62, 65, 69 }, new[] { 58, 62, 65 }, new[] { 57, 60, 65 }, new[] { 55, 60, 64 } };
            int[] roots = { 50, 46, 41, 48 };
            int[] arpeggio = { 0, 1, 2, 1, 0, 2, 1, 2 };

            for (int bar = 0; bar < 8; bar++)
            {
                double b = bar * 4;
                var chord = chords[bar % 4];
                s.Chord(b, 4, chord.Select(n => n - 12), Instruments.Pad);
                for (int i = 0; i < 8; i++) s.Note(b + i * 0.5, 0.4, chord[arpeggio[i]] + 12, Instruments.Pluck, i % 2 == 0 ? 0.8 : 0.55);
                s.Note(b, 2.5, roots[bar % 4], Instruments.Bass);
                s.Note(b + 3, 0.8, roots[bar % 4], Instruments.Bass, 0.7);

                s.Kick(b); s.Kick(b + 2.5, 0.7);
                s.Snare(b + 1, 0.6); s.Snare(b + 3, 0.6);
                for (int h = 0; h < 8; h++) s.Hat(b + h * 0.5, 0.3);
            }

            Melody(s, seed: 3, firstBar: 4, bars: 4, scale: new[] { 74, 77, 79, 81, 84, 86 },
                chordAt: bar => chords[bar % 4], rhythm: new[] { 0, 1.5, 2, 3 }, length: 0.9, Instruments.Keys);

            return s.Build(lowPassHz: 4000);
        }

        private static float[] RetroArcade()
        {
            var s = new SongBuilder(bpm: 128, beats: 32);
            int[][] chords = { new[] { 60, 64, 67 }, new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 55, 59, 62 } };
            int[] roots = { 48, 45, 41, 43 };
            int[] pattern = { 0, 1, 2, 1 };

            for (int bar = 0; bar < 8; bar++)
            {
                double b = bar * 4;
                var chord = chords[bar % 4];
                for (int k = 0; k < 16; k++) s.Note(b + k * 0.25, 0.2, chord[pattern[k % 4]] + 12, Instruments.Chip, 0.7);
                for (int e = 0; e < 8; e++) s.Note(b + e * 0.5, 0.4, roots[bar % 4] + (e % 2 == 0 ? 0 : 12), Instruments.ChipBass);

                for (int k = 0; k < 4; k++) s.Kick(b + k, 0.7);
                s.Snare(b + 1, 0.6); s.Snare(b + 3, 0.6);
                for (int h = 0; h < 8; h++) s.Hat(b + h * 0.5, 0.5);
            }

            Melody(s, seed: 11, firstBar: 4, bars: 4, scale: new[] { 72, 74, 76, 77, 79, 81, 83, 84 },
                chordAt: bar => chords[bar % 4], rhythm: new[] { 0, 0.5, 1, 1.5, 2.5, 3, 3.5 }, length: 0.45, Instruments.ChipLead);

            return s.Build(lowPassHz: 7000);
        }

        private static float[] CalmAmbient()
        {
            var s = new SongBuilder(bpm: 64, beats: 32);
            int[][] chords = { new[] { 48, 55, 59, 64 }, new[] { 45, 52, 55, 60 }, new[] { 41, 48, 52, 57 }, new[] { 43, 50, 52, 59 } };

            for (int bar = 0; bar < 8; bar++)
                s.Chord(bar * 4, 4, chords[bar % 4], Instruments.Pad, 1.2);

            Melody(s, seed: 5, firstBar: 0, bars: 8, scale: new[] { 72, 74, 76, 79, 81, 84, 86, 88 },
                chordAt: bar => chords[bar % 4], rhythm: new[] { 0, 1.5, 2.5 }, length: 1.2, Instruments.Bell, restChance: 0.4);

            return s.Build(lowPassHz: 2800);
        }

        private static void Melody(SongBuilder s, int seed, int firstBar, int bars, int[] scale,
            Func<int, int[]> chordAt, double[] rhythm, double length, Instrument instrument, double restChance = 0.15)
        {
            var random = new Random(seed);
            int index = scale.Length / 2;
            int[] steps = { -2, -1, -1, 0, 1, 1, 2 };

            for (int bar = firstBar; bar < firstBar + bars; bar++)
            {
                var chordClasses = chordAt(bar).Select(n => n % 12).ToHashSet();

                for (int i = 0; i < rhythm.Length; i++)
                {
                    if (i == 0)
                    {
                        index = Enumerable.Range(0, scale.Length)
                            .Where(j => chordClasses.Contains(scale[j] % 12))
                            .DefaultIfEmpty(index)
                            .OrderBy(j => Math.Abs(j - index))
                            .First();
                    }
                    else
                    {
                        if (random.NextDouble() < restChance) continue;
                        index = Math.Clamp(index + steps[random.Next(steps.Length)], 0, scale.Length - 1);
                    }

                    double next = i + 1 < rhythm.Length ? rhythm[i + 1] : 4;
                    double noteLength = Math.Min(length, next - rhythm[i]);
                    s.Note(bar * 4 + rhythm[i], noteLength, scale[index], instrument, i == 0 ? 1 : 0.8);
                }
            }
        }
    }

    internal static class SoundEffects
    {
        public static readonly float[] Move = Build(0.06, s => s.Note(0, 0.02, 96, Instruments.Blip, 0.5));
        public static readonly float[] Select = Build(0.2, s => { s.Note(0, 0.05, 81, Instruments.Blip); s.Note(0.06, 0.06, 88, Instruments.Blip); });
        public static readonly float[] Back = Build(0.2, s => { s.Note(0, 0.05, 84, Instruments.Blip); s.Note(0.06, 0.06, 77, Instruments.Blip); });
        public static readonly float[] Tick = Build(0.06, s => s.Note(0, 0.02, 91, Instruments.Blip, 0.6));
        public static readonly float[] Success = Build(0.8, s =>
        {
            s.Note(0, 0.07, 79, Instruments.Bell); s.Note(0.08, 0.07, 83, Instruments.Bell); s.Note(0.16, 0.2, 86, Instruments.Bell);
        });
        public static readonly float[] Error = Build(0.4, s =>
        {
            s.Note(0, 0.1, 57, Instruments.Buzz); s.Note(0.13, 0.18, 54, Instruments.Buzz);
        });

        private static float[] Build(double seconds, Action<SongBuilder> compose)
        {
            var builder = new SongBuilder(bpm: 60, beats: seconds, loop: false);
            compose(builder);
            return builder.Build(peak: 0.5f);
        }
    }
}
