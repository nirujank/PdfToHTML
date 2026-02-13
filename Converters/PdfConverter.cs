using iText.Kernel.Pdf;
using System;
using System.IO;
using System.Text;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace PdfToHTML.Converters
{
    /// <summary>
    /// Converts PDF files to HTML format
    /// </summary>
    public class PdfConverter
    {
        /// <summary>
        /// Converts a PDF file to HTML
        /// </summary>
        /// <param name="pdfPath">Path to the input PDF file</param>
        /// <param name="htmlPath">Path to the output HTML file</param>
        public void ConvertPdfToHtml(string pdfPath, string htmlPath)
        {
            try
            {
                using (var reader = new PdfReader(pdfPath))
                using (var document = new PdfDocument(reader))
                {
                    int pageCount = document.GetNumberOfPages();
                    var htmlContent = new StringBuilder();
                    
                    // Start HTML document
                    htmlContent.AppendLine("<!DOCTYPE html>");
                    htmlContent.AppendLine("<html lang=\"en\">");
                    htmlContent.AppendLine("<head>");
                    htmlContent.AppendLine("    <meta charset=\"UTF-8\">");
                    htmlContent.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
                    htmlContent.AppendLine("    <title>PDF to HTML Conversion</title>");
                    htmlContent.AppendLine("    <style>");
                    htmlContent.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; background-color: #f5f5f5; }");
                    htmlContent.AppendLine("        .page { background-color: white; margin: 20px 0; padding: 20px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); page-break-after: always; }");
                    htmlContent.AppendLine("        .page-number { color: #999; text-align: center; margin-top: 10px; font-size: 12px; }");
                    htmlContent.AppendLine("        .content { line-height: 1.6; }");
                    htmlContent.AppendLine("    </style>");
                    htmlContent.AppendLine("</head>");
                    htmlContent.AppendLine("<body>");

                    // Extract text from each page
                    for (int pageNum = 1; pageNum <= pageCount; pageNum++)
                    {
                        var page = document.GetPage(pageNum);
                        string extractedText = ExtractTextFromPage(page);
                        
                        htmlContent.AppendLine($"    <div class=\"page\">");
                        htmlContent.AppendLine($"        <div class=\"content\">");
                        
                        if (string.IsNullOrWhiteSpace(extractedText))
                        {
                            htmlContent.AppendLine($"            <p><em>[Page {pageNum} - No extractable text content]</em></p>");
                        }
                        else
                        {
                            // Encode HTML special characters
                            string encodedText = System.Net.WebUtility.HtmlEncode(extractedText);
                            htmlContent.AppendLine($"            <p>{encodedText}</p>");
                        }
                        
                        htmlContent.AppendLine($"        </div>");
                        htmlContent.AppendLine($"        <div class=\"page-number\">Page {pageNum} of {pageCount}</div>");
                        htmlContent.AppendLine($"    </div>");
                    }

                    // Close HTML document
                    htmlContent.AppendLine("</body>");
                    htmlContent.AppendLine("</html>");

                    // Write to file
                    File.WriteAllText(htmlPath, htmlContent.ToString(), Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to convert PDF to HTML: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Extracts text content from a PDF page
        /// </summary>
        private string ExtractTextFromPage(PdfPage page)
        {
            try
            {
                var strategy = new SimpleTextExtractionStrategy();
                var text = PdfTextExtractor.GetTextFromPage(page, strategy);
                return text ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets information about a PDF file
        /// </summary>
        /// <param name="pdfPath">Path to the PDF file</param>
        /// <returns>PDF information</returns>
        public PdfInfo GetPdfInfo(string pdfPath)
        {
            try
            {
                using (var reader = new PdfReader(pdfPath))
                using (var document = new PdfDocument(reader))
                {
                    return new PdfInfo
                    {
                        FilePath = pdfPath,
                        PageCount = document.GetNumberOfPages(),
                        FileSize = new FileInfo(pdfPath).Length,
                        IsEncrypted = reader.IsEncrypted()
                    };
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to read PDF info: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Information about a PDF file
    /// </summary>
    public class PdfInfo
    {
        public string FilePath { get; set; }
        public int PageCount { get; set; }
        public long FileSize { get; set; }
        public bool IsEncrypted { get; set; }
    }
}
