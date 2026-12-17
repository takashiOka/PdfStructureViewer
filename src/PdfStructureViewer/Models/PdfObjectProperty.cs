namespace PdfStructureViewer.Models;

/// <summary>
/// Represents a key-value property shown for a PDF structure node.
/// </summary>
public sealed class PdfObjectProperty
{
    public string Key { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;
}
