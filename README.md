
# Spreadsheet Application

An interactive spreadsheet application built with **C#, .NET 10, and Blazor**, combining a custom spreadsheet engine with a graphical user interface.

The project demonstrates object-oriented programming, data structures, formula evaluation, dependency management, automated testing, and interactive web development.

## Application Preview
<img width="1344" height="725" alt="Capture d&#39;écran 2026-12-07 184954" src="https://github.com/user-attachments/assets/1bbe2a21-e2e5-45b9-919f-f2d74c1772de" />


## Features

### Interactive Spreadsheet Interface

- Interactive spreadsheet grid built with Blazor.
- Select and edit individual cells.
- Enter text, numbers, and mathematical formulas.
- Display calculated values in the spreadsheet.
- Automatically update dependent cells.
- Clear spreadsheet contents.
- Undo and redo spreadsheet changes.
- Save and load spreadsheets.
- Create charts from selected spreadsheet data.
- Navigate between the spreadsheet and About pages.

### Formula Evaluation

- Parse and evaluate mathematical expressions.
- Support addition, subtraction, multiplication, and division.
- Handle parentheses and operator precedence.
- Support references to other spreadsheet cells.
- Validate mathematical expressions.
- Detect invalid formulas and references.

### Dependency Graph

- Track relationships between spreadsheet cells.
- Identify which cells depend on other cells.
- Recalculate affected cells when referenced values change.
- Detect circular dependencies.
- Manage dependency relationships using a directed graph.

### Save and Load

- Serialize spreadsheet data using JSON.
- Save spreadsheet contents to files.
- Load previously saved spreadsheets.
- Restore cell contents and calculated values.

### Undo and Redo

- Undo spreadsheet edits.
- Redo previously undone changes.
- Manage changes through the graphical interface.

### Automated Testing

- Unit testing with MSTest.
- Formula evaluation tests.
- Dependency graph tests.
- Spreadsheet functionality tests.
- Validation and exception-handling tests.

## Technologies Used

| Technology | Purpose |
|------------|---------|
| C# | Application logic |
| .NET 10 | Application framework |
| Blazor | Interactive web interface |
| Razor Components | User interface |
| CSS | Application styling |
| JSON | Data serialization |
| MSTest | Automated testing |
| Git & GitHub | Version control |
| JetBrains Rider | Development environment |

## Project Architecture

The application is organized into independent components to separate responsibilities and improve maintainability.

### DependencyGraph

Implements a directed graph to manage relationships between cells and support recalculation when dependencies change.

### Formula

Handles the parsing, validation, and evaluation of mathematical expressions containing operators, parentheses, and cell references.

### Spreadsheets

Implements the core spreadsheet engine, including cell contents, calculated values, dependency tracking, recalculation, and file operations.

### GUI

Provides an interactive graphical user interface built with Blazor.

Users can edit spreadsheet cells, apply changes, manage Undo/Redo operations, save and load files, and work with charts.

The application also includes a dedicated About page.

### Testing

Three testing projects validate the application's core functionality:

- DependencyGraphTests
- FormulaTests
- SpreadsheetTests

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

**2. Navigate to the project**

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

**5. Run the graphical interface**

```bash
dotnet run --project GUI/GUI.csproj
```

**6. Open the application**

Open the localhost address displayed in your terminal.

The application will launch in your web browser.

## Running Tests

Run the automated tests using:

```bash
dotnet test Spreadsheet.sln
```

## Example Usage

Users can enter values and formulas into spreadsheet cells.

For example:

| Cell | Content |
|------|---------|
| A1 | 10 |
| A2 | 20 |
| A3 | =A1+A2 |
| B1 | =A3*2 |

Expected calculated values:

- A3 = 30
- B1 = 60

Changing A1 or A2 triggers recalculation of dependent cells.

## Technical Highlights

This project demonstrates experience with:

- Object-oriented programming in C#.
- Graph-based data structures and algorithms.
- Mathematical expression parsing and evaluation.
- Dependency tracking and automatic recalculation.
- Exception handling and input validation.
- JSON serialization and file management.
- Interactive web development with Blazor.
- Event-driven user interfaces.
- Automated testing using MSTest.
- Modular software architecture.

## Development Status

**Status: Functional Application — Further Improvements Planned**

The spreadsheet engine and graphical user interface have been implemented.

### Future Improvements

- [ ] Improve the visual design and responsiveness.
- [ ] Expand chart customization.
- [ ] Add additional keyboard shortcuts.
- [ ] Improve performance for larger spreadsheets.
- [ ] Expand automated test coverage.
- [ ] Add a demonstration video.

## Author

**Celia Ahui**

Computer Science & Mathematics Student

[GitHub Profile](https://github.com/celiaahui)
