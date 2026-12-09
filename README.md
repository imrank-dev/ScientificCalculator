# Scientific Calculator (.NET 11 WPF)

A Windows desktop scientific calculator built with C# and WPF.

## Requirements
- Windows 10 or Windows 11
- .NET 11 SDK (includes the Windows Desktop runtime)
- Visual Studio 2026 with the .NET desktop development workload (optional)

## Run from PowerShell
Open PowerShell in this folder and run:

```powershell
dotnet --list-sdks
dotnet restore
dotnet run
```

If `dotnet --list-sdks` does not show an 11.0 SDK, install the .NET 11 SDK from:
https://dotnet.microsoft.com/download/dotnet

## Publish a standalone Windows x64 application
```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

The executable is created in:
`bin\Release\net11.0-windows\win-x64\publish\ScientificCalculator.exe`

Self-contained publishing includes the .NET runtime, so the target PC does not need a separate .NET desktop runtime.

## Features
- Standard arithmetic and expression parsing
- Scientific functions: sin, cos, tan, asin, acos, atan, ln, log, square root
- Constants pi and e; powers; percentage; factorial
- Parentheses and operator precedence
- Calculation history (session only)
- Keyboard: Enter to calculate, Escape to clear, Backspace to delete, number/operator keys to enter
- Dark/light theme toggle

Trigonometric functions use degrees. History is kept for the current application session and is cleared when the app closes.
