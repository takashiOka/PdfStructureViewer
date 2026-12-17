# Copilot Instructions for PdfStructureViewer

## Project Overview

- **App Name:** PdfStructureViewer
- **Purpose:** Windows desktop application to inspect and visualize internal PDF structures (metadata, fonts, embedded images, text layers / OCR invisible text).
- **Platform & Framework:** Windows 10/11, .NET 10, WinUI 3 (Windows App SDK)
- **Architecture:** MVVM using `CommunityToolkit.Mvvm`
- **PDF Library:** `PdfPig` (`UglyToad.PdfPig`)

## Repository Structure

- `PdfStructureViewer.sln` at repository root
- `src/PdfStructureViewer/` : WinUI 3 application project
  - `Models/` : Data models (`PdfDocumentInfo`, `PdfPageInfo`, `PdfNodeItem`, `PdfObjectProperty`)
  - `Services/` : PDF parsing logic (`IPdfAnalyzerService`, `PdfPigAnalyzerService`)
  - `ViewModels/` : ViewModels (`MainViewModel`, etc.)
  - `Views/` : XAML Views and code-behind (`MainPage.xaml`, etc.)
- `docs/` : Design documents and notes

## Coding Conventions & Architecture Rules

1. **Strict MVVM Separation**
   - Do NOT put PDF parsing logic or business logic inside Views (`*.xaml.cs`).
   - Keep all `PdfPig` calls strictly inside `Services/PdfPigAnalyzerService.cs`.
   - Use `CommunityToolkit.Mvvm` source generators:
     - Inherit ViewModels from `ObservableObject`.
     - Use `[ObservableProperty]` for bindable properties and `[RelayCommand]` for commands.
     - Use `ObservableCollection<T>` for collections bound to UI lists or trees.

2. **WinUI 3 & Async Guidelines**
   - Always offload heavy PDF parsing operations to a background thread using `Task.Run` so the UI thread stays responsive.
   - Use `x:Bind` instead of `Binding` in XAML whenever possible for better performance and compile-time safety.
   - Follow standard WinUI 3 Fluent Design controls (`TreeView`, `TabView`, `NavigationView`, `ListView`, etc.).
   - When updating UI-bound collections from background tasks, marshal updates back to the UI thread using `DispatcherQueue`.

3. **Resource Management & Error Handling**
   - Always wrap `PdfDocument.Open(...)` in a `using` statement to ensure streams and handles are properly disposed.
   - Handle corrupt, encrypted/password-protected, or unsupported PDFs gracefully and surface clear user-facing error messages rather than crashing.

4. **Language & Comments**
   - Write code, class/method/variable names, and commit-ready identifiers in English.
   - Write UI labels and user-facing messages in Japanese (matching the app's primary user base).
   - Add concise XML doc comments (`///`) for public interfaces and service methods.
