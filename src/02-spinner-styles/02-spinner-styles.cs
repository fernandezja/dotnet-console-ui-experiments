using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

(string Name, string[] Frames, int Interval, ConsoleColor Color)[] spinners =
[
    ("Braille", ["⠋", "⠙", "⠹", "⠸", "⠼", "⠴", "⠦", "⠧", "⠇", "⠏"], 80, ConsoleColor.Yellow),
    ("Dots",    ["⡀", "⠄", "⠂", "⠁", "⠈", "⠐", "⠠", "⢀"], 80, ConsoleColor.Cyan),
    ("Circle",  ["◐", "◓", "◑", "◒"], 100, ConsoleColor.Magenta),
    ("Classic", ["|", "/", "—", "\\"], 100, ConsoleColor.White),
    ("Blocks",  ["▖", "▘", "▝", "▗"], 100, ConsoleColor.Green),
    ("Pulse",   ["▁", "▂", "▃", "▄", "▅", "▆", "▇", "█"], 80, ConsoleColor.Red),
    ("Arrows",  ["←", "↖", "↑", "↗", "→", "↘", "↓", "↙"], 100, ConsoleColor.Blue),
];

try
{
    Console.WriteLine("Spinner styles (press any key to stop)");
    Console.WriteLine();

    int top = Console.CursorTop;
    foreach (var _ in spinners)
    {
        Console.WriteLine();
    }

    var clock = Stopwatch.StartNew();

    while (!Console.KeyAvailable)
    {
        for (int row = 0; row < spinners.Length; row++)
        {
            var (name, frames, interval, color) = spinners[row];
            var frame = frames[(int)(clock.ElapsedMilliseconds / interval % frames.Length)];

            Console.SetCursorPosition(0, top + row);

            Console.ForegroundColor = color;
            Console.Write($"{frame} ");

            Console.ResetColor();
            Console.Write($"{name,-8} {interval} ms");
        }

        await Task.Delay(10);
    }

    Console.ReadKey(intercept: true);

    Console.SetCursorPosition(0, top + spinners.Length);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✓ Completed!");
}
finally
{
    Console.ResetColor();
    Console.CursorVisible = true;
}
