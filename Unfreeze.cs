using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using Unfreezer.Core;
using Unfreezer.Password;

namespace Unfreezer.Unfreeze
{
    public class Extractor
    {
        public static string ExtractZip(string archivePath)
        {
            string parentDir = Path.GetDirectoryName(archivePath);
            string folderName = PathHelper.GetArchiveBaseName(archivePath);
            string tempExtractDir = PathHelper.GetNextTempWorkPath(true);
            Directory.CreateDirectory(tempExtractDir);

            try
            {
                string sevenZip = PathHelper.Get7zExePath();
                if (sevenZip != null)
                {
                    ExtractWith7z(sevenZip, archivePath, tempExtractDir);
                }
                else if (string.Equals(Path.GetExtension(archivePath), ".zip", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ZipFile.ExtractToDirectory(archivePath, tempExtractDir, Encoding.Default);
                    }
                    catch
                    {
                        throw new Exception("標準エンジンではパスワード付きまたは特殊なZIPを解凍できません。7z.exe を配置してください。");
                    }
                }
                else
                {
                    if (!TryRunProcess("tar.exe", string.Format("-xf \"{0}\" -C \"{1}\"", archivePath, tempExtractDir)))
                    {
                        throw new Exception("解凍に失敗しました。7z.exe を配置するとパスワード付きや多形式に対応できます。");
                    }
                }

                return FinalizeSmartExtract(tempExtractDir, parentDir, folderName);
            }
            catch
            {
                if (Directory.Exists(tempExtractDir)) try { Directory.Delete(tempExtractDir, true); } catch { }
                throw;
            }
        }

        private static string FinalizeSmartExtract(string tempDir, string parentDir, string defaultFolderName)
        {
            string[] files = Directory.GetFiles(tempDir);
            string[] dirs = Directory.GetDirectories(tempDir);

            if (files.Length == 0 && dirs.Length == 1)
            {
                string singleSubDir = (string)dirs.GetValue(0);
                string subDirName = Path.GetFileName(singleSubDir);
                string finalDest = PathHelper.GetUniquePath(Path.Combine(parentDir, subDirName), true);
                PathHelper.MoveDirectorySafe(singleSubDir, finalDest);
                if (Directory.Exists(tempDir)) try { Directory.Delete(tempDir, true); } catch { }
                return finalDest;
            }

            string normalDest = PathHelper.GetUniquePath(Path.Combine(parentDir, defaultFolderName), true);
            PathHelper.MoveDirectorySafe(tempDir, normalDest);
            return normalDest;
        }

        private static void ExtractWith7z(string sevenZip, string archivePath, string extractPath)
        {
            string ext = PathHelper.GetArchiveExtension(archivePath).ToLowerInvariant();
            if (ext.StartsWith(".tar.") || ext == ".tgz" || ext == ".txz" || ext == ".tbz2" || ext == ".tbz" || ext == ".tzst" || ext == ".taz")
            {
                string tempTarDir = PathHelper.GetNextTempWorkPath(true);
                Directory.CreateDirectory(tempTarDir);
                try
                {
                    Execute7zWithPasswordRetry(sevenZip, archivePath, tempTarDir, extractPath);
                    string[] innerFiles = Directory.GetFiles(tempTarDir);
                    if (innerFiles.Length == 1)
                    {
                        string innerTar = (string)innerFiles.GetValue(0);
                        Execute7zWithPasswordRetry(sevenZip, innerTar, extractPath, extractPath);
                    }
                }
                finally
                {
                    if (Directory.Exists(tempTarDir)) try { Directory.Delete(tempTarDir, true); } catch { }
                }
                return;
            }

            Execute7zWithPasswordRetry(sevenZip, archivePath, extractPath, extractPath);
        }

        private static void Execute7zWithPasswordRetry(string sevenZip, string srcFile, string destDir, string cleanupDir)
        {
            if (TryRunProcess(sevenZip, string.Format("x \"{0}\" -o\"{1}\" -p\"\" -y", srcFile, destDir)))
            {
                return;
            }

            while (true)
            {
                string pwd = PasswordDialogForm.AskPassword(
                    "Unfreezer - パスワード入力",
                    Path.GetFileName(srcFile) + " のパスワードを入力してください:");

                if (pwd == null)
                {
                    if (Directory.Exists(cleanupDir)) try { Directory.Delete(cleanupDir, true); } catch { }
                    throw new OperationCanceledException("解凍がキャンセルされました。");
                }

                if (TryRunProcess(sevenZip, string.Format("x \"{0}\" -o\"{1}\" -p\"{2}\" -y", srcFile, destDir, pwd)))
                {
                    return;
                }
            }
        }

        private static bool TryRunProcess(string exe, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = arguments,
                CreateNoWindow = true,
                UseShellExecute = false
            };
            using (Process proc = Process.Start(psi))
            {
                proc.WaitForExit();
                return proc.ExitCode == 0;
            }
        }
    }
}
