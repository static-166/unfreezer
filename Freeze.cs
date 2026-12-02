using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using Unfreezer.Core;

namespace Unfreezer.Freeze
{
    public class Compressor
    {
        public static string CompressToZip(string[] paths, CompressionLevel level = CompressionLevel.Optimal, string password = "")
        {
            string firstPath = (string)paths.GetValue(0);
            string parentDir = Path.GetDirectoryName(firstPath);
            string baseName = (paths.Length == 1) ? Path.GetFileNameWithoutExtension(firstPath) : "Archive";
            string zipPath = PathHelper.GetUniquePath(Path.Combine(parentDir, baseName + ".zip"), false);
            return CreateArchiveFromWizard(zipPath, paths, level, password);
        }

        public static string CreateArchiveFromWizard(string outputPath, string[] paths, CompressionLevel level, string password = "")
        {
            string targetPath = PathHelper.GetUniquePath(outputPath, false);
            string ext = PathHelper.GetArchiveExtension(targetPath).ToLowerInvariant();
            string tempFile = PathHelper.GetNextTempWorkPath(false);

            try
            {
                string sevenZip = PathHelper.Get7zExePath();
                if (sevenZip != null)
                {
                    CreateWith7z(sevenZip, tempFile, ext, paths, level, password);
                }
                else
                {
                    if (!string.IsNullOrEmpty(password))
                    {
                        throw new Exception("パスワード付きアーカイブの作成には 7z.exe が必要です。");
                    }

                    if (ext == ".tar.gz" || ext == ".tar")
                    {
                        CreateWithTar(tempFile, paths, ext == ".tar.gz");
                    }
                    else
                    {
                        CreateWithDotNetZip(tempFile, paths, level);
                    }
                }

                PathHelper.MoveFileSafe(tempFile, targetPath);
                return targetPath;
            }
            catch
            {
                if (File.Exists(tempFile)) try { File.Delete(tempFile); } catch { }
                throw;
            }
        }

        private static void CreateWithDotNetZip(string tempFile, string[] paths, CompressionLevel level)
        {
            using (ZipArchive archive = ZipFile.Open(tempFile, ZipArchiveMode.Create, Encoding.UTF8))
            {
                if (paths != null)
                {
                    foreach (string path in paths)
                    {
                        if (File.Exists(path))
                        {
                            archive.CreateEntryFromFile(path, Path.GetFileName(path), level);
                        }
                        else if (Directory.Exists(path))
                        {
                            string rootFolderName = Path.GetFileName(path);
                            int baseLength = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Length + 1;
                            foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                            {
                                string entryName = Path.Combine(rootFolderName, file.Substring(baseLength)).Replace('\\', '/');
                                archive.CreateEntryFromFile(file, entryName, level);
                            }
                        }
                    }
                }
            }
        }

        private static string Get7zTypeFlag(string ext)
        {
            if (ext == ".zip") return "-tzip";
            if (ext == ".7z") return "-t7z";
            if (ext == ".tar") return "-ttar";
            if (ext == ".gz" || ext == ".tar.gz") return "-tgzip";
            if (ext == ".xz" || ext == ".tar.xz") return "-txz";
            if (ext == ".bz2" || ext == ".tar.bz2") return "-tbzip2";
            if (ext == ".zst" || ext == ".tar.zst") return "-tzstd";
            if (ext == ".wim") return "-twim";
            return "";
        }

        private static void CreateWith7z(string sevenZip, string tempFile, string ext, string[] paths, CompressionLevel level, string password)
        {
            int mx = (level == CompressionLevel.NoCompression) ? 0 : (level == CompressionLevel.Fastest) ? 1 : 5;
            string typeFlag = Get7zTypeFlag(ext);

            string pwdArg = "";
            if (!string.IsNullOrEmpty(password))
            {
                pwdArg = string.Format(" -p\"{0}\"", password);
                if (ext == ".7z") pwdArg += " -mhe=on";
            }

            if (ext.StartsWith(".tar."))
            {
                string innerTarTmp = PathHelper.GetNextTempWorkPath(false);
                try
                {
                    CreateWith7z(sevenZip, innerTarTmp, ".tar", paths, CompressionLevel.NoCompression, "");
                    string cmd = string.Format("a {0} -mx={1}{2} \"{3}\" \"{4}\"", typeFlag, mx, pwdArg, tempFile, innerTarTmp);
                    RunProcess(sevenZip, cmd, Path.GetDirectoryName(tempFile));
                }
                finally
                {
                    if (File.Exists(innerTarTmp)) try { File.Delete(innerTarTmp); } catch { }
                }
                return;
            }

            if (paths == null || paths.Length == 0)
            {
                string emptyDir = PathHelper.GetNextTempWorkPath(true);
                Directory.CreateDirectory(emptyDir);
                try
                {
                    string cmd = string.Format("a {0} -mx={1}{2} \"{3}\" \"{4}\\*\"", typeFlag, mx, pwdArg, tempFile, emptyDir);
                    RunProcess(sevenZip, cmd, emptyDir);
                }
                finally
                {
                    if (Directory.Exists(emptyDir)) try { Directory.Delete(emptyDir, true); } catch { }
                }
                return;
            }

            List<string> args = new List<string>();
            args.Add("a");
            if (!string.IsNullOrEmpty(typeFlag)) args.Add(typeFlag);
            args.Add("-mx=" + mx);
            if (!string.IsNullOrEmpty(pwdArg)) args.Add(pwdArg.Trim());
            args.Add("\"" + tempFile + "\"");
            foreach (string p in paths) args.Add("\"" + p + "\"");

            string firstPath = (string)paths.GetValue(0);
            RunProcess(sevenZip, string.Join(" ", args.ToArray()), Path.GetDirectoryName(firstPath));
        }

        private static void CreateWithTar(string tempFile, string[] paths, bool useGzip)
        {
            if (paths == null || paths.Length == 0)
            {
                File.WriteAllBytes(tempFile, (byte[])Array.CreateInstance(typeof(byte), 0));
                return;
            }
            string firstPath = (string)paths.GetValue(0);
            string workDir = Path.GetDirectoryName(firstPath);
            List<string> args = new List<string>();
            args.Add(useGzip ? "-czf" : "-cf");
            args.Add("\"" + tempFile + "\"");
            foreach (string p in paths) args.Add("\"" + Path.GetFileName(p) + "\"");
            RunProcess("tar.exe", string.Join(" ", args.ToArray()), workDir);
        }

        private static void RunProcess(string exe, string arguments, string workDir)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = arguments,
                WorkingDirectory = workDir,
                CreateNoWindow = true,
                UseShellExecute = false
            };
            using (Process proc = Process.Start(psi))
            {
                proc.WaitForExit();
                if (proc.ExitCode != 0) throw new Exception(Path.GetFileName(exe) + " による圧縮処理に失敗しました。");
            }
        }
    }
}
