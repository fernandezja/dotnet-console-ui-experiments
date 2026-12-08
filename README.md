# dotnet-console-ui-experiments
A collection of .NET console UI experiments featuring loading animations, Unicode spinners, progress bars, ANSI colors, and interactive CLI components using C# and Spectre.Console

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)

## Examples

Each example is a single-file app (no `.csproj` or solution). Run it directly from the repository root.

### 01 - Spinner braille

A simple braille spinner that runs until you press any key.

```powershell
dotnet run .\src\01-spinner-braille\01-spinner-braille.cs
```

![01-spinner-braille](assets/01-spinner-braille.gif)

### 02 - Spinner styles

Seven spinner styles (Braille, Dots, Circle, Classic, Blocks, Pulse, Arrows) animated at once, one per line. Press any key to stop.

```powershell
dotnet run .\src\02-spinner-styles\02-spinner-styles.cs
```

![02-spinner-styles](assets/02-spinner-styles.gif)

### 03 - Spectre.Console spinners

Every spinner included in `Spectre.Console` (`Spinner.Known`) animated at once. Press any key to stop.

```powershell
dotnet run .\src\03-spectre-console-spinners\03-spectre-console-spinners.cs
```

![03-spectre-console-spinners](assets/03-spectre-console-spinners.gif)
