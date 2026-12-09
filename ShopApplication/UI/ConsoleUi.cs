using Domain.Models;

namespace ShopApplication.UI;

internal static class ConsoleUi
{
    private static bool _operationCancelled;

    public static bool Interactive => !Console.IsInputRedirected && !Console.IsOutputRedirected;

    public static string BackHint => Interactive ? "Esc to go back" : "type exit for quit";

    public static string? ReadInput()
    {
        string? input = (Interactive ? ConsoleInput.ReadLine() : Console.ReadLine())?.Trim();
        if (input is null || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            _operationCancelled = true;

        return input;
    }

    public static bool RunMenuAction(Action action)
    {
        _operationCancelled = false;
        action();
        return !_operationCancelled;
    }
    public static ShopAudio? Audio { get; set; }

    public static void Heading(string path)
    {
        Write("  SHOP APPLICATION", ConsoleColor.Cyan, newline: true);
        Write("  " + path, ConsoleColor.White, newline: true);
        Write("  " + new string('─', Math.Clamp(Console.WindowWidth - 4, 1, 57)),
            ConsoleColor.DarkCyan, newline: true);
    }

    public static void Prompt(string text) => Write(Interactive ? $"  › {text}" : text, ConsoleColor.Cyan);
    public static void Info(string message) => Message("•", message, ConsoleColor.Yellow);

    public static void Success(string message)
    {
        Message("✔", message, ConsoleColor.Green);
        Audio?.Play(SoundCue.Success);
    }

    public static void Error(string message)
    {
        Message("✖", message, ConsoleColor.Red);
        Audio?.Play(SoundCue.Error);
    }

    public static void RunOperation(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Error(ex.Message);
        }
    }

    public static void CategoryTable(IEnumerable<Category> categories)
    {
        int nameWidth = TableNameWidth(31);
        Table(["ID", "CATEGORY", "CREATED"], [5, nameWidth, 18],
            categories.Select(category =>
                new[] { category.Id.ToString(), category.Name ?? "", category.CreatedDate.ToString("g") }));
    }

    public static void ProductTable(IEnumerable<Product> products)
    {
        int nameWidth = TableNameWidth(70);
        Table(["ID", "PRODUCT", "QTY", "PRICE", "CATEGORY", "CREATED"],
            [5, nameWidth, 10, 11, 12, 18],
            products.Select(product => new[]
            {
                product.Id.ToString(), product.Name ?? "", product.Count.ToString(),
                product.Price.ToString(), product.Category.Name ?? "", product.CreatedDate.ToString("g")
            }));
    }

    public static void Write(
        string text, ConsoleColor foreground, ConsoleColor? background = null, bool newline = false)
    {
        if (!Interactive)
        {
            if (newline)
                Console.WriteLine(text);
            else
                Console.Write(text);
            return;
        }

        var oldForeground = Console.ForegroundColor;
        var oldBackground = Console.BackgroundColor;
        try
        {
            Console.ForegroundColor = foreground;
            if (background is ConsoleColor color)
                Console.BackgroundColor = color;
            Console.Write(text);
        }
        finally
        {
            Console.ForegroundColor = oldForeground;
            Console.BackgroundColor = oldBackground;
        }

        if (newline)
            Console.WriteLine();
    }

    public static string Fit(string text, int width) =>
        text.Length > width ? text[..(width - 1)] + "…" : text.PadRight(width);

    private static int TableNameWidth(int fixedWidth) =>
        Interactive ? Math.Clamp(Console.WindowWidth - fixedWidth, 10, 32) : 24;

    private static void Message(string icon, string message, ConsoleColor color) =>
        Write(Interactive ? $"  {icon}  {message}" : message, color, newline: true);

    private static void Table(string[] headers, int[] widths, IEnumerable<string[]> rows)
    {
        string Format(string[] cells) => "  " + string.Join("  ",
            cells.Select((cell, index) => Fit(cell, widths[index]))).TrimEnd();

        int tableWidth = widths.Sum() + 2 * (widths.Length - 1);
        if (Interactive && tableWidth + 2 >= Console.WindowWidth)
        {
            foreach (var row in rows)
            {
                for (int index = 0; index < headers.Length; index++)
                    Write($"  {headers[index],-10} {row[index]}", ConsoleColor.Gray, newline: true);
                Console.WriteLine();
            }
            return;
        }

        if (!Interactive)
        {
            var data = rows.ToArray();
            for (int index = 0; index < widths.Length; index++)
            {
                int column = index;
                widths[index] = data.Aggregate(headers[index].Length,
                    (width, row) => Math.Max(width, row[column].Length));
            }
            rows = data;
            tableWidth = widths.Sum() + 2 * (widths.Length - 1);
        }

        Write(Format(headers), ConsoleColor.Cyan, newline: true);
        Write("  " + new string('─', tableWidth),
            ConsoleColor.DarkCyan, newline: true);

        foreach (var row in rows)
            Write(Format(row), ConsoleColor.Gray, newline: true);
    }
}