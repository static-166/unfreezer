using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;
using Unfreezer.Config;
using Unfreezer.Core;
using Unfreezer.Helper;
using Unfreezer.Shell;
using Unfreezer.UI;

namespace Unfreezer.Settings
{
    public class SettingsForm : Form
    {
        private string _iniPath;
        private string _exePath;
        private AppConfig _config;

        private CheckBox _chkNotify;
        private ComboBox _cmbLevel;
        private CheckBox _chkSendTo;
        private CheckBox _chkShellNew;

        public SettingsForm(string iniPath, string exePath, AppConfig config)
        {
            _iniPath = iniPath;
            _exePath = exePath;
            _config = config;

            this.Text = "Unfreezer - 設定とライセンス情報";
            this.Icon = ControlHelper.GetAppIcon();
            this.Size = new Size(460, 390);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl
            {
                Location = new Point(12, 12),
                Size = new Size(420, 290)
            };

            TabPage tabGeneral = new TabPage("一般・シェル統合");
            BuildGeneralTab(tabGeneral);

            TabPage tabEngine = new TabPage("エンジン診断");
            BuildEngineTab(tabEngine);

            TabPage tabLicense = new TabPage("ライセンス・情報");
            BuildLicenseTab(tabLicense);

            tabs.TabPages.Add(tabGeneral);
            tabs.TabPages.Add(tabEngine);
            tabs.TabPages.Add(tabLicense);

            Button btnSave = ControlHelper.CreateButton("保存して閉じる", 242, 312, 105, 28, OnSaveClick);
            Button btnClose = ControlHelper.CreateButton("キャンセル", 354, 312, 78, 28, null);
            btnClose.DialogResult = DialogResult.Cancel;

            this.Controls.Add(tabs);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnClose);
            this.AcceptButton = btnSave;
            this.CancelButton = btnClose;
        }

