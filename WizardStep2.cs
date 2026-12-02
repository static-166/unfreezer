using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Unfreezer.Helper;

namespace Unfreezer.Wizard
{
    public class Step2Panel : Panel
    {
        public ListBox LstFiles { get; private set; }
        private Label _lblInfo;
        private Button _btnAddFile;
        private Button _btnAddFolder;
        private bool _singleFileOnly;

        public Step2Panel()
        {
            this.Location = new Point(15, 70);
            this.Size = new Size(435, 235);
            this.Visible = false;

            _lblInfo = ControlHelper.CreateLabel("", 5, 5, 425, 25);

            LstFiles = new ListBox
            {
                Location = new Point(5, 35),
                Size = new Size(335, 188),
                AllowDrop = true,
                HorizontalScrollbar = true
            };
            LstFiles.DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
            };
            LstFiles.DragDrop += (s, e) =>
            {
                string[] dropped = (string[])e.Data.GetData(DataFormats.FileDrop);
                AddItemsWithConstraint(dropped);
            };

            _btnAddFile = ControlHelper.CreateButton("ファイル追加", 348, 35, 82, 28, (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Multiselect = !_singleFileOnly })
                    if (ofd.ShowDialog() == DialogResult.OK)
                        AddItemsWithConstraint(ofd.FileNames);
            });

            _btnAddFolder = ControlHelper.CreateButton("フォルダ追加", 348, 69, 82, 28, (s, e) =>
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                    if (fbd.ShowDialog() == DialogResult.OK)
                        AddItemsWithConstraint(new string[] { fbd.SelectedPath });
            });

            Button btnRemove = ControlHelper.CreateButton("選択削除", 348, 111, 82, 28, (s, e) =>
            {
                if (LstFiles.SelectedIndex >= 0)
                {
                    LstFiles.Items.RemoveAt(LstFiles.SelectedIndex);
                    UpdateButtonStates();
                }
            });

            Button btnClear = ControlHelper.CreateButton("すべてクリア", 348, 145, 82, 28, (s, e) =>
            {
                LstFiles.Items.Clear();
                UpdateButtonStates();
            });

            this.Controls.Add(_lblInfo);
            this.Controls.Add(LstFiles);
            this.Controls.Add(_btnAddFile);
            this.Controls.Add(_btnAddFolder);
            this.Controls.Add(btnRemove);
            this.Controls.Add(btnClear);

            SetFormatConstraint(false);
        }

        public void SetFormatConstraint(bool singleFileOnly)
        {
            _singleFileOnly = singleFileOnly;
            if (_singleFileOnly)
            {
                for (int i = LstFiles.Items.Count - 1; i >= 0; i--)
                {
                    if (Directory.Exists(LstFiles.Items[i].ToString()))
                        LstFiles.Items.RemoveAt(i);
                }
                while (LstFiles.Items.Count > 1)
                {
                    LstFiles.Items.RemoveAt(LstFiles.Items.Count - 1);
                }
            }
            UpdateButtonStates();
        }

        public void AddInitialPaths(string[] paths)
        {
            AddItemsWithConstraint(paths);
        }

        private void AddItemsWithConstraint(string[] paths)
        {
            if (paths == null) return;
            foreach (string p in paths)
            {
                if (string.IsNullOrEmpty(p)) continue;
                if (_singleFileOnly)
                {
                    if (Directory.Exists(p)) continue;
                    if (LstFiles.Items.Count >= 1) break;
                }
                if (!LstFiles.Items.Contains(p))
                {
                    LstFiles.Items.Add(p);
                }
            }
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            if (_singleFileOnly)
            {
                _lblInfo.Text = "単一ファイル形式のため、1つのファイルのみ選択できます（フォルダ不可）:";
                _btnAddFolder.Enabled = false;
                _btnAddFile.Enabled = (LstFiles.Items.Count == 0);
            }
            else
            {
                _lblInfo.Text = "アーカイブに含めるファイル・フォルダを追加（空のまま次へ進むことも可）:";
                _btnAddFolder.Enabled = true;
                _btnAddFile.Enabled = true;
            }
        }
    }
}
