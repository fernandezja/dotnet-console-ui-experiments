#:package Spectre.Console@0.57.2

using System.Diagnostics;
using System.Reflection;
using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;

Console.OutputEncoding = Encoding.UTF8;

var spinners = typeof(Spinner.Known)
    .GetProperties(BindingFlags.Public | BindingFlags.Static)
    .Where(p => p.PropertyType == typeof(Spinner))
    .Select(p => (p.Name, Spinner: (Spinner)p.GetValue(null)!))
    .OrderBy(s => s.Name)
    .ToList();

var clock = Stopwatch.StartNew();

IRenderable Render()
{
    var items = spinners.Select(s =>
    {
        var frames = s.Spinner.Frames;
        var interval = Math.Max(1, (int)s.Spinner.Interval.TotalMilliseconds);
        var frame = frames[(int)(clock.ElapsedMilliseconds / interval % frames.Count)];

        return new Markup($"[yellow]{Markup.Escape(frame)}[/] {s.Name}");
    });

    return new Rows(
        new Markup($"[bold]Spectre.Console spinners ({spinners.Count})[/] - press any key to stop"),
        new Text(string.Empty),
        new Columns(items) { Expand = false });
}

AnsiConsole.Live(Render()).Start(ctx =>
{
    while (!Console.KeyAvailable)
    {
        ctx.UpdateTarget(Render());
        Thread.Sleep(40);
    }

    Console.ReadKey(intercept: true);
});

AnsiConsole.MarkupLine("[green]✓ Completed![/]");
