// <copyright file="SpreadsheetPage.razor.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

using System.Diagnostics;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Spreadsheets;
using Formula;


namespace GUI.Components.Pages;

/// <summary>
/// TODO: Fill in
/// </summary>
public partial class SpreadsheetPage
{
    /// <summary>
    /// Based on your computer, you could shrink/grow this value based on performance.
    /// </summary>
    private const int Rows = 50;

    /// <summary>
    /// Number of columns, which will be labeled A-Z.
    /// </summary>
    private const int Cols = 26;

    /// <summary>
    /// Provides an easy way to convert from an index to a letter (0 -> A)
    /// </summary>
    private char[] Alphabet { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();


    /// <summary>
    ///   Gets or sets the name of the file to be saved
    /// </summary>
    private string FileSaveName { get; set; } = "Spreadsheet.sprd";


    /// <summary>
    ///   <para> Gets or sets the data for all the cells in the spreadsheet GUI. </para>
    ///   <remarks>Backing Store for HTML</remarks>
    /// </summary>
    private string[,] CellsBackingStore { get; set; } = new string[Rows, Cols];

    /// <summary>
    /// Zero-based row index of the selected cell. Defaults to 0 for A1.
    /// </summary>
    private int selectedRow = 0;
    
    /// <summary>
    /// Zero-based column index of the selected cell. Defaults to 0 for A1.
    /// </summary>
    private int selectedCol = 0;
    
    /// <summary>
    /// Gets the name of the selected cell, such as A1 or B3.
    /// </summary>
    private string SelectedCellName => $"{Alphabet[selectedCol]}{selectedRow + 1}";
    
    /// <summary>
    /// Stores the spreadsheet data and calculates cell values.
    /// </summary>
    private Spreadsheet spreadsheet = new Spreadsheet();

    /// <summary>
    /// Indicates whether the selected cell is being edited in the grid.
    /// </summary>
    private bool editingCell;
    
    /// <summary>
    /// Requests focus on the cell editor after it is displayed.
    /// </summary>
    private bool focusCellEditor;
    
    /// <summary>
    /// Stores spreadsheet states that can be restored with Undo.
    /// </summary>
    private readonly Stack<string> undoHistory = new();

    /// <summary>
    /// Stores spreadsheet states that can be restored with Redo.
    /// </summary>
    private readonly Stack<string> redoHistory = new();
    
    
    /// <summary>
    /// Gets the selected cell's value as text.
    /// </summary>
    private string SelectedCellValue => spreadsheet.GetCellValue(SelectedCellName).ToString() ?? "";

    private string SelectedCellContents { get; set; } = "";

    private string ErrorMessage { get; set; } = "";
    
    // The first and last cells defining the selected range.
    private int rangeStartRow;
    private int rangeStartCol;
    private int rangeEndRow;
    private int rangeEndCol;

    /// <summary>
    /// Gets the selected range in spreadsheet notation.
    /// </summary>
    private string SelectedRange =>
        $"{Alphabet[Math.Min(rangeStartCol, rangeEndCol)]}" +
        $"{Math.Min(rangeStartRow, rangeEndRow) + 1}:" +
        $"{Alphabet[Math.Max(rangeStartCol, rangeEndCol)]}" +
        $"{Math.Max(rangeStartRow, rangeEndRow) + 1}";
    
    /// <summary>
    /// Gets or sets the requested chart type.
    /// </summary>
    private string selectedChartType = "bar";
    
    /// <summary>
    /// Determines whether rows or columns represent series.
    /// </summary>
    private string chartDirection = "rows";
    
    /// <summary>
    /// Stores an error encountered when generating a chart.
    /// </summary>
    private string chartError = "";
    
    /// <summary>
    /// Creates a chart using the current selection.
    /// Empty cells, text and formula errors are represented as missing data.
    /// </summary>
    private async Task CreateChart()
    {
        int firstRow = Math.Min(rangeStartRow, rangeEndRow);
        int lastRow = Math.Max(rangeStartRow, rangeEndRow);
        int firstCol = Math.Min(rangeStartCol, rangeEndCol);
        int lastCol = Math.Max(rangeStartCol, rangeEndCol);
    
        bool byRows = chartDirection == "rows";
    
        var labels = new List<string>();
        var seriesNames = new List<string>();
        var seriesValues = new List<List<double?>>();
    
        // Labels identify positions along the chart.
        if (byRows)
        {
            for (int col = firstCol; col <= lastCol; col++)
            {
                labels.Add(Alphabet[col].ToString());
            }
        }
        else
        {
            for (int row = firstRow; row <= lastRow; row++)
            {
                labels.Add((row + 1).ToString());
            }
        }
    
        int seriesCount = byRows
            ? lastRow - firstRow + 1
            : lastCol - firstCol + 1;
    
        for (int series = 0; series < seriesCount; series++)
        {
            var values = new List<double?>();
    
            seriesNames.Add(byRows
                ? $"Row {firstRow + series + 1}"
                : $"Column {Alphabet[firstCol + series]}");
    
            for (int position = 0; position < labels.Count; position++)
            {
                int row = byRows
                    ? firstRow + series
                    : firstRow + position;
    
                int col = byRows
                    ? firstCol + position
                    : firstCol + series;
    
                string name = $"{Alphabet[col]}{row + 1}";
                object value = spreadsheet.GetCellValue(name);
    
                values.Add(
                    value is double number && double.IsFinite(number)
                        ? number
                        : null);
            }
    
            seriesValues.Add(values);
        }
    
        // Ignore completely empty series, such as unused rows
        // when an entire column has been selected.
        for (int index = seriesValues.Count - 1; index >= 0; index--)
        {
            if (seriesValues[index].All(value => !value.HasValue))
            {
                seriesValues.RemoveAt(index);
                seriesNames.RemoveAt(index);
            }
        }
    
        chartError = await JsRuntime.InvokeAsync<string>(
            "drawSelectionChart",
            selectedChartType,
            labels,
            seriesNames,
            seriesValues);
    }

    
    /// <summary>
    /// Selects a cell, or extends the range when Shift is held.
    /// </summary>
    private void SelectGridCell(
        int row,
        int col,
        Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        CellClicked(row, col);

        if (!args.ShiftKey)
        {
            rangeStartRow = row;
            rangeStartCol = col;
        }

        rangeEndRow = row;
        rangeEndCol = col;
    }

    /// <summary>
    /// Selects every cell in a column.
    /// </summary>
    private void SelectColumn(int col)
    {
        CellClicked(0, col);

        rangeStartRow = 0;
        rangeEndRow = Rows - 1;
        rangeStartCol = col;
        rangeEndCol = col;
    }

    /// <summary>
    /// Selects every cell in a row.
    /// </summary>
    private void SelectRow(int row)
    {
        CellClicked(row, 0);

        rangeStartRow = row;
        rangeEndRow = row;
        rangeStartCol = 0;
        rangeEndCol = Cols - 1;
    }

    /// <summary>
    /// Checks whether a cell belongs to the selected range.
    /// </summary>
    private bool IsInSelectedRange(int row, int col)
    {
        return row >= Math.Min(rangeStartRow, rangeEndRow)
               && row <= Math.Max(rangeStartRow, rangeEndRow)
               && col >= Math.Min(rangeStartCol, rangeEndCol)
               && col <= Math.Max(rangeStartCol, rangeEndCol);
    }

    /// <summary>
    /// Handler for when a cell is clicked
    /// </summary>
    /// <param name="row">The row component of the cell's coordinates</param>
    /// <param name="col">The column component of the cell's coordinates</param>
    private void CellClicked( int row, int col )
    {

        editingCell = false;
        selectedRow = row;
        selectedCol = col;
        
        object contents = spreadsheet.GetCellContents(SelectedCellName);
        
        if(contents is Formula.Formula formula)
        {
            SelectedCellContents = "=" + formula.ToString();
            
        }
        else
        {
            SelectedCellContents = contents.ToString() ?? "";
        }
    }
    
    private void ApplyContents()
    {
        try
        {
            string previousState = spreadsheet.ToJson();
            var modifiedCellList = spreadsheet.SetContentsOfCell(SelectedCellName, SelectedCellContents);

            foreach (string cell in modifiedCellList)
            {
                int col = Array.IndexOf(Alphabet, cell[0]);
                int row = int.Parse(cell.Substring(1)) - 1;

                CellsBackingStore[row, col] = spreadsheet.GetCellValue(cell).ToString() ?? "";
            }
            undoHistory.Push(previousState);
            redoHistory.Clear();

            ErrorMessage = "";
        }

        catch (CircularException)
        {
            ErrorMessage = "CircularException Error";
        }

        catch (InvalidNameException)
        {
            ErrorMessage = "InvalidNameException Error";
        }

        catch (FormulaFormatException)
        {
            ErrorMessage = "FormulaFormatException Error";
        } 
    }


    /// <summary>
    /// Saves the current spreadsheet, by providing a download of a file
    /// containing the json representation of the spreadsheet.
    /// </summary>
    private async void SaveFile()
    {
        await JsRuntime.InvokeVoidAsync( "downloadFile", FileSaveName, 
           spreadsheet.ToJson() );
    }

    /// <summary>
    /// This method will run when the file chooser is used, for loading a file.
    /// Uploads a file containing a json representation of a spreadsheet, and 
    /// replaces the current sheet with the loaded one.
    /// </summary>
    /// <param name="args">The event arguments, which contains the selected file name</param>
    private async void HandleFileChooser( EventArgs args )
    {
        try
        {
            string fileContent = string.Empty;

            InputFileChangeEventArgs eventArgs = args as InputFileChangeEventArgs ?? throw new Exception("unable to get file name");
            if ( eventArgs.FileCount == 1 )
            {
                var file = eventArgs.File;
                if ( file is null )
                {
                    return;
                }

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                // fileContent will contain the contents of the loaded file
                fileContent = await reader.ReadToEndAsync();

                spreadsheet.LoadFromJson(fileContent);

                for(int row = 0; row <Rows; row++)
                {
                    for(int col =0; col< Cols; col++)
                    {
                        string cellName = $"{Alphabet[col]}{row + 1}";
                        CellsBackingStore[row, col] = spreadsheet.GetCellValue(cellName).ToString() ?? "";
                    }
                }

                CellClicked(selectedRow,selectedCol);
                ErrorMessage = "";
                undoHistory.Clear();
                redoHistory.Clear();
                StateHasChanged();
            }
        }
        catch ( Exception e )
        {
            Debug.WriteLine( "an error occurred while loading the file..." + e );
        }
    }
    /// <summary>
    /// Applies the edited contents when Enter is pressed.
    /// </summary>
    /// <param name="args">Information about the pressed key.</param>
    private void HandleContentsKeyDown(
        Microsoft.AspNetCore.Components.Web.KeyboardEventArgs args)
    {
        if (args.Key == "Enter")
        {
            ApplyContents();
        }
    }
    
    /// <summary>
    /// Clears all spreadsheet cells and resets the selection to A1.
    /// </summary>
    private void ClearSpreadsheet()
    {
        // Replace the spreadsheet with an empty one.
        spreadsheet = new Spreadsheet();
    
        // Clear all values displayed in the grid.
        CellsBackingStore = new string[Rows, Cols];
    
        // Select A1 and refresh the contents field.
        CellClicked(0, 0);
        rangeStartRow = 0;
        rangeStartCol = 0;
        rangeEndRow = 0;
        rangeEndCol = 0;
    
        
        // Clear any previous error message.
        ErrorMessage = "";
        
        undoHistory.Clear();
        redoHistory.Clear();
    }
    
    /// <summary>
    /// Starts editing a cell directly in the grid.
    /// </summary>
    /// <param name="row">The cell's row index.</param>
    /// <param name="col">The cell's column index.</param>
    private void BeginCellEdit(int row, int col)
    {
        CellClicked(row, col);
        editingCell = true;
        focusCellEditor = true;
    }
    
    /// <summary>
    /// Focuses the editor after Blazor displays it.
    /// </summary>
    /// <param name="firstRender">Whether this is the first render.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (focusCellEditor)
        {
            focusCellEditor = false;
            await JsRuntime.InvokeVoidAsync("focusElement", "grid-cell-editor");
        }
    }
    
