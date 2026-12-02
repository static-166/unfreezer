using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Unfreezer.Helper;

namespace Unfreezer.UI
{
    public static class DialogHelper
    {
        public static void ShowNotify(string title, string message)
        {
            using (NotifyIcon notify = new NotifyIcon())
            {
                notify.Icon = ControlHelper.GetAppIcon();
                notify.Visible = true;
                notify.BalloonTipTitle = title;
                notify.BalloonTipText = message;
                notify.BalloonTipIcon = ToolTipIcon.None;
                notify.ShowBalloonTip(3000);
                Application.DoEvents();
                Thread.Sleep(3500);
                notify.Visible = false;
            }
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Unfreezer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Unfreezer エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
