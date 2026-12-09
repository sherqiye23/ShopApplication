using ShopApplication.UI.Audio;

namespace ShopApplication.UI;

internal sealed record MenuOption(int Number, string Label, Action? Action = null)
{
    public Func<string>? DynamicLabel { get; init; }
    public string? Description { get; init; }
    public Action? Focus { get; init; }
    public Action<int>? Adjust { get; init; }

    public string DisplayLabel => DynamicLabel?.Invoke() ?? Label;
}

internal static class MenuScreen
{
    public static void Welcome()
    {
        Console.Clear();
        ConsoleUi.Heading("Inventory");
        ConsoleUi.Write("  Opening shop", ConsoleColor.Cyan);
        for (int step = 0; step < 6; step++)
        {
            Thread.Sleep(45);
            ConsoleUi.Write(" ▰", ConsoleColor.Cyan);
        }
        Console.WriteLine();
        ConsoleUi.Audio?.Play(SoundCue.Select);
    }

    public static void Run(
        string path, string description, IReadOnlyList<MenuOption> options, int back, bool pauseAfterAction = true)
    {
        int selected = 0;
        while (true)
        {
            int? index = ReadChoice(path, description, options, back, selected);
            if (index is null)
                return;

            selected = index.Value;
            var option = options[selected];

            if (option.Action is null)
                return;

            if (!ConsoleUi.Interactive || !pauseAfterAction)
            {
                option.Action();
                continue;
            }

            Console.Clear();
            ConsoleUi.Heading($"{path} / {option.Label}");
            Console.WriteLine();

            if (ConsoleUi.RunMenuAction(option.Action))
            {
                Console.WriteLine();
                ConsoleUi.Write("  Press any key to return to the menu", ConsoleColor.DarkGray, newline: true);
                Console.ReadKey(intercept: true);
            }

            ConsoleUi.Audio?.Play(SoundCue.Back);
        }
    }

    public static void AudioSettings()
    {
        if (ConsoleUi.Audio is not { } audio)
            return;

        const int step = 10;
        void AdjustEffects(int volume)
        {
            audio.EffectsVolume = volume;
            audio.Play(SoundCue.Tick);
        }

        MenuOption[] options =
        [
            new(1, "Music", () => SelectTrack(audio))
            {
                DynamicLabel = () => $"Music: {audio.CurrentTrack.Name}",
                Description = "Choose a background track. Moving through the list previews each track."
            },
            new(2, "Music volume", () => audio.MusicVolume = NextVolume(audio.MusicVolume))
            {
                DynamicLabel = () => $"Music volume    {VolumeBar(audio.MusicVolume)}",
                Description = "Use ← and → to adjust the background music.",
                Adjust = direction => audio.MusicVolume += direction * step
            },
            new(3, "Effects volume", () => AdjustEffects(NextVolume(audio.EffectsVolume)))
            {
                DynamicLabel = () => $"Effects volume  {VolumeBar(audio.EffectsVolume)}",
                Description = "Adjust the menu and notification sounds. 0% turns them off.",
                Adjust = direction => AdjustEffects(audio.EffectsVolume + direction * step)
            },
            new(0, "Back") { Description = "Return to the main menu." }
        ];

        string description = audio.Available
            ? "Choose music and adjust the audio levels"
            : "Audio output is unavailable on this terminal.";

        int selected = 0;
        while (true)
        {
            int? index = ReadChoice("Home / Settings", description, options, back: 0, selected);
            if (index is null || options[index.Value].Action is not { } action)
                return;

            selected = index.Value;
            action();
        }

        static int NextVolume(int volume) => volume >= 100 ? 0 : Math.Min(100, volume + step);
    }

    private static void SelectTrack(ShopAudio audio)
    {
        var current = audio.CurrentTrack;
        var tracks = MusicLibrary.Tracks;
        var options = tracks.Select((track, index) => new MenuOption(index + 1,
            track.Id == current.Id ? $"● {track.Name}" : $"  {track.Name}")
        {
            Description = track.Description,
            Focus = () => audio.Preview(track)
        }).ToList();
        options.Add(new(0, "Back")
        {
            Description = "Keep the current track.",
            Focus = () => audio.Preview(current)
        });

        int start = tracks.ToList().IndexOf(current);
        int? index = ReadChoice("Home / Settings / Music",
            "Move to preview a track. Press Enter to keep it.", options, back: 0, start);

        if (index is int choice && choice < tracks.Count)
            audio.SelectTrack(tracks[choice]);
        else
            audio.Preview(current);
    }