    /// <summary>
    /// Applies the edit with Enter or cancels it with Escape.
    /// </summary>
    /// <param name="args">Information about the pressed key.</param>
    private void HandleCellEditorKeyDown(
        Microsoft.AspNetCore.Components.Web.KeyboardEventArgs args)
    {
        if (args.Key == "Enter")
        {
            ErrorMessage = "";
            ApplyContents();
    
            // Keep the editor open if validation fails.
            if (string.IsNullOrEmpty(ErrorMessage))
            {
                editingCell = false;
            }
        }
        else if (args.Key == "Escape")
        {
            // Reload the saved contents, discarding the draft.
            CellClicked(selectedRow, selectedCol);
        }
        
        
    }
    /// <summary>
    /// Refreshes the grid and the selected cell's contents.
    /// </summary>
    private void RefreshSpreadsheetDisplay()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                string cellName = $"{Alphabet[col]}{row + 1}";
    
                CellsBackingStore[row, col] =
                    spreadsheet.GetCellValue(cellName).ToString() ?? "";
            }
        }
    
        CellClicked(selectedRow, selectedCol);
    }
    
    /// <summary>
    /// Restores the spreadsheet state before the last successful edit.
    /// </summary>
    private void Undo()
    {
        if (undoHistory.Count == 0)
        {
            return;
        }
    
        try
        {
            string currentState = spreadsheet.ToJson();
    
            spreadsheet.LoadFromJson(undoHistory.Peek());
    
            undoHistory.Pop();
            redoHistory.Push(currentState);
    
            RefreshSpreadsheetDisplay();
            ErrorMessage = "";
        }
        catch (SpreadsheetReadWriteException e)
        {
            ErrorMessage = "Unable to undo: " + e.Message;
        }
    }
    
    /// <summary>
    /// Restores the spreadsheet state removed by the last Undo.
    /// </summary>
    private void Redo()
    {
        if (redoHistory.Count == 0)
        {
            return;
        }
    
        try
        {
            string currentState = spreadsheet.ToJson();
    
            spreadsheet.LoadFromJson(redoHistory.Peek());
    
            redoHistory.Pop();
            undoHistory.Push(currentState);
    
            RefreshSpreadsheetDisplay();
            ErrorMessage = "";
        }
        catch (SpreadsheetReadWriteException e)
        {
            ErrorMessage = "Unable to redo: " + e.Message;
        }
    }
    
    

}
