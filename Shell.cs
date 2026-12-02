using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Unfreezer.Shell
{
    public static class ShortcutHelper
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
        private const uint SHCNE_ASSOCCHANGED = 0x08000000;
        private const uint SHCNF_IDLIST = 0x0000;

        public static string GetSendToShortcutPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SendTo), "Unfreezer.lnk");
        }

        public static bool IsSendToRegistered()
        {
            return File.Exists(GetSendToShortcutPath());
        }

        public static void RegisterToSendTo(string exePath)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(GetSendToShortcutPath());
            shortcut.TargetPath = exePath;
            shortcut.WorkingDirectory = Path.GetDirectoryName(exePath);
            shortcut.Description = "Unfreezer で圧縮・解凍";
            shortcut.Save();
        }

        public static void UnregisterFromSendTo()
        {
            string p = GetSendToShortcutPath();
            if (File.Exists(p)) File.Delete(p);
        }

        private const string ProgId = "Unfreezer.Wizard";
        private const string DummyExt = ".unfreezer_new";

        public static bool IsShellNewRegistered()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Classes\" + DummyExt + @"\ShellNew", false))
                return key != null;
        }

        public static void RegisterShellNew(string exePath)
        {
            UnregisterShellNew();

            using (RegistryKey progKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + ProgId))
            {
                progKey.SetValue("", "新しいアーカイブ (ウィザード)");
                using (RegistryKey iconKey = progKey.CreateSubKey("DefaultIcon"))
                    iconKey.SetValue("", exePath + ",0");
            }

            using (RegistryKey extKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + DummyExt))
            {
                extKey.SetValue("", ProgId);
                using (RegistryKey shellNewKey = extKey.CreateSubKey("ShellNew"))
                {
                    shellNewKey.SetValue("Command", string.Format("\"{0}\" /new \"%1\"", exePath));
                    shellNewKey.SetValue("ItemName", "新しいアーカイブ");
                }
            }
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }

        public static void UnregisterShellNew()
        {
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\.zip\ShellNew", false);
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\Unfreezer.Archive", false);
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\" + DummyExt, false);
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\" + ProgId, false);
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
