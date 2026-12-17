# PdfStructureViewer

PDFファイルを読み込み、内部のデータ構造（メタデータ・フォント・埋め込み画像・テキスト層／OCRの透明テキストなど）を可視化・解析する Windows デスクトップアプリケーション。

## 目的 / 背景

- スキャンした「サーチャブルPDF」にOCRの透明テキストが正しく埋め込まれているかを確認したい
- PDFに含まれる画像・フォント・メタデータ・ページごとのオブジェクト構造を、ローカル環境で安全かつ手軽に調査したい

## 技術スタック

- **Platform:** Windows 10/11
- **Framework:** .NET 10 / WinUI 3 (Windows App SDK)
- **Architecture:** MVVM (`CommunityToolkit.Mvvm`)
- **PDF Parsing:** `PdfPig` (`UglyToad.PdfPig`)
- **DI / Logging :** `Microsoft.Extensions.DependencyInjection`

## 機能要件

現在は「PDF を開く」からファイルを選択すると、メタデータとページごとのテキスト・画像・フォントをツリーで確認できます。フォント一覧はページ内の文字から取得し、画像は画素寸法を表示します。

### MVP (Phase 1)

- [ ] PDFファイルの読み込み（ファイル選択ダイアログ / ドラッグ＆ドロップ）
- [ ] ドキュメント基本情報（メタデータ）の表示
  - ファイル名、ファイルサイズ、ページ数、PDFバージョン
  - Title / Author / Subject / Creator / Producer / CreationDate
- [ ] 構造ツリー (`TreeView`) の表示
  - Document
    - Metadata
    - Pages
      - Page N
        - Text Blocks / Words（テキスト内容・座標・フォント名・サイズ）
        - Images（画像サイズ・解像度・フォーマット・座標）
        - Fonts（使用フォント一覧）
- [ ] 選択したノードの詳細プロパティを右ペイン／下部ペインに表示
- [ ] 抽出テキストの一覧表示・コピー機能（OCRテキスト層の有無確認用）

### 拡張機能 (Phase 2)

- [ ] ページプレビュー表示と、テキスト領域／画像領域のバウンディングボックス（枠）オーバーレイ表示
  - テキスト層：赤枠 / 画像領域：青枠 で可視化
- [ ] 埋め込み画像のプレビュー表示およびローカル保存
- [ ] 透明テキスト（`RenderingMode` が Invisible など）の判定とハイライト

### 発展機能 (Phase 3)

- [ ] 低レイヤー構造（Catalog / Pages / XObject / Stream / 圧縮方式）の参照
- [ ] 解析結果の JSON エクスポート

## 画面レイアウト案

- **ヘッダー（上部）:** ファイルを開くボタン、読み込み中のファイルパス表示、検索・フィルタ欄
- **メインエリア（3ペイン構成）:**
  - **左ペイン:** PDF構造ツリー (`TreeView`)
  - **中央ペイン:** 選択ページのプレビュー / テキスト一覧（`TabView` 等で切り替え）
  - **右ペイン:** 選択ノードの詳細プロパティ一覧 (`ListView` / `Grid`)
- **ステータスバー（下部）:** ページ数、総テキスト数、総画像数、処理時間

## ディレクトリ構成案

```text
src/
└── PdfStructureViewer/
    ├── App.xaml / App.xaml.cs
    ├── MainWindow.xaml / MainWindow.xaml.cs
    ├── Models/
    │   ├── PdfDocumentInfo.cs      # ドキュメント全体の解析結果
    │   ├── PdfPageInfo.cs          # ページごとの情報
    │   ├── PdfNodeItem.cs          # TreeView バインディング用ノード
    │   └── PdfObjectProperty.cs    # プロパティ表示用 Key-Value
    ├── Services/
    │   ├── IPdfAnalyzerService.cs  # 解析サービスのインターフェース
    │   └── PdfPigAnalyzerService.cs # PdfPig を使った実装
    ├── ViewModels/
    │   └── MainViewModel.cs        # CommunityToolkit.Mvvm を使用
    └── Views/
        └── MainPage.xaml / MainPage.xaml.cs
```
