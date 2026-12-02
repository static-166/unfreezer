using System;
using System.Drawing;
using System.IO.Compression;
using System.Windows.Forms;
using Unfreezer.Helper;

namespace Unfreezer.Wizard
{
    public class Step1Panel : Panel
    {
        public TextBox TxtDir { get; private set; }
        public TextBox TxtName { get; private set; }
        public ComboBox CmbFormat { get; private set; }
        public ComboBox CmbLevel { get; private set; }
        public TextBox TxtPassword { get; private set; }
        private CheckBox _chkShowPwd;
        private Label _lblNote;

        public Step1Panel(string targetDir)
        {
            this.Location = new Point(15, 70);
            this.Size = new Size(435, 235);

            TxtDir = new TextBox { Text = targetDir, Location = new Point(5, 24), Size = new Size(340, 23) };
            Button btnBrowse = ControlHelper.CreateButton("参照...", 352, 23, 75, 25, (s, e) =>
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog { SelectedPath = TxtDir.Text })
                    if (fbd.ShowDialog() == DialogResult.OK) TxtDir.Text = fbd.SelectedPath;
            });

            TxtName = new TextBox { Text = "新しいアーカイブ", Location = new Point(5, 74), Size = new Size(320, 23) };
            CmbFormat = new ComboBox { Location = new Point(332, 74), Size = new Size(95, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            CmbFormat.Items.Add(".zip");
            CmbFormat.Items.Add(".7z");
            CmbFormat.Items.Add(".tar");
            CmbFormat.Items.Add(".tar.gz");
            CmbFormat.Items.Add(".tar.xz");
            CmbFormat.Items.Add(".tar.bz2");
            CmbFormat.Items.Add(".tar.zst");
            CmbFormat.Items.Add(".gz");
            CmbFormat.Items.Add(".xz");
            CmbFormat.Items.Add(".bz2");
            CmbFormat.Items.Add(".zst");
            CmbFormat.Items.Add(".wim");
            CmbFormat.SelectedIndex = 0;
            CmbFormat.SelectedIndexChanged += (s, e) => UpdateAvailability();

            CmbLevel = new ComboBox { Location = new Point(5, 124), Size = new Size(210, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            CmbLevel.Items.Add("標準 (Optimal)");
            CmbLevel.Items.Add("高速 (Fastest)");
            CmbLevel.Items.Add("無圧縮 (NoCompression)");
            CmbLevel.SelectedIndex = 0;

            TxtPassword = new TextBox { Location = new Point(5, 174), Size = new Size(210, 23), UseSystemPasswordChar = true };
            _chkShowPwd = new CheckBox { Text = "表示", Location = new Point(222, 175), Size = new Size(65, 20) };
            _chkShowPwd.CheckedChanged += (s, e) => { TxtPassword.UseSystemPasswordChar = !_chkShowPwd.Checked; };

            _lblNote = ControlHelper.CreateLabel("", 5, 206, 420, 22);
            _lblNote.ForeColor = Color.DimGray;

            this.Controls.Add(ControlHelper.CreateLabel("作成先フォルダ:", 5, 4, 110, 18));
            this.Controls.Add(TxtDir);
            this.Controls.Add(btnBrowse);
            this.Controls.Add(ControlHelper.CreateLabel("アーカイブ名:", 5, 54, 110, 18));
            this.Controls.Add(TxtName);
            this.Controls.Add(CmbFormat);
            this.Controls.Add(ControlHelper.CreateLabel("圧縮レベル:", 5, 104, 110, 18));
            this.Controls.Add(CmbLevel);
            this.Controls.Add(ControlHelper.CreateLabel("パスワード（任意 / 空欄で暗号化なし）:", 5, 154, 260, 18));
            this.Controls.Add(TxtPassword);
            this.Controls.Add(_chkShowPwd);
            this.Controls.Add(_lblNote);

            UpdateAvailability();
        }

        public bool IsSingleFileOnlyFormat()
        {
            string fmt = CmbFormat.SelectedItem.ToString();
            return fmt == ".gz" || fmt == ".xz" || fmt == ".bz2" || fmt == ".zst";
        }

        private void UpdateAvailability()
        {
            string fmt = CmbFormat.SelectedItem.ToString();
            bool isUncompressedContainer = (fmt == ".wim" || fmt == ".tar");
            bool supportsPassword = (fmt == ".zip" || fmt == ".7z");

            if (isUncompressedContainer)
            {
                CmbLevel.SelectedIndex = 2;
                CmbLevel.Enabled = false;
            }
            else
            {
                if (!CmbLevel.Enabled) CmbLevel.SelectedIndex = 0;
                CmbLevel.Enabled = true;
            }

            TxtPassword.Enabled = supportsPassword;
            _chkShowPwd.Enabled = supportsPassword;
            if (!supportsPassword)
            {
                TxtPassword.Text = "";
                _chkShowPwd.Checked = false;
            }

            if (fmt == ".wim" || fmt == ".tar")
                _lblNote.Text = "※ " + fmt + " 形式は無圧縮格納専用のため、圧縮レベルと暗号化は無効です。";
            else if (IsSingleFileOnlyFormat())
                _lblNote.Text = "※ " + fmt + " は単一ファイル1個専用形式です（フォルダは不可）。";
            else if (!supportsPassword)
                _lblNote.Text = "※ " + fmt + " 形式はパスワード暗号化に対応していません。";
            else
                _lblNote.Text = "※ " + fmt + " は圧縮レベル指定とパスワード暗号化に対応しています。";
        }

        public CompressionLevel GetSelectedLevel()
        {
            if (CmbLevel.SelectedIndex == 1) return CompressionLevel.Fastest;
            if (CmbLevel.SelectedIndex == 2) return CompressionLevel.NoCompression;
            return CompressionLevel.Optimal;
        }
    }
}
