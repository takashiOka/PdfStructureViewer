using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfStructureViewer.Models;
using PdfStructureViewer.Services;

namespace PdfStructureViewer.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IPdfAnalyzerService analyzer;
    private readonly Func<Task<string?>> pickPdfFileAsync;

    [ObservableProperty]
    private PdfDocumentInfo? document;

    [ObservableProperty]
    private string statusMessage = "PDF ファイルを選択してください。";

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ObservableCollection<PdfNodeItem> RootNodes { get; } = new();

    public MainViewModel(IPdfAnalyzerService analyzer, Func<Task<string?>> pickPdfFileAsync)
    {
        this.analyzer = analyzer ?? throw new ArgumentNullException(nameof(analyzer));
        this.pickPdfFileAsync = pickPdfFileAsync ?? throw new ArgumentNullException(nameof(pickPdfFileAsync));
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        try
        {
            ErrorMessage = string.Empty;
            var filePath = await pickPdfFileAsync();
            if (filePath is null)
            {
                return;
            }

            StatusMessage = "PDF を解析しています...";
            var result = await analyzer.AnalyzeAsync(filePath);
            var root = CreateDocumentNode(result);

            Document = result;
            RootNodes.Clear();
            RootNodes.Add(root);
            StatusMessage = $"{result.FileName}（{result.PageCount} ページ）";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"PDF を開けませんでした。ファイルの破損、パスワード保護、アクセス権限を確認してください。詳細: {ex.Message}";
            StatusMessage = Document is null
                ? "PDF ファイルを選択してください。"
                : $"{Document.FileName}（{Document.PageCount} ページ）";
        }
    }

    private static PdfNodeItem CreateDocumentNode(PdfDocumentInfo document)
    {
        var root = new PdfNodeItem { Name = document.FileName, Type = "Document" };
        var metadata = new PdfNodeItem { Name = "メタデータ", Type = "Metadata" };
        metadata.Children.Add(Node($"ファイル名: {document.FileName}"));
        metadata.Children.Add(Node($"ファイルサイズ: {document.FileSizeBytes} bytes"));
        metadata.Children.Add(Node($"ページ数: {document.PageCount}"));
        metadata.Children.Add(Node($"PDF バージョン: {document.PdfVersion}"));
        metadata.Children.Add(Node($"タイトル: {document.Title}"));
        metadata.Children.Add(Node($"作成者: {document.Author}"));
        metadata.Children.Add(Node($"件名: {document.Subject}"));
        metadata.Children.Add(Node($"アプリケーション: {document.Creator}"));
        metadata.Children.Add(Node($"PDF 生成ツール: {document.Producer}"));
        metadata.Children.Add(Node($"作成日時: {document.CreationDate}"));
        root.Children.Add(metadata);

        var pages = new PdfNodeItem { Name = $"ページ ({document.PageCount})", Type = "Pages" };
        foreach (var page in document.Pages)
        {
            var pageNode = new PdfNodeItem { Name = $"ページ {page.PageNumber}", Type = "Page" };
            var texts = new PdfNodeItem { Name = $"テキスト ({page.Texts.Count})", Type = "Texts" };
            foreach (var text in page.Texts)
            {
                texts.Children.Add(Node(text));
            }

            var images = new PdfNodeItem { Name = $"画像 ({page.Images.Count})", Type = "Images" };
            for (var i = 0; i < page.Images.Count; i++)
            {
                var image = page.Images[i];
                images.Children.Add(Node($"画像 {i + 1}: {image.WidthInSamples} × {image.HeightInSamples}"));
            }

            var fonts = new PdfNodeItem { Name = $"フォント ({page.Fonts.Count})", Type = "Fonts" };
            foreach (var font in page.Fonts)
            {
                fonts.Children.Add(Node(font));
            }

            pageNode.Children.Add(texts);
            pageNode.Children.Add(images);
            pageNode.Children.Add(fonts);
            pages.Children.Add(pageNode);
        }

        root.Children.Add(pages);
        return root;
    }

    private static PdfNodeItem Node(string name) => new() { Name = name };
}
