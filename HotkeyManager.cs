using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EAS
{
    public static class HotkeyHelper
    {
        public const int WM_HOTKEY = 0x0312;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;
        public const uint MOD_NOREPEAT = 0x4000;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public static string FormatHotkey(uint modifiers, Keys key)
        {
            if (key == Keys.None)
            {
                return Localization.Get("HotkeyNotSet");
            }

            List<string> parts = new List<string>();
            if ((modifiers & MOD_CONTROL) != 0) parts.Add(Localization.Get("ModCtrl"));
            if ((modifiers & MOD_ALT) != 0) parts.Add(Localization.Get("ModAlt"));
            if ((modifiers & MOD_SHIFT) != 0) parts.Add(Localization.Get("ModShift"));
            if ((modifiers & MOD_WIN) != 0) parts.Add(Localization.Get("ModWin"));
            parts.Add(FormatKeyName(key));
            return string.Join(" + ", parts.ToArray());
        }

        private static string FormatKeyName(Keys key)
        {
            switch (key)
            {
                case Keys.Oemtilde: return "Ö";
                case Keys.Oem1: return "Ü";
                case Keys.Oem7: return "Ä";
                case Keys.OemOpenBrackets: return "ß";
                case Keys.Oemcomma: return ",";
                case Keys.OemPeriod: return ".";
                case Keys.OemMinus: return "-";
                case Keys.Oemplus: return "+";
                case Keys.Space: return Localization.Get("KeySpace");
                case Keys.PageUp: return Localization.Get("KeyPgUp");
                case Keys.PageDown: return Localization.Get("KeyPgDn");
                case Keys.Up: return "↑";
                case Keys.Down: return "↓";
                case Keys.Left: return "←";
                case Keys.Right: return "→";
                case Keys.Insert: return Localization.Get("KeyInsert");
                case Keys.Delete: return Localization.Get("KeyDelete");
                case Keys.Home: return Localization.Get("KeyHome");
                case Keys.End: return Localization.Get("KeyEnd");
                case Keys.D0: return "0";
                case Keys.D1: return "1";
                case Keys.D2: return "2";
                case Keys.D3: return "3";
                case Keys.D4: return "4";
                case Keys.D5: return "5";
                case Keys.D6: return "6";
                case Keys.D7: return "7";
                case Keys.D8: return "8";
                case Keys.D9: return "9";
                default:
                    return key.ToString();
            }
        }
    }

    public sealed class HotkeyChangedEventArgs : EventArgs
    {
        public uint Modifiers { get; private set; }
        public Keys Key { get; private set; }

        public HotkeyChangedEventArgs(uint modifiers, Keys key)
        {
            Modifiers = modifiers;
            Key = key;
        }
    }

    public sealed class HotkeyBox : TextBox
    {
        private uint _modifiers;
        private Keys _key;
        private bool _capturing;

        public event EventHandler<HotkeyChangedEventArgs> HotkeyChanged;

        public uint Modifiers
        {
            get { return _modifiers; }
        }

        public Keys HotkeyKey
        {
            get { return _key; }
        }

        public HotkeyBox()
        {
            ReadOnly = true;
            ShortcutsEnabled = false;
            Cursor = Cursors.Hand;
            TextAlign = HorizontalAlignment.Center;
            BackColor = Color.FromArgb(250, 248, 247);
            ForeColor = Color.FromArgb(40, 40, 40);
            BorderStyle = BorderStyle.FixedSingle;
            UpdateDisplay();
        }

        public void SetHotkey(uint modifiers, Keys key)
        {
            _modifiers = modifiers;
            _key = key;
            UpdateDisplay();
        }

        public void ClearHotkey()
        {
            _modifiers = 0;
            _key = Keys.None;
            _capturing = false;
            UpdateDisplay();
            OnHotkeyChanged();
        }

        public void RefreshText()
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_capturing)
            {
                Text = Localization.Get("HotkeyPress");
            }
            else
            {
                Text = HotkeyHelper.FormatHotkey(_modifiers, _key);
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _capturing = true;
            BackColor = Color.FromArgb(253, 242, 244);
            UpdateDisplay();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _capturing = false;
            BackColor = Enabled ? Color.FromArgb(250, 248, 247) : Color.FromArgb(236, 234, 233);
            UpdateDisplay();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            BackColor = Enabled ? Color.FromArgb(250, 248, 247) : Color.FromArgb(236, 234, 233);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!_capturing)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            Keys keyCode = keyData & Keys.KeyCode;

            // Escape cancels capture
            if (keyCode == Keys.Escape)
            {
                _capturing = false;
                UpdateDisplay();
                if (Parent != null) Parent.Focus();
                return true;
            }

            // Backspace / Delete without modifiers clears hotkey
            if ((keyCode == Keys.Back || keyCode == Keys.Delete) &&
                (keyData & (Keys.Control | Keys.Alt | Keys.Shift)) == Keys.None)
            {
                ClearHotkey();
                if (Parent != null) Parent.Focus();
                return true;
            }

            // Ignore standalone modifier keys while waiting for main key
            if (keyCode == Keys.ControlKey || keyCode == Keys.ShiftKey ||
                keyCode == Keys.Menu || keyCode == Keys.LWin || keyCode == Keys.RWin)
            {
                return true;
            }

            uint mods = 0;
            if ((keyData & Keys.Control) != 0) mods |= HotkeyHelper.MOD_CONTROL;
            if ((keyData & Keys.Alt) != 0) mods |= HotkeyHelper.MOD_ALT;
            if ((keyData & Keys.Shift) != 0) mods |= HotkeyHelper.MOD_SHIFT;

            _modifiers = mods;
            _key = keyCode;
            _capturing = false;
            UpdateDisplay();
            OnHotkeyChanged();
            if (Parent != null) Parent.Focus();
            return true;
        }

        private void OnHotkeyChanged()
        {
            EventHandler<HotkeyChangedEventArgs> handler = HotkeyChanged;
            if (handler != null)
            {
                handler(this, new HotkeyChangedEventArgs(_modifiers, _key));
            }
        }
    }
}
