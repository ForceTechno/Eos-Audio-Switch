using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace EAS
{
    internal static class Program
    {
        private const int SW_RESTORE = 9;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [STAThread]
        private static int Main(string[] args)
        {
            bool startInTray = false;
            bool includeComm = true;
            bool switchOutput = false;
            bool switchInput = false;
            bool switchBoth = false;
            bool listOnly = false;

            foreach (string raw in args)
            {
                string a = raw.Trim().ToLowerInvariant();
                if (a == "--tray" || a == "-t" || a == "--minimized") startInTray = true;
                else if (a == "--no-comm") includeComm = false;
                else if (a == "--switch-output" || a == "-o") switchOutput = true;
                else if (a == "--switch-input" || a == "-i") switchInput = true;
                else if (a == "--switch-both" || a == "-b") switchBoth = true;
                else if (a == "--list" || a == "-l" || a == "/list") listOnly = true;
            }

            // One-shot CLI modes (do not require GUI or single-instance lock)
            if (listOnly)
            {
                AppSettings s = AppSettings.Load();
                Localization.CurrentLanguage = s.Language;
                ShowDeviceList();
                return 0;
            }

            if (switchBoth)
            {
                AudioCore.CycleDevice(EDataFlow.eRender, includeComm);
                AudioCore.CycleDevice(EDataFlow.eCapture, includeComm);
                return 0;
            }

            if (switchOutput || switchInput)
            {
                if (switchOutput) AudioCore.CycleDevice(EDataFlow.eRender, includeComm);
                if (switchInput) AudioCore.CycleDevice(EDataFlow.eCapture, includeComm);
                return 0;
            }

            // Single-instance check for GUI mode
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\EosAudioSwitch_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    IntPtr existing = FindWindow(null, "EAS – Eos Audio Switch");
                    if (existing != IntPtr.Zero)
                    {
                        ShowWindow(existing, SW_RESTORE);
                        SetForegroundWindow(existing);
                    }
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm(startInTray));
                return 0;
            }
        }

        private static void ShowDeviceList()
        {
            List<AudioDeviceInfo> outputs = AudioCore.GetActiveDevices(EDataFlow.eRender);
            List<AudioDeviceInfo> inputs = AudioCore.GetActiveDevices(EDataFlow.eCapture);

            string msg = Localization.Get("ListOutputs") + " (" + outputs.Count + "):\n";
            for (int i = 0; i < outputs.Count; i++)
            {
                msg += (outputs[i].IsDefault ? "[*] " : "[ ] ") + (i + 1) + ". " + outputs[i].Name + "\n";
            }

            msg += "\n" + Localization.Get("ListInputs") + " (" + inputs.Count + "):\n";
            for (int i = 0; i < inputs.Count; i++)
            {
                msg += (inputs[i].IsDefault ? "[*] " : "[ ] ") + (i + 1) + ". " + inputs[i].Name + "\n";
            }

            MessageBox.Show(msg, "EAS – Eos Audio Switch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
