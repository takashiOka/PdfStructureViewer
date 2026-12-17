using System;
using System.Collections.Generic;

namespace PdfStructureViewer.Models;

/// <summary>
/// Contains metadata and page-level analysis results for a PDF document.
/// </summary>
public sealed class PdfDocumentInfo
{
    public string FilePath { get; init; } = string.Empty;

    public string FileName { get; init; } = string.Empty;

    public long FileSizeBytes { get; init; }

    public double PdfVersion { get; init; }

    public string? Title { get; init; }

    public string? Author { get; init; }

    public string? Subject { get; init; }

    public string? Creator { get; init; }

    public string? Producer { get; init; }

    public string? CreationDate { get; init; }

    public int PageCount { get; init; }

    public IReadOnlyList<PdfPageInfo> Pages { get; init; } = Array.Empty<PdfPageInfo>();
}
