# 🧮 Calculator App - WinForms (.NET 6)

## Project Structure
```
CalculatorApp/
├── CalculatorApp.csproj   ← Project file
├── Program.cs             ← Entry point
├── Form1.cs               ← Calculator logic
├── Form1.Designer.cs      ← UI layout & controls
└── README.md
```

## Requirements
- .NET 6 SDK (Windows)
- Visual Studio 2022 **or** VS Code with C# extension

---

## ▶️ Run Karne Ka Tarika

### Option 1 — Visual Studio 2022
1. `CalculatorApp.csproj` file open karein
2. **F5** press karein ya **Start** button click karein

### Option 2 — Command Line (dotnet CLI)
```bash
cd CalculatorApp
dotnet run
```

### Option 3 — Build & Run .exe
```bash
dotnet publish -c Release -r win-x64 --self-contained
# Output: bin\Release\net6.0-windows\win-x64\publish\CalculatorApp.exe
```

---

## Features
- ➕ Addition, ➖ Subtraction, ✖️ Multiplication, ➗ Division
- 🔢 Decimal support
- ➕/➖ Plus/Minus toggle
- % Percentage button
- ⌫ Backspace
- C Clear
- Operation history display
- ⌨️ Full keyboard support
  - Numbers: 0–9 / NumPad
  - Operators: +, -, *, /
  - Enter = equals
  - Esc = Clear
  - Backspace = delete last digit
- Divide by zero error handling
- iOS-style dark theme (orange accent)

---

## .NET Version Change Karna Chahte Hain?
`CalculatorApp.csproj` mein yeh line change karein:
```xml
<!-- .NET 6 (default) -->
<TargetFramework>net6.0-windows</TargetFramework>

<!-- .NET 8 ke liye -->
<TargetFramework>net8.0-windows</TargetFramework>

<!-- .NET Framework 4.8 ke liye -->
<TargetFramework>net48</TargetFramework>
```
