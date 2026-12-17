using System.Collections.ObjectModel;

namespace PdfStructureViewer.Models;

/// <summary>
/// Represents a node and its details in the PDF structure tree.
/// </summary>
public sealed class PdfNodeItem
{
    public string Name { get; init; } = string.Empty;

    public string Type { get; init; } = string.Empty;

    public ObservableCollection<PdfNodeItem> Children { get; } = new();

    public ObservableCollection<PdfObjectProperty> Properties { get; } = new();
}
