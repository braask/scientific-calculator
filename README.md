# Scientific Calculator

A scientific calculator for Windows, written in C# with Windows Forms and .NET 8.

Author: Eeric Brask

<!-- Screenshot: add an image of the calculator window here, for example:
![Scientific calculator](screenshot.png)
-->

## Features

- Digits `0`–`9`, decimal point, and parentheses
- Arithmetic: `+`, `-`, `*`, `/`
- Powers: `^`, `^2`, and `10^`
- Roots: square root (`sqrt`) and nth root (`root(x, y)`)
- Reciprocal (`1/x`), absolute value (`abs`), and factorial (`!`)
- Remainder (`mod(x, y)`)
- Trigonometry: `sin`, `cos`, `tan`
- Logarithms: `log` and `ln`
- Constants: `pi` and `e`
- Scientific notation exponent (`.e`)
- Sign toggle (`+/-`), backspace, and clear
- History panel: double-click a selection in the history to insert it back into the input
- Press Enter to evaluate

## How it works

Expressions are evaluated with [AngouriMath](https://www.nuget.org/packages/AngouriMath)'s `EvalNumerical` extension method.

AngouriMath cannot handle `root` and `mod` in the form this calculator inserts them, so `Calc()` runs first. It scans the text, counting parentheses so that arguments can themselves contain nested expressions, and then:

- rewrites `root(x, y)` to `((x)^(1/(y)))`, which AngouriMath can evaluate
- evaluates `mod(x, y)` first (using C# remainder on the two numeric results) and substitutes that value back into the expression

Only after those rewrites does the calculator call `EvalNumerical`.

## Build and run

This is a Windows Forms app. You need Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

From the repository root:

```bash
dotnet run --project upp3.1.csproj
```

Or open `upp3.1.sln` in Visual Studio and run it from there.

## Known limitations

The `Calc()` pre-parser splits `root` and `mod` arguments on the first comma it sees, without considering commas inside a nested first argument. For example, `root(mod(7, 3), 2)` is split in the wrong place.
