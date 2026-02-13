using System;
using System.IO;
using PdfToHTML.Converters;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PDF to HTML Converter ===\n");

        try
        {
            // Example usage
            string pdfPath = "sample.pdf";
            string outputHtmlPath = "output.html";

            if (args.Length > 0)
            {
                pdfPath = args[0];
            }

            if (args.Length > 1)
            {
                outputHtmlPath = args[1];
            }

            if (!File.Exists(pdfPath))
            {
                Console.WriteLine($"Error: PDF file not found at '{pdfPath}'");
                Console.WriteLine("\nUsage: PdfToHTML <input.pdf> [output.html]");
                return;
            }

            Console.WriteLine($"Converting '{pdfPath}' to HTML...");
            
            var converter = new PdfConverter();
            converter.ConvertPdfToHtml(pdfPath, outputHtmlPath);
            
            Console.WriteLine($"✓ Conversion successful!");
            Console.WriteLine($"✓ Output saved to: {outputHtmlPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