    private static string VolumeBar(int volume)
    {
        int filled = volume / 10;
        return new string('■', filled) + new string('·', 10 - filled) + $" {volume,3}%";
    }

    private static int? ReadChoice(
        string path, string description, IReadOnlyList<MenuOption> options, int back, int selected)
    {
        if (!ConsoleUi.Interactive)
            return ReadNumberedMenu(path, options);

        options[selected].Focus?.Invoke();
        while (true)
        {
            Draw(path, description, options, selected);
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    selected = (selected + options.Count - 1) % options.Count;
                    break;
                case ConsoleKey.DownArrow:
                    selected = (selected + 1) % options.Count;
                    break;
                case ConsoleKey.Home:
                    selected = 0;
                    break;
                case ConsoleKey.End:
                    selected = options.Count - 1;
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.RightArrow:
                    options[selected].Adjust?.Invoke(key.Key == ConsoleKey.RightArrow ? 1 : -1);
                    continue;
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    ConsoleUi.Audio?.Play(SoundCue.Select);
                    return selected;
                case ConsoleKey.Escape:
                case ConsoleKey.Backspace:
                    ConsoleUi.Audio?.Play(SoundCue.Back);
                    return FindOption(options, back);
                default:
                    if (key.KeyChar is >= '0' and <= '9' &&
                        FindOption(options, key.KeyChar - '0') is int index)
                    {
                        ConsoleUi.Audio?.Play(SoundCue.Select);
                        return index;
                    }

                    continue;
            }
            ConsoleUi.Audio?.Play(SoundCue.Move);
            options[selected].Focus?.Invoke();
        }
    }

    private static void Draw(
        string path, string description, IReadOnlyList<MenuOption> options, int selected)
    {
        Console.Clear();
        ConsoleUi.Heading(path);
        ConsoleUi.Write("  " + description, ConsoleColor.Gray, newline: true);
        Console.WriteLine();

        int width = Math.Min(57, Math.Max(1, Console.WindowWidth - 4));
        for (int index = 0; index < options.Count; index++)
        {
            var option = options[index];
            bool active = index == selected;
            string text = $"{(active ? "›" : " ")}  {option.Number}   {option.DisplayLabel}";
            Console.Write("  ");
            ConsoleUi.Write(ConsoleUi.Fit(text, width),
                active ? ConsoleColor.Black : ConsoleColor.White,
                active ? ConsoleColor.Cyan : null, newline: true);
        }

        Console.WriteLine();
        if (options[selected].Description is { } details)
            ConsoleUi.Write("  " + details, ConsoleColor.Gray, newline: true);

        string controls = options.Any(option => option.Adjust is not null)
            ? "  ↑ ↓  Move    ← →  Adjust    Enter  Select    Esc  Back"
            : "  ↑ ↓  Move     Enter  Select     Esc  Back";
        ConsoleUi.Write(controls, ConsoleColor.DarkGray, newline: true);
    }

    private static int? ReadNumberedMenu(string path, IReadOnlyList<MenuOption> options)
    {
        Console.WriteLine($"\n{path}");
        foreach (var option in options)
            Console.WriteLine($"{option.Number}. {option.Label}");

        while (true)
        {
            Console.Write("SELECT OPTION: ");
            string? input = Console.ReadLine()?.Trim();
            if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                return null;

            if (int.TryParse(input, out int number) && FindOption(options, number) is int index)
                return index;

            ConsoleUi.Error("Please enter a menu number from the list.");
        }
    }

    private static int? FindOption(IReadOnlyList<MenuOption> options, int number)
    {
        for (int index = 0; index < options.Count; index++)
        {
            if (options[index].Number == number)
                return index;
        }

        return null;
    }
}