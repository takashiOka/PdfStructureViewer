using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PdfStructureViewer.Models;
using UglyToad.PdfPig;

namespace PdfStructureViewer.Services;

/// <summary>
/// Extracts PDF metadata and page content using PdfPig.
/// </summary>
public sealed class PdfPigAnalyzerService : IPdfAnalyzerService
{
    /// <inheritdoc />
    public Task<PdfDocumentInfo> AnalyzeAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return Task.Run(() => Analyze(filePath, cancellationToken), cancellationToken);
    }

    private static PdfDocumentInfo Analyze(string filePath, CancellationToken cancellationToken)
    {
        var fileInfo = new FileInfo(filePath);

        using var document = PdfDocument.Open(filePath);

        var pages = new List<PdfPageInfo>(document.NumberOfPages);
        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var texts = page.GetWords()
                .Select(word => word.Text)
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToArray();

            var images = page.GetImages()
                .Select(image => new PdfImageInfo
                {
                    WidthInSamples = image.WidthInSamples,
                    HeightInSamples = image.HeightInSamples,
                    Left = image.BoundingBox.Left,
                    Bottom = image.BoundingBox.Bottom,
                    Width = image.BoundingBox.Width,
                    Height = image.BoundingBox.Height
                })
                .ToArray();

            var fonts = page.Letters
                .Select(letter => letter.FontName)
                .OfType<string>()
                .Where(fontName => !string.IsNullOrWhiteSpace(fontName))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(fontName => fontName, StringComparer.Ordinal)
                .ToArray();

            pages.Add(new PdfPageInfo
            {
                PageNumber = page.Number,
                Width = page.Width,
                Height = page.Height,
                Texts = texts,
                Images = images,
                Fonts = fonts
            });
        }

        var metadata = document.Information;
        return new PdfDocumentInfo
        {
            FilePath = fileInfo.FullName,
            FileName = fileInfo.Name,
            FileSizeBytes = fileInfo.Length,
            PdfVersion = document.Version,
            Title = metadata.Title,
            Author = metadata.Author,
            Subject = metadata.Subject,
            Creator = metadata.Creator,
            Producer = metadata.Producer,
            CreationDate = metadata.CreationDate,
            PageCount = document.NumberOfPages,
            Pages = pages
        };
    }
}
