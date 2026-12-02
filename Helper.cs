using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Unfreezer.Helper
{
    public static class ControlHelper
    {
        public static Icon GetAppIcon()
        {
            try
            {
                Assembly entry = Assembly.GetEntryAssembly();
                if (entry != null)
                {
                    Icon ico = Icon.ExtractAssociatedIcon(entry.Location);
                    if (ico != null) return ico;
                }
            }
            catch { }
            return SystemIcons.Application;
        }

        public static Label CreateLabel(string text, int x, int y, int w, int h)
        {
            return new Label { Text = text, Location = new Point(x, y), Size = new Size(w, h) };
        }

        public static Button CreateButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            Button btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h) };
            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        public static ListBox CreateDropListBox(int x, int y, int w, int h)
        {
            ListBox lb = new ListBox
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                AllowDrop = true,
                HorizontalScrollbar = true
            };
            lb.DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
            };
            lb.DragDrop += (s, e) =>
            {
                string[] dropped = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (string f in dropped)
                {
                    if (!lb.Items.Contains(f)) lb.Items.Add(f);
                }
            };
            return lb;
        }
    }
}
