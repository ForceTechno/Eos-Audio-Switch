using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace EAS
{
    public sealed class AppSettings
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "EosAudioSwitch";

        public uint OutputModifiers { get; set; }
        public Keys OutputKey { get; set; }
        public uint InputModifiers { get; set; }
        public Keys InputKey { get; set; }
        public bool SyncInputWithOutput { get; set; }
        public bool StartWithWindows { get; set; }
        public bool CloseToTray { get; set; }
        public bool IncludeCommunications { get; set; }
        public string Language { get; set; }

        public AppSettings()
        {
            OutputModifiers = 0;
            OutputKey = Keys.None;
            InputModifiers = 0;
            InputKey = Keys.None;
            SyncInputWithOutput = false;
            StartWithWindows = false;
            CloseToTray = true;
            IncludeCommunications = true;
            Language = Localization.DetectSystemLanguage();
        }

        public static string GetSettingsPath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(Path.Combine(appData, "EAS"), "settings.cfg");
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            string path = GetSettingsPath();
            if (File.Exists(path))
            {
                try
                {
                    string[] lines = File.ReadAllLines(path);
                    foreach (string rawLine in lines)
                    {
                        string line = rawLine.Trim();
                        if (line.Length == 0 || line.StartsWith("#")) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;

                        string key = line.Substring(0, eq).Trim();
                        string val = line.Substring(eq + 1).Trim();

                        uint u;
                        int iv;
                        bool b;

                        if (key == "OutputModifiers" && uint.TryParse(val, out u)) s.OutputModifiers = u;
                        else if (key == "OutputKey" && int.TryParse(val, out iv)) s.OutputKey = (Keys)iv;
                        else if (key == "InputModifiers" && uint.TryParse(val, out u)) s.InputModifiers = u;
                        else if (key == "InputKey" && int.TryParse(val, out iv)) s.InputKey = (Keys)iv;
                        else if (key == "SyncInputWithOutput" && bool.TryParse(val, out b)) s.SyncInputWithOutput = b;
                        else if (key == "StartWithWindows" && bool.TryParse(val, out b)) s.StartWithWindows = b;
                        else if (key == "CloseToTray" && bool.TryParse(val, out b)) s.CloseToTray = b;
                        else if (key == "IncludeCommunications" && bool.TryParse(val, out b)) s.IncludeCommunications = b;
                        else if (key == "Language" && Localization.IsSupported(val)) s.Language = val.ToLowerInvariant();
                    }
                }
                catch
                {
                }
            }

            s.StartWithWindows = IsStartupEnabled();
            return s;
        }

        public void Save()
        {
            try
            {
                string path = GetSettingsPath();
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string[] lines = new string[]
                {
                    "# EAS - Eos Audio Switch Konfiguration",
                    "OutputModifiers=" + OutputModifiers,
                    "OutputKey=" + (int)OutputKey,
                    "InputModifiers=" + InputModifiers,
                    "InputKey=" + (int)InputKey,
                    "SyncInputWithOutput=" + SyncInputWithOutput,
                    "StartWithWindows=" + StartWithWindows,
                    "CloseToTray=" + CloseToTray,
                    "IncludeCommunications=" + IncludeCommunications,
                    "Language=" + Language
                };
                File.WriteAllLines(path, lines);
            }
            catch
            {
            }
        }

        public static bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(RunValueName);
                    return val != null && !string.IsNullOrEmpty(val.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool SetStartupEnabled(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return false;
                    if (enable)
                    {
                        string exePath = Application.ExecutablePath;
                        key.SetValue(RunValueName, "\"" + exePath + "\" --tray");
                    }
                    else
                    {
                        key.DeleteValue(RunValueName, false);
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
