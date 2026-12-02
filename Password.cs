using System;
using System.Drawing;
using System.Windows.Forms;
using Unfreezer.Helper;

namespace Unfreezer.Password
{
    public class PasswordDialogForm : Form
    {
        private TextBox _txtPassword;
        private CheckBox _chkShow;
        public string InputPassword { get; private set; }

        public PasswordDialogForm(string title, string message)
        {
            this.Text = title;
            this.Icon = ControlHelper.GetAppIcon();
            this.Size = new Size(380, 175);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;

            Label lblMsg = ControlHelper.CreateLabel(message, 15, 14, 340, 22);

            _txtPassword = new TextBox
            {
                Location = new Point(15, 42),
                Size = new Size(335, 23),
                UseSystemPasswordChar = true
            };

            _chkShow = new CheckBox
            {
                Text = "パスワードを表示する",
                Location = new Point(15, 72),
                Size = new Size(180, 20)
            };
            _chkShow.CheckedChanged += (s, e) =>
            {
                _txtPassword.UseSystemPasswordChar = !_chkShow.Checked;
            };

            Button btnOk = ControlHelper.CreateButton("OK", 185, 102, 78, 26, (s, e) =>
            {
                InputPassword = _txtPassword.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            });

            Button btnCancel = ControlHelper.CreateButton("キャンセル", 272, 102, 78, 26, null);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblMsg);
            this.Controls.Add(_txtPassword);
            this.Controls.Add(_chkShow);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        public static string AskPassword(string title, string message)
        {
            using (PasswordDialogForm dlg = new PasswordDialogForm(title, message))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    return dlg.InputPassword;
                }
                return null;
            }
        }
    }
}
