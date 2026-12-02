using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Unfreezer.Config;
using Unfreezer.Core;
using Unfreezer.Freeze;
using Unfreezer.Settings;
using Unfreezer.UI;
using Unfreezer.Unfreeze;
using Unfreezer.Wizard;

namespace Unfreezer
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Unfreezer.ini");
            AppConfig config = AppConfig.Load(iniPath);

            if (args.Length >= 2 && string.Equals((string)args.GetValue(0), "/new", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string argPath = (string)args.GetValue(1);
                    string targetDir = Directory.Exists(argPath) ? argPath : Path.GetDirectoryName(argPath);
                    if (File.Exists(argPath))
                    {
                        try { File.Delete(argPath); } catch { }
                    }
                    RunWizard(targetDir, null, "新しいアーカイブ", config);
                }
                catch (Exception ex) { DialogHelper.ShowError("エラーが発生しました:\n" + ex.Message); }
                return;
            }

            if (args.Length == 0)
            {
                string exePath = Assembly.GetExecutingAssembly().Location;
                using (SettingsForm settings = new SettingsForm(iniPath, exePath, config))
                {
                    settings.ShowDialog();
                }
                return;
            }

            try
            {
                string firstArg = (string)args.GetValue(0);
                if (args.Length == 1 && PathHelper.IsArchive(firstArg))
                {
                    string outDir = Extractor.ExtractZip(firstArg);
                    if (config.ShowCompleteMessage)
                        DialogHelper.ShowNotify("Unfreezer - 解凍完了", Path.GetFileName(outDir) + " に解凍しました。");
                }
                else
                {
                    string targetDir = Path.GetDirectoryName(firstArg);
                    string defaultName = (args.Length == 1) ? Path.GetFileNameWithoutExtension(firstArg) : "Archive";
                    RunWizard(targetDir, args, defaultName, config);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (UnauthorizedAccessException)
            {
                DialogHelper.ShowError("アクセスが拒否されました。\n書き込み権限のあるフォルダで実行してください。");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError("エラーが発生しました:\n" + ex.Message);
            }
        }

        static void RunWizard(string targetDir, string[] initialPaths, string defaultName, AppConfig config)
        {
            using (NewArchiveWizardForm wizard = new NewArchiveWizardForm(targetDir, initialPaths, defaultName))
            {
                if (wizard.ShowDialog() == DialogResult.OK && wizard.ResultData != null)
                {
                    string created = Compressor.CreateArchiveFromWizard(
                        wizard.ResultData.OutputPath,
                        wizard.ResultData.SourcePaths.ToArray(),
                        wizard.ResultData.Level,
                        wizard.ResultData.Password);
                    if (config.ShowCompleteMessage)
                        DialogHelper.ShowNotify("Unfreezer - 作成完了", Path.GetFileName(created) + " を作成しました。");
                }
            }
        }
    }
}
