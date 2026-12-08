
# Spreadsheet Application

An interactive spreadsheet application built with **C#, .NET 10, and Blazor**, combining a custom spreadsheet engine with a graphical user interface.

The project demonstrates object-oriented programming, algorithm design, dependency management, formula evaluation, automated testing, and interactive web development.

## Features

### Interactive Spreadsheet Interface

- Interactive spreadsheet grid built with Blazor.
- Select and edit spreadsheet cells.
- Enter text, numerical values, and formulas.
- Display calculated cell values.
- Apply changes and update dependent cells.
- Clear spreadsheet contents.
- Undo and redo spreadsheet edits.
- Save and load spreadsheet files.
- Navigate between the spreadsheet interface and the About page.

### Formula Evaluation

- Parse and evaluate mathematical expressions.
- Support arithmetic operators and parentheses.
- Handle spreadsheet cell references.
- Apply operator precedence.
- Validate formula syntax.
- Detect and handle invalid formulas.

### Dependency Management

- Track dependencies between spreadsheet cells.
- Maintain relationships between referenced and dependent cells.
- Automatically recalculate affected values when cell contents change.
- Detect circular dependencies.
- Use a directed graph to manage recalculation order.

### File Management

- Save spreadsheet data using JSON serialization.
- Load previously saved spreadsheets.
- Preserve cell contents across sessions.
- Restore spreadsheet data through the graphical interface.

### Automated Testing

- Unit tests written with MSTest.
- Tests for formula parsing and evaluation.
- Tests for dependency graph operations.
- Tests for spreadsheet behavior and exception handling.

## Technologies Used

| Technology | Purpose |
|------------|---------|
| C# | Application logic and spreadsheet engine |
| .NET 10 | Application framework |
| Blazor | Interactive graphical user interface |
| Razor Components | UI structure and event handling |
| CSS | Interface styling |
| JSON | Spreadsheet serialization |
| MSTest | Automated unit testing |
| Git & GitHub | Version control |
| JetBrains Rider | Development environment |

## Project Architecture

The application is divided into independent components to separate responsibilities and improve maintainability.

### DependencyGraph

Manages relationships between spreadsheet cells using a directed graph. It determines which cells depend on others and supports dependency updates.

### Formula

Parses, validates, and evaluates mathematical expressions, including expressions containing spreadsheet cell references.

### Spreadsheets

Implements the spreadsheet engine, including cell contents, calculated values, dependency tracking, recalculation, and file serialization.

### GUI

Provides an interactive web interface built with Blazor.

The interface allows users to interact with the spreadsheet engine through a visual grid, edit cells, manage changes, and save or load spreadsheet data.

The application also includes a dedicated About page.

### Testing Projects

DependencyGraphTests, FormulaTests, and SpreadsheetTests contain automated tests for the application's core components.

## Project Structure

```text
SpreadSheet-Application/
├── DependencyGraph/
├── DependencyGraphTests/
├── Formula/
├── FormulaTests/
├── Spreadsheets/
├── SpreadsheetTests/
├── GUI/
│   ├── Components/
│   │   ├── Layout/
│   │   └── Pages/
│   │       ├── About.razor
│   │       ├── SpreadsheetPage.razor
│   │       └── SpreadsheetPage.razor.cs
│   ├── wwwroot/
│   ├── GUI.csproj
│   └── Program.cs
├── Spreadsheet.sln
├── .gitignore
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- JetBrains Rider, Visual Studio, or another compatible C# editor
- A modern web browser

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/celiaahui/SpreadSheet-Application.git
```

**2. Navigate to the project directory**

```bash
cd SpreadSheet-Application
```

**3. Restore dependencies**

```bash
dotnet restore Spreadsheet.sln
```

**4. Build the solution**

```bash
dotnet build Spreadsheet.sln
```

**5. Run the application**

```bash
dotnet run --project GUI/GUI.csproj
```

**6. Open the application**

Open the localhost address displayed in the terminal.

You can now interact with the spreadsheet through your web browser.

## Running Tests

Run the automated test projects using:

```bash
dotnet test Spreadsheet.sln
```

## Screenshots

### Spreadsheet Application Interface

![Spreadsheet Application](<Capture d’écran 2026-12-07 184954.png>)


Screenshots of the application will be added to demonstrate:

- The spreadsheet interface
- Cell editing and formula evaluation
- Undo and redo functionality
- Save and load operations

## Technical Highlights

This project demonstrates:

- Object-oriented programming and modular software design.
- Graph-based dependency management.
- Mathematical expression parsing and evaluation.
- Exception handling and input validation.
- JSON serialization and file management.
- Interactive UI development using Blazor.
- Event-driven programming.
- Automated unit testing and debugging.

## Development Status

**Status: Functional Application — Further Improvements Planned**

The spreadsheet engine and graphical user interface have been implemented.

### Future Improvements

- [ ] Add screenshots and a demonstration video.
- [ ] Improve the user interface and responsiveness.
- [ ] Expand spreadsheet editing capabilities.
- [ ] Add additional keyboard shortcuts.
- [ ] Increase automated test coverage.
- [ ] Improve performance for larger spreadsheets.

## Author

**Celia Ahui**

Computer Science & Mathematics Student

[GitHub Profile](https://github.com/celiaahui)
