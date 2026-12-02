# 目次

* **[Unfreezer](#unfreezer)**
* **[主な特徴](#主な特徴)**
* **[使い方](#使い方)**
* **[インストール・セットアップ・ダウンロード](#インストールセットアップダウンロード)**
* **[設定ファイル（`Unfreezer.ini`）](#設定ファイルunfreezerini)**
* **[対応フォーマット一覧](#対応フォーマット一覧)**
* **[動作環境](#動作環境)**
* **[免責事項・ライセンス](#免責事項ライセンス)**
## Unfreezer

Windows向けの軽量・高速な圧縮・解凍（アーカイバ）フリーソフトです。
**管理者権限不要**で動作し、ドラッグ＆ドロップや右クリックメニュー、エクスプローラーの「新規作成」ウィザードから直感的にアーカイブの作成・展開ができます。

---

## 主な特徴

- **自動判別ワンクリック圧縮・解凍**
  - 圧縮ファイルをドロップすれば**解凍（Unfreeze）**、通常のファイルやフォルダをドロップすれば**圧縮（Freeze）**を自動で実行します。
- **スマート解凍（二重フォルダ防止）**
  - 解凍先フォルダの中に単一のフォルダしか入っていない場合、余計な親フォルダを作らず中身を直接展開します。
- **新規アーカイブ作成ウィザード**
  - エクスプローラーの右クリック「新規作成」＞「新しいアーカイブ」から、保存先・形式・圧縮レベル・パスワード・同梱ファイルを対話形式で指定してアーカイブを作成できます。
- **45種類以上のマルチフォーマット対応**
  - 7-Zip（7-Zip-zstd）エンジンを同梱・連携することで、ZIP / 7z / RAR / LZH / TAR / GZ / XZ / BZ2 / Zstandard (`.zst`) / Brotli (`.br`) / LZ4 / ISO / DMG / VHD など幅広い形式に対応します。
- **パスワード暗号化・復号対応**
  - パスワード付きアーカイブの解凍時に自動でパスワード入力ダイアログを表示します。作成時の暗号化（7zのヘッダ暗号化を含む）にも対応しています。
- **完全ポータブル・管理者権限不要**
  - UAC昇格なしでインストール・利用でき、アンインストール時は環境変数 `PATH` やレジストリを綺麗に復元します。
- **[**.NET Framework 4.5**](https://download.microsoft.com/download/B/A/4/BA4A7E71-2906-4B2D-A0E1-80CF16844F5F/dotNetFx45_Full_setup.exe)に準拠して[**C#**](https://dotnet.microsoft.com/ja-jp/languages/csharp)を使用して作成しています**
---

## 使い方

### 1. ドラッグ＆ドロップで圧縮・解凍
- **解凍する**: 圧縮ファイル（`.zip`, `.7z`, `.rar`, `.tar.gz` など）を `Unfreezer.exe` にドラッグ＆ドロップします。
- **圧縮する**: 1つまたは複数のファイル・フォルダを `Unfreezer.exe` にドラッグ＆ドロップすると、同じ場所に `.zip` を作成します。

### 2. 右クリック「送る」メニューから使う
- 対象のファイルやフォルダを右クリック ＞ **「送る」＞「Unfreezer」** を選択します。

### 3. エクスプローラー「新規作成」からウィザードで作成
1. フォルダ内の空白部分を右クリック ＞ **「新規作成」＞「新しいアーカイブ」** を選択します。
2. ウィザード画面が起動するので、以下の3ステップで作成します。
   - **ステップ 1**: 作成先フォルダ・アーカイブ名・形式・圧縮レベル・パスワードを指定
   - **ステップ 2**: 同梱するファイルやフォルダを追加（空のまま作成も可）
   - **ステップ 3**: 設定内容を確認して「完了」をクリック

### 4. コマンドラインから使う（PATH登録時）
```bat
unfreezer sample.zip
unfreezer folder1 file1.txt
unfreezer /new "C:\TargetDir"
```

---

## インストール・セットアップ・ダウンロード

### ダウンロード

* ***[64-bit版](https://github.com/static-166/unfreezer/releases/download/release/Unfreezer-Setup-1.0.0-x64.exe)***
* ***[ARM64版](https://github.com/static-166/unfreezer/releases/download/release/Unfreezer-Setup-1.0.0-arm64.exe)***
* ***[ヘルプ](https://github.com/static-166/unfreezer/releases/download/release/Unfreezer.chm)***

### インストーラー（`UnfreezerSetup.exeなどのデバイスに合ったインストーラ`）
1. `UnfreezerSetup.exe` を実行します（管理者権限は不要です）。
2. インストール時に以下のオプションを選択できます。
   - 環境変数 `PATH` への追加
   - 右クリック「送る」メニューへの登録
   - エクスプローラー「新規作成」へのウィザード登録
   - デスクトップアイコンの作成


---

## 設定ファイル（`Unfreezer.ini`）

初回実行時に `Unfreezer.exe` と同じフォルダに `Unfreezer.ini` が自動生成されます。テキストエディタで編集可能です。

```ini
ShowCompleteMessage=true
CompressionLevel=Optimal
```

| 設定項目 | 値 | 説明 |
| :--- | :--- | :--- |
| `ShowCompleteMessage` | `true` / `false` | 圧縮・解凍完了時にWindows通知を表示するかどうか |
| `CompressionLevel` | `Optimal` / `Fastest` / `NoCompression` | ドラッグ＆ドロップ圧縮時のデフォルト圧縮レベル |

---

## 対応フォーマット一覧

- **圧縮対応**: `.zip`, `.7z`, `.tar`, `.tar.gz`, `.tar.xz`, `.tar.bz2`, `.tar.zst`, `.gz`, `.xz`, `.bz2`, `.zst`, `.wim`
- **解凍対応**: 上記すべて ＋ `.rar`, `.lzh`, `.lha`, `.tgz`, `.txz`, `.tbz2`, `.tzst`, `.br`, `.lz4`, `.lz5`, `.cab`, `.iso`, `.dmg`, `.vhd`, `.vhdx`, `.msi`, `.rpm`, `.deb`, `.apk`, `.jar` など45種類以上
  *(※ `.zip` / `.tar` / `.tar.gz` 以外の拡張フォーマットには同梱の [`7z.exe`](7z.exe) および [`7z.dll`](7z.dll) を使用します)*

---

## 動作環境

- **OS**: [Windows 10](https://ja.wikipedia.org/wiki/Microsoft_Windows_10) / [Windows 11 (64-bit)](https://ja.wikipedia.org/wiki/Microsoft_Windows_11)
- **ランタイム**: [.NET Framework 4.5](https://download.microsoft.com/download/B/A/4/BA4A7E71-2906-4B2D-A0E1-80CF16844F5F/dotNetFx45_Full_setup.exe) 以降（Windows 10 / 11 に標準搭載）

---

## 免責事項・ライセンス

- 本ソフトウェアの使用によって生じた損害について、作者は一切の責任を負いません。
- 同梱の [7-Zip](https://www.7-zip.org/) モジュール（[`7z.exe`](7z.exe), [`7z.dll`](7z.dll)）は [GNU LGPL](https://www.gnu.org/licenses/lgpl-3.0.ja.html#license-text) および [BSD ライセンス](https://licenses.opensource.jp/BSD-3-Clause/BSD-3-Clause.html)等に基づきます。
- 詳細は[**ここから**](LICENSE.txt)
