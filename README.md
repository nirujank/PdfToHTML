# PDF to HTML Converter

A .NET 8 console application that converts PDF files to HTML format. This tool extracts text content from PDF documents and generates well-formatted HTML output.

## Features

- ✨ Converts PDF files to HTML format
- 📄 Extracts text from all pages
- 🎨 Generates formatted HTML with styling
- 📊 Displays page numbers and page count
- 🔍 Handles multiple PDF formats
- ⚡ Fast and efficient processing
- 📋 Provides PDF file information (page count, file size, encryption status)

## Requirements

- .NET 8.0 or higher
- Windows, macOS, or Linux

## Project Structure

```
PdfToHTML/
├── Program.cs                    # Main entry point
├── Converters/
│   └── PdfConverter.cs          # Core PDF to HTML conversion logic
└── PdfToHTML.csproj             # Project configuration
```

## Dependencies

The project uses the following NuGet packages:

- **itext7** (8.0.2) - PDF processing library
- **itext7.pdfhtml** (5.0.2) - PDF to HTML conversion tools
- **HtmlAgilityPack** (1.11.61) - HTML document parsing and manipulation

## Installation

1. Clone or download this project
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```

## Building

Build the project using:

```bash
dotnet build
```

Or build for release:

```bash
dotnet build -c Release
```

## Usage

### Basic Usage

Convert a PDF file to HTML with default output name:

```bash
dotnet run -- input.pdf
```

### Specify Output File

Convert a PDF file and save with a custom output filename:

```bash
dotnet run -- input.pdf output.html
```

### Run Compiled Application

After building, you can run the compiled executable:

```bash
./bin/Debug/net8.0/PdfToHTML.exe input.pdf output.html
```

## Code Example

### Converting a PDF File

```csharp
using PdfToHTML.Converters;

// Create converter instance
var converter = new PdfConverter();

// Convert PDF to HTML
converter.ConvertPdfToHtml("document.pdf", "document.html");
```

### Getting PDF Information

```csharp
var converter = new PdfConverter();
var pdfInfo = converter.GetPdfInfo("document.pdf");

Console.WriteLine($"Pages: {pdfInfo.PageCount}");
Console.WriteLine($"Size: {pdfInfo.FileSize} bytes");
Console.WriteLine($"Encrypted: {pdfInfo.IsEncrypted}");
```

## Output

The generated HTML file includes:

- Proper HTML5 document structure
- UTF-8 character encoding
- Responsive design with viewport meta tag
- Professional styling with:
  - Consistent font family (Arial, sans-serif)
  - Page containers with shadow effects
  - Page break styling for printing
  - Page numbers for reference
- Well-formatted text content from each PDF page

### Example Output Structure

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>PDF to HTML Conversion</title>
    <style>
        /* Styling */
    </style>
</head>
<body>
    <div class="page">
        <div class="content">
            <p>[Extracted text content]</p>
        </div>
        <div class="page-number">Page 1 of X</div>
    </div>
</body>
</html>
```

## Error Handling

The application includes error handling for:

- Missing PDF files
- Invalid PDF format
- Encrypted PDFs
- File I/O errors
- Text extraction failures

## Supported PDF Types

- Standard PDF documents
- Text-based PDFs
- PDFs with images (text extraction only)
- Multi-page PDFs

**Note:** Image-only PDFs (scanned documents) will require OCR functionality, which is not included in the base version.

## Advanced Features

### PdfInfo Class

Get detailed information about PDF files:

```csharp
public class PdfInfo
{
    public string FilePath { get; set; }
    public int PageCount { get; set; }
    public long FileSize { get; set; }
    public bool IsEncrypted { get; set; }
}
```

## Troubleshooting

### "PDF file not found"
- Ensure the PDF file path is correct
- Check that the file exists and is readable

### "Failed to convert PDF to HTML"
- Verify the PDF file is not corrupted
- Check file permissions
- Ensure the PDF format is supported

### Missing text in output
- The PDF may be image-based (requires OCR)
- Text extraction may have failed for specific pages

## Future Enhancement Ideas

- Add OCR support for scanned PDFs
- Support for maintaining PDF layout and formatting
- Batch conversion of multiple PDFs
- Configuration file support
- Web API for remote conversions
- Progress reporting for large files

## License

This project is provided as-is for educational and conversion purposes.

## Support

For issues or questions about this project, please review the code documentation or create an issue in your repository.
