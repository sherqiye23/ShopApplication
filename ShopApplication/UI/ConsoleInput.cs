using System.Text;

namespace ShopApplication.UI;

internal static class ConsoleInput
{
    public static string? ReadLine()
    {
        var text = new StringBuilder();
        var (left, top) = Console.GetCursorPosition();
        if (Console.WindowWidth - left < 5)
        {
            Console.WriteLine();
            (left, top) = Console.GetCursorPosition();
        }

        int cursor = 0;
        int firstVisible = 0;
        int previousLength = 0;
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.Escape:
                    Console.WriteLine();
                    return null;
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return text.ToString();
                case ConsoleKey.LeftArrow when cursor > 0:
                    cursor = PreviousCharacter(text, cursor);
                    break;
                case ConsoleKey.RightArrow when cursor < text.Length:
                    cursor = NextCharacter(text, cursor);
                    break;
                case ConsoleKey.Home:
                    cursor = 0;
                    break;
                case ConsoleKey.End:
                    cursor = text.Length;
                    break;
                case ConsoleKey.Backspace when cursor > 0:
                    int previous = PreviousCharacter(text, cursor);
                    text.Remove(previous, cursor - previous);
                    cursor = previous;
                    break;
                case ConsoleKey.Delete when cursor < text.Length:
                    text.Remove(cursor, NextCharacter(text, cursor) - cursor);
                    break;
                default:
                    if (char.IsControl(key.KeyChar))
                        continue;

                    text.Insert(cursor, key.KeyChar);
                    cursor++;
                    break;
            }

            // Render only the part that fits beside the prompt.
            int width = Math.Max(1, Console.WindowWidth - left - 1);
            firstVisible = Math.Clamp(firstVisible, Math.Max(0, cursor - width), cursor);
            if (firstVisible > 0 && firstVisible < cursor && char.IsLowSurrogate(text[firstVisible]))
                firstVisible++;

            int length = Math.Min(width, text.Length - firstVisible);
            if (firstVisible + length < text.Length && length > 0 &&
                char.IsHighSurrogate(text[firstVisible + length - 1]))
            {
                length--;
            }

            Console.SetCursorPosition(left, top);
            Console.Write(text.ToString(firstVisible, length).PadRight(Math.Max(length, Math.Min(width, previousLength))));
            Console.SetCursorPosition(left + cursor - firstVisible, top);
            previousLength = length;
        }
    }

    private static int PreviousCharacter(StringBuilder text, int index) =>
        index > 1 && char.IsSurrogatePair(text[index - 2], text[index - 1]) ? index - 2 : index - 1;

    private static int NextCharacter(StringBuilder text, int index) =>
        index + 1 < text.Length && char.IsSurrogatePair(text[index], text[index + 1]) ? index + 2 : index + 1;
}