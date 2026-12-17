using System;
using System.Collections.Generic;

namespace PdfStructureViewer.Models;

/// <summary>
/// Contains extracted content and dimensions for one PDF page.
/// </summary>
public sealed class PdfPageInfo
{
    public int PageNumber { get; init; }

    public double Width { get; init; }

    public double Height { get; init; }

    public IReadOnlyList<string> Texts { get; init; } = Array.Empty<string>();

    public IReadOnlyList<PdfImageInfo> Images { get; init; } = Array.Empty<PdfImageInfo>();

    public IReadOnlyList<string> Fonts { get; init; } = Array.Empty<string>();
}
