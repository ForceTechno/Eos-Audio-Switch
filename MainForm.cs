using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace EAS
{
    public sealed class MainForm : Form
    {
        private const int HOTKEY_ID_OUTPUT = 1;
        private const int HOTKEY_ID_INPUT = 2;

        // EAS Brand Colors sampled directly from eas_logo.png
        private static readonly Color ColorBordeaux = Color.FromArgb(116, 16, 36);      // #741024
        private static readonly Color ColorBordeauxHover = Color.FromArgb(145, 24, 48);
        private static readonly Color ColorDarkGreen = Color.FromArgb(20, 53, 35);      // #143523
        private static readonly Color ColorDarkGreenHover = Color.FromArgb(30, 74, 50);
        private static readonly Color ColorBg = Color.FromArgb(246, 244, 242);
        private static readonly Color ColorCardBorder = Color.FromArgb(220, 213, 210);
        private static readonly Color ColorText = Color.FromArgb(34, 34, 34);
        private static readonly Color ColorMuted = Color.FromArgb(105, 100, 98);

        private readonly AppSettings _settings;
        private readonly bool _startInTray;
        private bool _forceExit;
        private bool _hotkeysSuspended;

        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;
        private ToolTip _toolTip;

        private Label _lblOutputDevice;
        private Label _lblOutputCount;
        private HotkeyBox _hkOutput;
        private Button _btnClearOutput;
        private Label _lblOutputHkStatus;

        private Label _lblInputDevice;
        private Label _lblInputCount;
        private HotkeyBox _hkInput;
        private Button _btnClearInput;
        private Label _lblInputHkStatus;

        private CheckBox _chkSync;
        private CheckBox _chkStartWithWindows;
        private CheckBox _chkCloseToTray;
        private Label _lblStatus;

        private Icon _appIcon;
        private Image _logoImage;

        public MainForm(bool startInTray)
        {
            _startInTray = startInTray;
            _settings = AppSettings.Load();

            LoadResources();
            BuildUi();
            BuildTray();
            ApplySettingsToUi();
            RefreshDevices();
        }

        private void LoadResources()
        {
            Assembly asm = Assembly.GetExecutingAssembly();

            try
            {
                Stream iconStream = asm.GetManifestResourceStream("EAS.eas.ico");
                if (iconStream != null)
                {
                    _appIcon = new Icon(iconStream);
                    iconStream.Dispose();
                }
            }
            catch
            {
            }

            if (_appIcon == null)
            {
                try
                {
                    string icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "eas.ico");
                    if (File.Exists(icoPath))
                    {
                        _appIcon = new Icon(icoPath);
                    }
                    else
                    {
                        _appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                    }
                }
                catch
                {
                    _appIcon = SystemIcons.Application;
                }
            }

            try
            {
                Stream logoStream = asm.GetManifestResourceStream("EAS.eas_logo.png");
                if (logoStream != null)
                {
                    _logoImage = Image.FromStream(logoStream);
                }
            }
            catch
            {
            }

            if (_logoImage == null)
            {
                try
                {
                    string pngPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "eas_logo.png");
                    if (File.Exists(pngPath))
                    {
                        _logoImage = Image.FromFile(pngPath);
                    }
                }
                catch
                {
                }
            }
        }

        private void BuildUi()
        {
            Text = "EAS – Eos Audio Switch";
            Icon = _appIcon;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(490, 502);
            BackColor = ColorBg;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            ForeColor = ColorText;
            AutoScaleMode = AutoScaleMode.Dpi;

            _toolTip = new ToolTip();
            _toolTip.InitialDelay = 200;
            _toolTip.ReshowDelay = 100;
            _toolTip.AutoPopDelay = 15000;

            // Header panel (Dark Green with Bordeaux bottom accent bar)
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 82;
            header.BackColor = ColorDarkGreen;
            Controls.Add(header);

            Panel logoBadge = new Panel();
            logoBadge.Size = new Size(58, 58);
            logoBadge.Location = new Point(20, 12);
            logoBadge.BackColor = Color.White;
            logoBadge.Paint += delegate(object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(ColorBordeaux, 2f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, logoBadge.Width - 1, logoBadge.Height - 1);
                }
            };
            header.Controls.Add(logoBadge);

            if (_logoImage != null)
            {
                PictureBox picLogo = new PictureBox();
                picLogo.Image = _logoImage;
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.BackColor = Color.White;
                picLogo.Location = new Point(3, 3);
                picLogo.Size = new Size(52, 52);
                logoBadge.Controls.Add(picLogo);
            }

            Label lblTitle = new Label();
            lblTitle.Text = "EAS";
            lblTitle.Font = new Font("Segoe UI", 19f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(92, 13);
            header.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Eos Audio Switch";
            lblSub.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(220, 232, 224);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(94, 46);
            header.Controls.Add(lblSub);

            // Bordeaux accent stripe directly below header
            Panel stripe = new Panel();
            stripe.Dock = DockStyle.Top;
            stripe.Height = 5;
            stripe.BackColor = ColorBordeaux;
            Controls.Add(stripe);
            stripe.BringToFront();
            header.BringToFront();

            // Output Card
            Panel cardOutput = CreateCard(18, 102, 454, 118, ColorBordeaux);
            Controls.Add(cardOutput);

            Label lblOutTitle = new Label();
            lblOutTitle.Text = "AUDIOAUSGANG";
            lblOutTitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblOutTitle.ForeColor = ColorBordeaux;
            lblOutTitle.AutoSize = true;
            lblOutTitle.Location = new Point(16, 12);
            cardOutput.Controls.Add(lblOutTitle);

            _lblOutputCount = new Label();
            _lblOutputCount.Text = "";
            _lblOutputCount.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            _lblOutputCount.ForeColor = ColorMuted;
            _lblOutputCount.AutoSize = true;
            _lblOutputCount.Location = new Point(125, 12);
            cardOutput.Controls.Add(_lblOutputCount);

            _lblOutputDevice = new Label();
            _lblOutputDevice.Text = "Wird geladen...";
            _lblOutputDevice.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _lblOutputDevice.ForeColor = ColorText;
            _lblOutputDevice.Location = new Point(16, 34);
            _lblOutputDevice.Size = new Size(310, 22);
            _lblOutputDevice.AutoEllipsis = true;
            cardOutput.Controls.Add(_lblOutputDevice);

            Button btnSwitchOut = CreateFlatButton("Wechseln", ColorBordeaux, ColorBordeauxHover, 100, 30);
            btnSwitchOut.Location = new Point(338, 28);
            btnSwitchOut.Click += delegate { SwitchOutput(false); };
            cardOutput.Controls.Add(btnSwitchOut);

            Label lblOutHk = new Label();
            lblOutHk.Text = "Hotkey:";
            lblOutHk.ForeColor = ColorMuted;
            lblOutHk.AutoSize = true;
            lblOutHk.Location = new Point(16, 73);
            cardOutput.Controls.Add(lblOutHk);

            _hkOutput = new HotkeyBox();
            _hkOutput.Location = new Point(74, 69);
            _hkOutput.Size = new Size(252, 26);
            _hkOutput.HotkeyChanged += delegate(object sender, HotkeyChangedEventArgs e)
            {
                _settings.OutputModifiers = e.Modifiers;
                _settings.OutputKey = e.Key;
                _settings.Save();
                _hotkeysSuspended = false;
                RegisterConfiguredHotkeys();
                SetStatus("Hotkey für Audioausgang gespeichert.");
            };
            _hkOutput.Enter += delegate { SuspendHotkeys(); };
            _hkOutput.Leave += delegate { ResumeHotkeys(); };
            cardOutput.Controls.Add(_hkOutput);

            _btnClearOutput = CreateOutlineButton("Löschen", ColorBordeaux, 100, 26);
            _btnClearOutput.Location = new Point(338, 69);
            _btnClearOutput.Click += delegate { _hkOutput.ClearHotkey(); };
            cardOutput.Controls.Add(_btnClearOutput);

            _lblOutputHkStatus = new Label();
            _lblOutputHkStatus.Text = "";
            _lblOutputHkStatus.Font = new Font("Segoe UI", 7.8f, FontStyle.Regular);
            _lblOutputHkStatus.ForeColor = ColorBordeaux;
            _lblOutputHkStatus.Location = new Point(74, 97);
            _lblOutputHkStatus.Size = new Size(364, 16);
            cardOutput.Controls.Add(_lblOutputHkStatus);

            // Input Card
            Panel cardInput = CreateCard(18, 232, 454, 118, ColorDarkGreen);
            Controls.Add(cardInput);

            Label lblInTitle = new Label();
            lblInTitle.Text = "AUDIOEINGANG";
            lblInTitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblInTitle.ForeColor = ColorDarkGreen;
            lblInTitle.AutoSize = true;
            lblInTitle.Location = new Point(16, 12);
            cardInput.Controls.Add(lblInTitle);

            _lblInputCount = new Label();
            _lblInputCount.Text = "";
            _lblInputCount.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            _lblInputCount.ForeColor = ColorMuted;
            _lblInputCount.AutoSize = true;
            _lblInputCount.Location = new Point(125, 12);
            cardInput.Controls.Add(_lblInputCount);

            _lblInputDevice = new Label();
            _lblInputDevice.Text = "Wird geladen...";
            _lblInputDevice.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _lblInputDevice.ForeColor = ColorText;
            _lblInputDevice.Location = new Point(16, 34);
            _lblInputDevice.Size = new Size(310, 22);
            _lblInputDevice.AutoEllipsis = true;
            cardInput.Controls.Add(_lblInputDevice);

            Button btnSwitchIn = CreateFlatButton("Wechseln", ColorDarkGreen, ColorDarkGreenHover, 100, 30);
            btnSwitchIn.Location = new Point(338, 28);
            btnSwitchIn.Click += delegate { SwitchInput(false); };
            cardInput.Controls.Add(btnSwitchIn);

            Label lblInHk = new Label();
            lblInHk.Text = "Hotkey:";
            lblInHk.ForeColor = ColorMuted;
            lblInHk.AutoSize = true;
            lblInHk.Location = new Point(16, 73);
            cardInput.Controls.Add(lblInHk);

            _hkInput = new HotkeyBox();
            _hkInput.Location = new Point(74, 69);
            _hkInput.Size = new Size(252, 26);
            _hkInput.HotkeyChanged += delegate(object sender, HotkeyChangedEventArgs e)
            {
                _settings.InputModifiers = e.Modifiers;
                _settings.InputKey = e.Key;
                _settings.Save();
                _hotkeysSuspended = false;
                RegisterConfiguredHotkeys();
                SetStatus("Hotkey für Audioeingang gespeichert.");
            };
            _hkInput.Enter += delegate { SuspendHotkeys(); };
            _hkInput.Leave += delegate { ResumeHotkeys(); };
            cardInput.Controls.Add(_hkInput);

            _btnClearInput = CreateOutlineButton("Löschen", ColorDarkGreen, 100, 26);
            _btnClearInput.Location = new Point(338, 69);
            _btnClearInput.Click += delegate { _hkInput.ClearHotkey(); };
            cardInput.Controls.Add(_btnClearInput);

            _lblInputHkStatus = new Label();
            _lblInputHkStatus.Text = "";
            _lblInputHkStatus.Font = new Font("Segoe UI", 7.8f, FontStyle.Regular);
            _lblInputHkStatus.ForeColor = ColorBordeaux;
            _lblInputHkStatus.Location = new Point(74, 97);
            _lblInputHkStatus.Size = new Size(364, 16);
            cardInput.Controls.Add(_lblInputHkStatus);

            // Settings Card
            Panel cardSettings = CreateCard(18, 362, 454, 96, Color.FromArgb(140, 130, 126));
            Controls.Add(cardSettings);

            _chkSync = new CheckBox();
            _chkSync.Text = "Eingang und Ausgang gleichzeitig switchen";
            _chkSync.AutoSize = true;
            _chkSync.Location = new Point(16, 12);
            _chkSync.ForeColor = ColorText;
            _chkSync.CheckedChanged += delegate
            {
                _settings.SyncInputWithOutput = _chkSync.Checked;
                _settings.Save();
                UpdateSyncUiState();
                RegisterConfiguredHotkeys();
            };
            cardSettings.Controls.Add(_chkSync);

            // "?" Help button next to Sync checkbox
            string syncHelpText =
                "Wenn NICHT angehakt:\n" +
                "Audioausgang und Audioeingang werden separat über ihren jeweiligen Hotkey gewechselt.\n\n" +
                "Wenn ANGEHAKT:\n" +
                "Der Hotkey für den Audioausgang wechselt Audioausgang UND Audioeingang gleichzeitig. " +
                "Der separate Hotkey für den Audioeingang wird in diesem Modus deaktiviert.";

            Button btnHelp = new Button();
            btnHelp.Text = "?";
            btnHelp.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnHelp.Size = new Size(22, 22);
            btnHelp.Location = new Point(312, 11);
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.BackColor = ColorBordeaux;
            btnHelp.ForeColor = Color.White;
            btnHelp.Cursor = Cursors.Help;
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.FlatAppearance.MouseOverBackColor = ColorBordeauxHover;
            btnHelp.TabStop = false;
            btnHelp.Click += delegate
            {
                MessageBox.Show(
                    this,
                    syncHelpText,
                    "Eingang und Ausgang gleichzeitig switchen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
            _toolTip.SetToolTip(btnHelp, syncHelpText);
            cardSettings.Controls.Add(btnHelp);

            _chkStartWithWindows = new CheckBox();
            _chkStartWithWindows.Text = "Start mit Windows";
            _chkStartWithWindows.AutoSize = true;
            _chkStartWithWindows.Location = new Point(16, 40);
            _chkStartWithWindows.ForeColor = ColorText;
            _chkStartWithWindows.CheckedChanged += delegate
            {
                bool ok = AppSettings.SetStartupEnabled(_chkStartWithWindows.Checked);
                if (ok)
                {
                    _settings.StartWithWindows = _chkStartWithWindows.Checked;
                    _settings.Save();
                    SetStatus(_chkStartWithWindows.Checked
                        ? "Autostart mit Windows aktiviert."
                        : "Autostart mit Windows deaktiviert.");
                }
                else
                {
                    SetStatus("Autostart konnte nicht geändert werden.");
                }
            };
            cardSettings.Controls.Add(_chkStartWithWindows);

            _chkCloseToTray = new CheckBox();
            _chkCloseToTray.Text = "Schließen in Taskleiste";
            _chkCloseToTray.AutoSize = true;
            _chkCloseToTray.Location = new Point(16, 66);
            _chkCloseToTray.ForeColor = ColorText;
            _chkCloseToTray.CheckedChanged += delegate
            {
                _settings.CloseToTray = _chkCloseToTray.Checked;
                _settings.Save();
                SetStatus(_chkCloseToTray.Checked
                    ? "Beim Schließen wird EAS in den Infobereich minimiert."
                    : "Beim Schließen wird EAS vollständig beendet.");
            };
            cardSettings.Controls.Add(_chkCloseToTray);

            // Footer
            _lblStatus = new Label();
            _lblStatus.Text = "Bereit";
            _lblStatus.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            _lblStatus.ForeColor = ColorMuted;
            _lblStatus.Location = new Point(20, 471);
            _lblStatus.Size = new Size(340, 20);
            _lblStatus.AutoEllipsis = true;
            Controls.Add(_lblStatus);

            Button btnRefresh = CreateOutlineButton("Aktualisieren", ColorDarkGreen, 108, 25);
            btnRefresh.Location = new Point(364, 467);
            btnRefresh.Click += delegate
            {
                RefreshDevices();
                SetStatus("Geräteliste aktualisiert.");
            };
            Controls.Add(btnRefresh);
        }

        private Panel CreateCard(int x, int y, int w, int h, Color accentColor)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(w, h);
            panel.BackColor = Color.White;
            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen borderPen = new Pen(ColorCardBorder, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
                using (SolidBrush accentBrush = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(accentBrush, 0, 0, 4, panel.Height);
                }
            };
            return panel;
        }

        private Button CreateFlatButton(string text, Color bg, Color hover, int w, int h)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hover;
            return btn;
        }

        private Button CreateOutlineButton(string text, Color accent, int w, int h)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.ForeColor = accent;
            btn.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 241, 240);
            return btn;
        }

        private void BuildTray()
        {
            _trayMenu = new ContextMenuStrip();

            ToolStripMenuItem itemOpen = new ToolStripMenuItem("EAS öffnen");
            itemOpen.Font = new Font(itemOpen.Font, FontStyle.Bold);
            itemOpen.Click += delegate { RestoreFromTray(); };
            _trayMenu.Items.Add(itemOpen);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemOut = new ToolStripMenuItem("Audioausgang wechseln");
            itemOut.Click += delegate { SwitchOutput(true); };
            _trayMenu.Items.Add(itemOut);

            ToolStripMenuItem itemIn = new ToolStripMenuItem("Audioeingang wechseln");
            itemIn.Click += delegate { SwitchInput(true); };
            _trayMenu.Items.Add(itemIn);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemExit = new ToolStripMenuItem("Beenden");
            itemExit.Click += delegate
            {
                _forceExit = true;
                Close();
            };
            _trayMenu.Items.Add(itemExit);

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _appIcon;
            _trayIcon.Text = "EAS – Eos Audio Switch";
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += delegate { RestoreFromTray(); };
        }

        private void ApplySettingsToUi()
        {
            _hkOutput.SetHotkey(_settings.OutputModifiers, _settings.OutputKey);
            _hkInput.SetHotkey(_settings.InputModifiers, _settings.InputKey);
            _chkSync.Checked = _settings.SyncInputWithOutput;
            _chkStartWithWindows.Checked = _settings.StartWithWindows;
            _chkCloseToTray.Checked = _settings.CloseToTray;
            UpdateSyncUiState();
        }

        private void UpdateSyncUiState()
        {
            bool sync = _chkSync.Checked;
            _hkInput.Enabled = !sync;
            _btnClearInput.Enabled = !sync;
            if (sync)
            {
                _lblInputHkStatus.ForeColor = ColorMuted;
                _lblInputHkStatus.Text = "Wird über den Hotkey für Audioausgang mitgewechselt.";
            }
            else
            {
                _lblInputHkStatus.Text = "";
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterConfiguredHotkeys();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_startInTray)
            {
                Hide();
            }
        }

        private void SuspendHotkeys()
        {
            _hotkeysSuspended = true;
            if (IsHandleCreated)
            {
                HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_OUTPUT);
                HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_INPUT);
            }
        }

        private void ResumeHotkeys()
        {
            if (_hotkeysSuspended)
            {
                _hotkeysSuspended = false;
                RegisterConfiguredHotkeys();
            }
        }

        private void RegisterConfiguredHotkeys()
        {
            if (!IsHandleCreated) return;

            HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_OUTPUT);
            HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_INPUT);

            // Output Hotkey
            _lblOutputHkStatus.Text = "";
            if (_settings.OutputKey != Keys.None)
            {
                bool ok = HotkeyHelper.RegisterHotKey(
                    Handle,
                    HOTKEY_ID_OUTPUT,
                    _settings.OutputModifiers | HotkeyHelper.MOD_NOREPEAT,
                    (uint)_settings.OutputKey);
                if (!ok)
                {
                    _lblOutputHkStatus.ForeColor = ColorBordeaux;
                    _lblOutputHkStatus.Text = "Hotkey konnte nicht registriert werden (bereits belegt?).";
                }
            }

            // Input Hotkey (only when sync is off)
            if (!_settings.SyncInputWithOutput)
            {
                _lblInputHkStatus.Text = "";
                if (_settings.InputKey != Keys.None)
                {
                    if (_settings.OutputKey == _settings.InputKey &&
                        _settings.OutputModifiers == _settings.InputModifiers)
                    {
                        _lblInputHkStatus.ForeColor = ColorBordeaux;
                        _lblInputHkStatus.Text = "Gleicher Hotkey wie Audioausgang.";
                    }
                    else
                    {
                        bool ok = HotkeyHelper.RegisterHotKey(
                            Handle,
                            HOTKEY_ID_INPUT,
                            _settings.InputModifiers | HotkeyHelper.MOD_NOREPEAT,
                            (uint)_settings.InputKey);
                        if (!ok)
                        {
                            _lblInputHkStatus.ForeColor = ColorBordeaux;
                            _lblInputHkStatus.Text = "Hotkey konnte nicht registriert werden (bereits belegt?).";
                        }
                    }
                }
            }
            else
            {
                _lblInputHkStatus.ForeColor = ColorMuted;
                _lblInputHkStatus.Text = "Wird über den Hotkey für Audioausgang mitgewechselt.";
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == HotkeyHelper.WM_HOTKEY && !_hotkeysSuspended)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_ID_OUTPUT)
                {
                    if (_settings.SyncInputWithOutput)
                    {
                        SwitchBoth(true);
                    }
                    else
                    {
                        SwitchOutput(true);
                    }
                    return;
                }
                else if (id == HOTKEY_ID_INPUT && !_settings.SyncInputWithOutput)
                {
                    SwitchInput(true);
                    return;
                }
            }

            base.WndProc(ref m);
        }

        private void SwitchOutput(bool fromBackground)
        {
            SwitchResult res = AudioCore.CycleDevice(EDataFlow.eRender, _settings.IncludeCommunications);
            RefreshDevices();
            if (res.Success)
            {
                string msg = "Ausgang: " + res.NewDeviceName;
                SetStatus(msg);
                if (fromBackground && !Visible)
                {
                    _trayIcon.ShowBalloonTip(1500, "EAS – Audioausgang", res.NewDeviceName, ToolTipIcon.Info);
                }
            }
            else
            {
                SetStatus(res.ErrorMessage);
            }
        }

        private void SwitchInput(bool fromBackground)
        {
            SwitchResult res = AudioCore.CycleDevice(EDataFlow.eCapture, _settings.IncludeCommunications);
            RefreshDevices();
            if (res.Success)
            {
                string msg = "Eingang: " + res.NewDeviceName;
                SetStatus(msg);
                if (fromBackground && !Visible)
                {
                    _trayIcon.ShowBalloonTip(1500, "EAS – Audioeingang", res.NewDeviceName, ToolTipIcon.Info);
                }
            }
            else
            {
                SetStatus(res.ErrorMessage);
            }
        }

        private void SwitchBoth(bool fromBackground)
        {
            SwitchResult outRes = AudioCore.CycleDevice(EDataFlow.eRender, _settings.IncludeCommunications);
            SwitchResult inRes = AudioCore.CycleDevice(EDataFlow.eCapture, _settings.IncludeCommunications);
            RefreshDevices();

            string outName = outRes.Success ? outRes.NewDeviceName : "Fehler";
            string inName = inRes.Success ? inRes.NewDeviceName : "Fehler";
            SetStatus("Ausgang: " + outName + " | Eingang: " + inName);

            if (fromBackground && !Visible)
            {
                _trayIcon.ShowBalloonTip(
                    1800,
                    "EAS – Ausgang & Eingang gewechselt",
                    "Ausgang: " + outName + "\nEingang: " + inName,
                    ToolTipIcon.Info);
            }
        }

        private void RefreshDevices()
        {
            UpdateDeviceLabels(EDataFlow.eRender, _lblOutputDevice, _lblOutputCount, "Kein aktiver Ausgang");
            UpdateDeviceLabels(EDataFlow.eCapture, _lblInputDevice, _lblInputCount, "Kein aktiver Eingang");
        }

        private void UpdateDeviceLabels(EDataFlow flow, Label lblName, Label lblCount, string emptyText)
        {
            List<AudioDeviceInfo> devices = AudioCore.GetActiveDevices(flow);
            if (devices.Count == 0)
            {
                lblName.Text = emptyText;
                lblCount.Text = "(0 Geräte)";
                return;
            }

            int idx = 0;
            for (int i = 0; i < devices.Count; i++)
            {
                if (devices[i].IsDefault)
                {
                    idx = i;
                    break;
                }
            }

            lblName.Text = devices[idx].Name;
            lblCount.Text = "(" + (idx + 1) + " / " + devices.Count + ")";
        }

        private void SetStatus(string text)
        {
            _lblStatus.Text = text;
        }

        public void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
            RefreshDevices();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_forceExit && _chkCloseToTray.Checked && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }

            if (IsHandleCreated)
            {
                HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_OUTPUT);
                HotkeyHelper.UnregisterHotKey(Handle, HOTKEY_ID_INPUT);
            }

            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}
