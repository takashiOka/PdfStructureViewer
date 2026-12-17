using System.Threading;
using System.Threading.Tasks;
using PdfStructureViewer.Models;

namespace PdfStructureViewer.Services;

/// <summary>
/// Analyzes PDF files and extracts document and page information.
/// </summary>
public interface IPdfAnalyzerService
{
    /// <summary>
    /// Analyzes a PDF file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the PDF file.</param>
    /// <param name="cancellationToken">A token used to cancel the analysis.</param>
    /// <returns>The extracted document information.</returns>
    Task<PdfDocumentInfo> AnalyzeAsync(string filePath, CancellationToken cancellationToken = default);
}