        private void BuildGeneralTab(TabPage page)
        {
            GroupBox grpBehavior = new GroupBox
            {
                Text = "動作設定 (Unfreezer.ini)",
                Location = new Point(10, 10),
                Size = new Size(390, 110)
            };

            _chkNotify = new CheckBox
            {
                Text = "圧縮・解凍の完了時にWindows通知を表示する",
                Location = new Point(15, 26),
                Size = new Size(350, 22),
                Checked = _config.ShowCompleteMessage
            };

            Label lblLevel = ControlHelper.CreateLabel("デフォルト圧縮レベル:", 15, 62, 145, 20);
            _cmbLevel = new ComboBox
            {
                Location = new Point(165, 59),
                Size = new Size(200, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbLevel.Items.Add("標準 (Optimal)");
            _cmbLevel.Items.Add("高速 (Fastest)");
            _cmbLevel.Items.Add("無圧縮 (NoCompression)");

            if (_config.Level == CompressionLevel.Fastest) _cmbLevel.SelectedIndex = 1;
            else if (_config.Level == CompressionLevel.NoCompression) _cmbLevel.SelectedIndex = 2;
            else _cmbLevel.SelectedIndex = 0;

            grpBehavior.Controls.Add(_chkNotify);
            grpBehavior.Controls.Add(lblLevel);
            grpBehavior.Controls.Add(_cmbLevel);

            GroupBox grpShell = new GroupBox
            {
                Text = "エクスプローラー連携（管理者権限不要）",
                Location = new Point(10, 130),
                Size = new Size(390, 120)
            };

            _chkSendTo = new CheckBox
            {
                Text = "右クリック「送る」メニューに Unfreezer を登録する",
                Location = new Point(15, 28),
                Size = new Size(350, 22),
                Checked = ShortcutHelper.IsSendToRegistered()
            };

            _chkShellNew = new CheckBox
            {
                Text = "エクスプローラー「新規作成」にアーカイブ作成ウィザードを登録",
                Location = new Point(15, 58),
                Size = new Size(365, 22),
                Checked = ShortcutHelper.IsShellNewRegistered()
            };

            Label lblHint = ControlHelper.CreateLabel("※チェックを外して保存するとレジストリから綺麗に削除されます。", 15, 88, 360, 20);
            lblHint.ForeColor = Color.DimGray;

            grpShell.Controls.Add(_chkSendTo);
            grpShell.Controls.Add(_chkShellNew);
            grpShell.Controls.Add(lblHint);

            page.Controls.Add(grpBehavior);
            page.Controls.Add(grpShell);
        }

        private void BuildEngineTab(TabPage page)
        {
            string sevenZip = PathHelper.Get7zExePath();
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            bool has7zDll = File.Exists(Path.Combine(baseDir, "7z.dll"));

            TextBox txtStatus = new TextBox
            {
                Location = new Point(10, 12),
                Size = new Size(390, 240),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.WhiteSmoke
            };

            string statusText =
                "【アーカイブエンジン診断】\r\n\r\n" +
                "・外部エンジン (7z.exe / 7za.exe): " + (sevenZip != null ? "検出済み (" + Path.GetFileName(sevenZip) + ")" : "未検出（標準エンジンのみ）") + "\r\n" +
                "・統合コーデックライブラリ (7z.dll): " + (has7zDll ? "検出済み（全45種以上対応）" : "未検出") + "\r\n\r\n" +
                "【利用可能な機能】\r\n" +
                "・スマート解凍（二重フォルダ防止）: 有効\r\n" +
                "・パスワード暗号化 / 復号ダイアログ: " + (sevenZip != null ? "有効" : "無効（7z.exe が必要）") + "\r\n" +
                "・拡張形式 (7z / RAR / LZH / Zstd / ISO等): " + (sevenZip != null ? "有効" : "一部のみ（tar.exe依存）");

            txtStatus.Text = statusText;
            page.Controls.Add(txtStatus);
        }

        private void BuildLicenseTab(TabPage page)
        {
            TextBox txtLicense = new TextBox
            {
                Location = new Point(10, 12),
                Size = new Size(390, 240),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };

            txtLicense.Text =
                "Unfreezer Version 1.0.0\r\n" +
                "Copyright (c) Unfreezer Project\r\n" +
                "--------------------------------------------------\r\n" +
                "【免責事項】\r\n" +
                "本ソフトウェアは現状のまま提供されます。本ソフトウェアの使用または使用不能から生じるいかなる損害についても、作者は一切の責任を負いません。\r\n\r\n" +
                "【サードパーティライセンス表記】\r\n" +
                "本ソフトウェアはアーカイブ処理エンジンとして以下のモジュールと連携・同梱することができます。\r\n\r\n" +
                "1. 7-Zip (7z.exe / 7z.dll / 7za.exe)\r\n" +
                "   Copyright (C) 1999-2026 Igor Pavlov.\r\n" +
                "   License: GNU LGPL v2.1 or later + unRAR restriction\r\n" +
                "   https://7-zip.org\r\n\r\n" +
                "2. 7-Zip-zstd (Zstandard / Brotli / LZ4 / LZ5 / Lizard)\r\n" +
                "   Copyright (C) Tino Reichardt / Meta Platforms, Inc.\r\n" +
                "   License: GNU LGPL / BSD 3-Clause License\r\n" +
                "   https://github.com/mcmilk/7-Zip-zstd";

            page.Controls.Add(txtLicense);
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            try
            {
                _config.ShowCompleteMessage = _chkNotify.Checked;
                if (_cmbLevel.SelectedIndex == 1) _config.Level = CompressionLevel.Fastest;
                else if (_cmbLevel.SelectedIndex == 2) _config.Level = CompressionLevel.NoCompression;
                else _config.Level = CompressionLevel.Optimal;

                _config.Save(_iniPath);

                if (_chkSendTo.Checked)
                {
                    if (!ShortcutHelper.IsSendToRegistered()) ShortcutHelper.RegisterToSendTo(_exePath);
                }
                else
                {
                    if (ShortcutHelper.IsSendToRegistered()) ShortcutHelper.UnregisterFromSendTo();
                }

                if (_chkShellNew.Checked)
                {
                    if (!ShortcutHelper.IsShellNewRegistered()) ShortcutHelper.RegisterShellNew(_exePath);
                }
                else
                {
                    if (ShortcutHelper.IsShellNewRegistered()) ShortcutHelper.UnregisterShellNew();
                }

                DialogHelper.ShowInfo("設定を保存しました。");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError("設定の保存中にエラーが発生しました:\n" + ex.Message);
            }
        }
    }
}
