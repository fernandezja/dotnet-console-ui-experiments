using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

string[] frames = ["⠋", "⠙", "⠹", "⠸", "⠼",
                   "⠴", "⠦", "⠧", "⠇", "⠏"];

try
{
    int i = 0;

    Console.WriteLine(" ");

    while (!Console.KeyAvailable)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.Write($"\r{frames[i % frames.Length]} ");

        Console.ResetColor();
        Console.Write("Awakening the Force... (braille spinner)");

        await Task.Delay(80);
        i++;
    }

    Console.ReadKey(intercept: true);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\r✓ May the Force be with you!".PadRight(Console.WindowWidth - 1));
}
finally
{
    Console.ResetColor();
    Console.CursorVisible = true;
}
