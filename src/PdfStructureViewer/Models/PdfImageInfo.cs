namespace PdfStructureViewer.Models;

/// <summary>
/// Describes an image and its placement on a PDF page.
/// </summary>
public sealed class PdfImageInfo
{
    public int WidthInSamples { get; init; }

    public int HeightInSamples { get; init; }

    public double Left { get; init; }

    public double Bottom { get; init; }

    public double Width { get; init; }

    public double Height { get; init; }
}
