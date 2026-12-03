# Scientific Calculator

A scientific calculator for Windows, written in C# with Windows Forms and .NET 8.

Author: Eeric Brask

![Scientific calculator](screenshot.png)

## Features

- Digits `0`–`9`, decimal point, and parentheses
- Arithmetic: `+`, `-`, `x` (multiplication), and `÷`
- Powers: `x^2` and `^`
- nth root (`y√x` inserts `root(x, y)`)
- Absolute value (`|x|`) and factorial (`n!`)
- Remainder (`mod` inserts `mod(x, y)`)
- Scientific notation (`exp` inserts `.e`)
- Trigonometry: `sin(x)`, `cos(x)`, and `tan(x)`
- Logarithms: `log` and `ln`
- Constants: `pi` and `e`
- Sign change (`±`), backspace (`⌫`), and clear (`CE`)
- History panel: double-click selected text to insert it back into the input
- Press Enter or `=` to evaluate

## Usage

Type an expression in the input box, or click the buttons to insert numbers and functions.

`y√x` and `mod` take two arguments. They insert `root(x, y)` and `mod(x, y)`; replace `x` and `y` with your values, separated by a comma. For example, `root(8, 3)` is the cube root of 8, and `mod(10, 3)` is the remainder when 10 is divided by 3.

Press Enter or `=` to evaluate. `CE` clears the input. `⌫` deletes the character before the cursor.

The expression is added to the history panel on the right. Double-click text there to insert the selected text back into the input.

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

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.
