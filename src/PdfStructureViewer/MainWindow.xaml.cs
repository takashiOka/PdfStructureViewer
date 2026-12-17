using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using PdfStructureViewer.Services;
using PdfStructureViewer.ViewModels;
using Windows.Storage.Pickers;

namespace PdfStructureViewer;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; }

    public MainWindow()
    {
        ViewModel = new MainViewModel(new PdfPigAnalyzerService(), PickPdfFileAsync);
        InitializeComponent();
    }

    private async Task<string?> PickPdfFileAsync()
    {
        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add(".pdf");
        WinRT.Interop.InitializeWithWindow.Initialize(picker, WinRT.Interop.WindowNative.GetWindowHandle(this));

        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }
}
