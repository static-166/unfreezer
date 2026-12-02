using System;
using System.IO;
using System.IO.Compression;

namespace Unfreezer.Config
{
    public class AppConfig
    {
        public bool ShowCompleteMessage { get; set; }
        public CompressionLevel Level { get; set; }

        public AppConfig()
        {
            ShowCompleteMessage = true;
            Level = CompressionLevel.Optimal;
        }

        public static AppConfig Load(string iniPath)
        {
            AppConfig cfg = new AppConfig();
            if (!File.Exists(iniPath))
            {
                cfg.Save(iniPath);
                return cfg;
            }

            foreach (string line in File.ReadAllLines(iniPath))
            {
                int eqIndex = line.IndexOf('=');
                if (eqIndex <= 0) continue;

                string key = line.Substring(0, eqIndex).Trim();
                string val = line.Substring(eqIndex + 1).Trim();

                if (key == "ShowCompleteMessage")
                {
                    bool b;
                    if (bool.TryParse(val, out b)) cfg.ShowCompleteMessage = b;
                }
                else if (key == "CompressionLevel")
                {
                    CompressionLevel lv;
                    if (Enum.TryParse(val, true, out lv)) cfg.Level = lv;
                }
            }
            return cfg;
        }

        public void Save(string iniPath)
        {
            File.WriteAllLines(iniPath, new string[]
            {
                "ShowCompleteMessage=" + ShowCompleteMessage.ToString().ToLowerInvariant(),
                "CompressionLevel=" + Level.ToString()
            });
        }
    }
}
