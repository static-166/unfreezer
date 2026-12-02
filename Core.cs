using System;
using System.Collections.Generic;
using System.IO;

namespace Unfreezer.Core
{
    public static class PathHelper
    {
        private static readonly HashSet<string> SupportedExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".zip", ".zipx", ".7z", ".rar", ".r00", ".lzh", ".lha",
            ".tar", ".gz", ".tgz", ".bz2", ".tbz2", ".tbz", ".xz", ".txz",
            ".zst", ".tzst", ".br", ".lz4", ".lz5", ".lizard", ".lzma", ".lzma86",
            ".cab", ".iso", ".udf", ".wim", ".swm", ".esd",
            ".arj", ".z", ".taz", ".cpio", ".rpm", ".deb", ".msi", ".msp", ".msu",
            ".dmg", ".hfs", ".hfsx", ".xar", ".pkg",
            ".vhd", ".vhdx", ".vmdk", ".vdi", ".qcow", ".qcow2", ".img",
            ".squashfs", ".cramfs", ".ext", ".ext2", ".ext3", ".ext4", ".ntfs", ".fat",
            ".nsis", ".chm", ".chw", ".chi", ".chq", ".epub", ".jar", ".war", ".ear", ".apk", ".ipa", ".xpi", ".crx"
        };

        private static readonly string[] CompoundExts = new string[]
        {
            ".tar.gz", ".tar.bz2", ".tar.xz", ".tar.zst", ".tar.lz4", ".tar.br", ".tar.lzma"
        };

        public static string GetWorkTempDir()
        {
            string primary = @"C:\.unfreeze\temp";
            try
            {
                if (!Directory.Exists(primary)) Directory.CreateDirectory(primary);
                return primary;
            }
            catch
            {
                string fallback = Path.Combine(Path.GetTempPath(), @".unfreeze\temp");
                if (!Directory.Exists(fallback)) Directory.CreateDirectory(fallback);
                return fallback;
            }
        }

        public static string GetNextTempWorkPath(bool isDirectory)
        {
            string tempDir = GetWorkTempDir();
            int num = 1;
            while (true)
            {
                string candidate = Path.Combine(tempDir, num.ToString() + ".tmp");
                if (!File.Exists(candidate) && !Directory.Exists(candidate))
                {
                    return candidate;
                }
                num++;
            }
        }

        public static void MoveFileSafe(string srcFile, string destFile)
        {
            if (File.Exists(destFile)) File.Delete(destFile);
            try
            {
                File.Move(srcFile, destFile);
            }
            catch
            {
                File.Copy(srcFile, destFile, true);
                File.Delete(srcFile);
            }
        }

        public static void MoveDirectorySafe(string srcDir, string destDir)
        {
            try
            {
                Directory.Move(srcDir, destDir);
            }
            catch
            {
                CopyDirectoryRecursive(srcDir, destDir);
                Directory.Delete(srcDir, true);
            }
        }

        private static void CopyDirectoryRecursive(string srcDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(srcDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            }
            foreach (string dir in Directory.GetDirectories(srcDir))
            {
                CopyDirectoryRecursive(dir, Path.Combine(destDir, Path.GetFileName(dir)));
            }
        }

        public static string GetArchiveBaseName(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            foreach (string cExt in CompoundExts)
            {
                if (fileName.EndsWith(cExt, StringComparison.OrdinalIgnoreCase))
                {
                    return fileName.Substring(0, fileName.Length - cExt.Length);
                }
            }
            return Path.GetFileNameWithoutExtension(filePath);
        }

        public static string GetArchiveExtension(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            foreach (string cExt in CompoundExts)
            {
                if (fileName.EndsWith(cExt, StringComparison.OrdinalIgnoreCase)) return cExt;
            }
            return Path.GetExtension(filePath);
        }

        public static string GetUniquePath(string basePath, bool isDirectory)
        {
            string result = basePath;
            int count = 1;
            string dir = Path.GetDirectoryName(basePath);
            string name = isDirectory ? Path.GetFileName(basePath) : GetArchiveBaseName(basePath);
            string ext = isDirectory ? "" : GetArchiveExtension(basePath);

            while (isDirectory ? Directory.Exists(result) : File.Exists(result))
            {
                result = Path.Combine(dir, string.Format("{0}_{1}{2}", name, count, ext));
                count++;
            }
            return result;
        }

        public static bool IsArchive(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            return SupportedExts.Contains(Path.GetExtension(filePath));
        }

        public static string Get7zExePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path7z = Path.Combine(baseDir, "7z.exe");
            if (File.Exists(path7z)) return path7z;
            string path7za = Path.Combine(baseDir, "7za.exe");
            if (File.Exists(path7za)) return path7za;
            return null;
        }
    }
}
