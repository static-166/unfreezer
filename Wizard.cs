using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;
using Unfreezer.Helper;
using Unfreezer.UI;

namespace Unfreezer.Wizard
{
    public class WizardResult
    {
        public string OutputPath { get; set; }
        public CompressionLevel Level { get; set; }
        public string Password { get; set; }
        public List<string> SourcePaths { get; set; }
    }

    public class NewArchiveWizardForm : Form
    {
        private string _targetDir;
        private int _currentStep = 1;
        private Label _lblTitle, _lblSub;
        private Step1Panel _pnl1;
        private Step2Panel _pnl2;
        private Step3Panel _pnl3;
        private Button _btnBack, _btnNext, _btnCancel;

        public WizardResult ResultData { get; private set; }

        public NewArchiveWizardForm(string targetDir) : this(targetDir, null, "新しいアーカイブ")
        {
        }

        public NewArchiveWizardForm(string targetDir, string[] initialPaths, string defaultName)
        {
            _targetDir = targetDir;
            this.Text = "Unfreezer - 新しいアーカイブの作成ウィザード";
            this.Icon = ControlHelper.GetAppIcon();
            this.Size = new Size(480, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel pnlHeader = new Panel { Location = new Point(0, 0), Size = new Size(480, 58), BackColor = Color.White };
            _lblTitle = ControlHelper.CreateLabel("", 16, 10, 430, 20);
            _lblTitle.Font = new Font(this.Font.FontFamily, 10f, FontStyle.Bold);
            _lblSub = ControlHelper.CreateLabel("", 24, 33, 420, 18);
            _lblSub.ForeColor = Color.DimGray;
            pnlHeader.Controls.Add(_lblTitle);
            pnlHeader.Controls.Add(_lblSub);

            Label lineTop = new Label { BorderStyle = BorderStyle.Fixed3D, Location = new Point(0, 58), Size = new Size(480, 2) };
            _pnl1 = new Step1Panel(_targetDir);
            if (!string.IsNullOrEmpty(defaultName)) _pnl1.TxtName.Text = defaultName;

            _pnl2 = new Step2Panel();
            _pnl2.AddInitialPaths(initialPaths);

            _pnl3 = new Step3Panel();

            Label lineBottom = new Label { BorderStyle = BorderStyle.Fixed3D, Location = new Point(0, 312), Size = new Size(480, 2) };
            _btnBack = ControlHelper.CreateButton("< 戻る", 195, 324, 80, 28, (s, e) => { if (_currentStep > 1) { _currentStep--; UpdateStepView(); } });
            _btnNext = ControlHelper.CreateButton("次へ >", 280, 324, 80, 28, OnNextClick);
            _btnCancel = ControlHelper.CreateButton("キャンセル", 370, 324, 80, 28, null);
            _btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(pnlHeader);
            this.Controls.Add(lineTop);
            this.Controls.Add(_pnl1);
            this.Controls.Add(_pnl2);
            this.Controls.Add(_pnl3);
            this.Controls.Add(lineBottom);
            this.Controls.Add(_btnBack);
            this.Controls.Add(_btnNext);
            this.Controls.Add(_btnCancel);
            this.CancelButton = _btnCancel;

            UpdateStepView();
        }

        private void UpdateStepView()
        {
            _pnl1.Visible = (_currentStep == 1);
            _pnl2.Visible = (_currentStep == 2);
            _pnl3.Visible = (_currentStep == 3);
            _btnBack.Enabled = (_currentStep > 1);
            _btnNext.Text = (_currentStep == 3) ? "完了" : "次へ >";

            if (_currentStep == 1)
            {
                _lblTitle.Text = "ステップ 1 / 3 : 基本設定";
                _lblSub.Text = "保存先、ファイル名、圧縮方式、パスワードを指定します。";
            }
            else if (_currentStep == 2)
            {
                _pnl2.SetFormatConstraint(_pnl1.IsSingleFileOnlyFormat());
                _lblTitle.Text = "ステップ 2 / 3 : ファイル・フォルダの追加";
                _lblSub.Text = _pnl1.IsSingleFileOnlyFormat()
                    ? "単一圧縮形式のため、対象のファイルを1つ選択してください。"
                    : "ドラッグ＆ドロップまたはボタンから同梱する項目を選択します。";
            }
            else if (_currentStep == 3)
            {
                _lblTitle.Text = "ステップ 3 / 3 : 設定の確認と作成";
                _lblSub.Text = "設定内容を確認してアーカイブの作成を開始します。";
                string dir = string.IsNullOrEmpty(_pnl1.TxtDir.Text.Trim()) ? _targetDir : _pnl1.TxtDir.Text.Trim();
                string name = string.IsNullOrEmpty(_pnl1.TxtName.Text.Trim()) ? "新しいアーカイブ" : _pnl1.TxtName.Text.Trim();
                List<string> lines = new List<string>();
                lines.Add("【出力ファイル】\r\n" + Path.Combine(dir, name + _pnl1.CmbFormat.SelectedItem.ToString()));
                lines.Add("\r\n【圧縮レベル】\r\n" + (_pnl1.CmbLevel.Enabled ? _pnl1.CmbLevel.SelectedItem.ToString() : "無圧縮 (形式仕様により固定)"));
                lines.Add("\r\n【パスワード保護】\r\n" + (!_pnl1.TxtPassword.Enabled ? "非対応の形式" : (string.IsNullOrEmpty(_pnl1.TxtPassword.Text) ? "なし" : "あり（暗号化）")));
                lines.Add("\r\n【同梱アイテム (" + _pnl2.LstFiles.Items.Count + " 件)】");
                if (_pnl2.LstFiles.Items.Count == 0) lines.Add("（なし - 空のアーカイブを作成）");
                else foreach (object item in _pnl2.LstFiles.Items) lines.Add("・" + item.ToString());
                _pnl3.TxtSummary.Text = string.Join("\r\n", lines.ToArray());
            }
        }

        private void OnNextClick(object sender, EventArgs e)
        {
            if (_currentStep == 1)
            {
                if (!Directory.Exists(_pnl1.TxtDir.Text.Trim()))
                {
                    DialogHelper.ShowError("指定された作成先フォルダが存在しません。");
                    return;
                }
                _currentStep = 2;
                UpdateStepView();
            }
            else if (_currentStep == 2)
            {
                if (_pnl1.IsSingleFileOnlyFormat() && _pnl2.LstFiles.Items.Count == 0)
                {
                    DialogHelper.ShowError(_pnl1.CmbFormat.SelectedItem.ToString() + " 形式では対象ファイルを1つ選択する必要があります。");
                    return;
                }
                _currentStep = 3;
                UpdateStepView();
            }
            else if (_currentStep == 3)
            {
                string dir = _pnl1.TxtDir.Text.Trim();
                string name = string.IsNullOrEmpty(_pnl1.TxtName.Text.Trim()) ? "新しいアーカイブ" : _pnl1.TxtName.Text.Trim();
                List<string> files = new List<string>();
                foreach (object item in _pnl2.LstFiles.Items) files.Add(item.ToString());

                ResultData = new WizardResult
                {
                    OutputPath = Path.Combine(dir, name + _pnl1.CmbFormat.SelectedItem.ToString()),
                    Level = _pnl1.GetSelectedLevel(),
                    Password = _pnl1.TxtPassword.Enabled ? _pnl1.TxtPassword.Text : "",
                    SourcePaths = files
                };
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
