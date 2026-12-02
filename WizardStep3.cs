using System;
using System.Drawing;
using System.Windows.Forms;
using Unfreezer.Helper;

namespace Unfreezer.Wizard
{
    public class Step3Panel : Panel
    {
        public TextBox TxtSummary { get; private set; }

        public Step3Panel()
        {
            this.Location = new Point(15, 70);
            this.Size = new Size(435, 235);
            this.Visible = false;

            TxtSummary = new TextBox
            {
                Location = new Point(5, 35),
                Size = new Size(425, 190),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.WhiteSmoke
            };

            this.Controls.Add(ControlHelper.CreateLabel("以下の内容で新しいアーカイブを作成します。「完了」をクリックしてください。", 5, 8, 425, 20));
            this.Controls.Add(TxtSummary);
        }
    }
}
