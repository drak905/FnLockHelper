using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("FnLockHelper")]
[assembly: AssemblyDescription("Tien ich Fn Lock phan mem cho laptop COLORFUL L1 (Emdoor EM-336)")]
[assembly: AssemblyProduct("FnLockHelper")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]

namespace FnLockHelper
{
    internal static class AppInfo
    {
        public const string Version = "1.0.0";
    }
    internal static class NativeMethods
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int LLKHF_INJECTED = 0x10;

        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12; // Alt
        public const int VK_ESCAPE = 0x1B;
        public const int VK_P = 0x50;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;

        public const int VK_F4 = 0x73;
        public const int VK_F5 = 0x74;
        public const int VK_F6 = 0x75;
        public const int VK_F7 = 0x76;
        public const int VK_F8 = 0x77;
        public const int VK_F9 = 0x78;
        public const int VK_F10 = 0x79;
        public const int VK_F11 = 0x7A;
        public const int VK_F12 = 0x7B;

        public const ushort VK_VOLUME_MUTE = 0xAD;
        public const ushort VK_VOLUME_DOWN = 0xAE;
        public const ushort VK_VOLUME_UP = 0xAF;
        public const ushort VK_MEDIA_NEXT_TRACK = 0xB0;
        public const ushort VK_MEDIA_PREV_TRACK = 0xB1;
        public const ushort VK_MEDIA_PLAY_PAUSE = 0xB3;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int SW_SHOWNOACTIVATE = 4;

        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        public static bool IsKeyDown(int vk)
        {
            return (GetAsyncKeyState(vk) & 0x8000) != 0;
        }

        public static void SendExtendedKey(ushort vk)
        {
            INPUT[] inputs = new INPUT[2];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = vk;
            inputs[0].U.ki.dwFlags = KEYEVENTF_EXTENDEDKEY;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = vk;
            inputs[1].U.ki.dwFlags = KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void SendWinP()
        {
            INPUT[] inputs = new INPUT[4];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = (ushort)VK_LWIN;
            inputs[0].U.ki.dwFlags = KEYEVENTF_EXTENDEDKEY;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = (ushort)VK_P;
            inputs[1].U.ki.dwFlags = 0;

            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = (ushort)VK_P;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = (ushort)VK_LWIN;
            inputs[3].U.ki.dwFlags = KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
    }

    internal sealed class AppConfig
    {
        public bool FnLockEnabled = true;
        public bool MapF4Mute = true;
        public bool MapF7Project = false;
        public bool MapF10to12Media = false;
        public int BrightnessStep = 5;

        private static string ConfigPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");
            }
        }

        public static AppConfig Load()
        {
            AppConfig cfg = new AppConfig();
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    cfg.Save();
                    return cfg;
                }
                foreach (string rawLine in File.ReadAllLines(ConfigPath))
                {
                    string line = rawLine.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                        continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    bool b;
                    int n;
                    switch (key)
                    {
                        case "FnLockEnabled":
                            if (bool.TryParse(val, out b)) cfg.FnLockEnabled = b;
                            break;
                        case "MapF4Mute":
                            if (bool.TryParse(val, out b)) cfg.MapF4Mute = b;
                            break;
                        case "MapF7Project":
                            if (bool.TryParse(val, out b)) cfg.MapF7Project = b;
                            break;
                        case "MapF10to12Media":
                            if (bool.TryParse(val, out b)) cfg.MapF10to12Media = b;
                            break;
                        case "BrightnessStep":
                            if (int.TryParse(val, out n) && n >= 1 && n <= 25) cfg.BrightnessStep = n;
                            break;
                    }
                }
            }
            catch { }
            return cfg;
        }

        public void Save()
        {
            try
            {
                string[] lines = new string[]
                {
                    "# Cau hinh FnLockHelper v" + AppInfo.Version + " cho COLORFUL L1",
                    "FnLockEnabled=" + FnLockEnabled,
                    "MapF4Mute=" + MapF4Mute,
                    "MapF7Project=" + MapF7Project,
                    "MapF10to12Media=" + MapF10to12Media,
                    "BrightnessStep=" + BrightnessStep
                };
                File.WriteAllLines(ConfigPath, lines);
            }
            catch { }
        }
    }

    internal sealed class OsdForm : Form
    {
        private string _title = "";
        private int _percent = -1;
        private readonly System.Windows.Forms.Timer _hideTimer;

        public OsdForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(28, 28, 30);
            Opacity = 0.90;
            Width = 220;
            Height = 56;

            _hideTimer = new System.Windows.Forms.Timer();
            _hideTimer.Interval = 1100;
            _hideTimer.Tick += (s, e) =>
            {
                _hideTimer.Stop();
                Hide();
            };
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_NOACTIVATE
                            | NativeMethods.WS_EX_TOOLWINDOW
                            | NativeMethods.WS_EX_TOPMOST
                            | NativeMethods.WS_EX_TRANSPARENT;
                return cp;
            }
        }

        public void ShowMessage(string title, int percent)
        {
            if (IsDisposed) return;
            _title = title;
            _percent = percent;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Width = percent >= 0 ? 230 : 210;
            Height = percent >= 0 ? 58 : 44;
            Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Bottom - Height - 48);

            using (GraphicsPath path = CreateRoundedRect(new Rectangle(0, 0, Width, Height), 12))
            {
                Region = new Region(path);
            }

            Invalidate();
            if (!Visible)
            {
                NativeMethods.ShowWindow(Handle, NativeMethods.SW_SHOWNOACTIVATE);
                Visible = true;
            }
            _hideTimer.Stop();
            _hideTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 30, 34)))
            using (Pen border = new Pen(Color.FromArgb(85, 85, 95), 1))
            using (GraphicsPath path = CreateRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            if (_percent >= 0)
            {
                using (Font font = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(_title, font, textBrush, 16, 11);
                    string pct = _percent + "%";
                    SizeF sz = g.MeasureString(pct, font);
                    g.DrawString(pct, font, textBrush, Width - sz.Width - 16, 11);
                }

                Rectangle barBg = new Rectangle(16, 36, Width - 32, 8);
                int fillW = (int)Math.Round(barBg.Width * Math.Max(0, Math.Min(100, _percent)) / 100.0);
                using (SolidBrush track = new SolidBrush(Color.FromArgb(72, 72, 80)))
                using (GraphicsPath trackPath = CreateRoundedRect(barBg, 4))
                {
                    g.FillPath(track, trackPath);
                }
                if (fillW > 0)
                {
                    Rectangle barFill = new Rectangle(barBg.X, barBg.Y, Math.Max(6, fillW), barBg.Height);
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(96, 185, 255)))
                    using (GraphicsPath fillPath = CreateRoundedRect(barFill, 4))
                    {
                        g.FillPath(fill, fillPath);
                    }
                }
            }
            else
            {
                using (Font font = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(_title, font, textBrush, new RectangleF(0, 0, Width, Height), sf);
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class BrightnessWorker : IDisposable
    {
        private readonly object _lock = new object();
        private readonly AutoResetEvent _signal = new AutoResetEvent(false);
        private readonly Thread _thread;
        private readonly Action<int> _onBrightnessChanged;

        private volatile bool _stop = false;
        private int _pendingLevel = -1;
        private int _cachedLevel = -1;
        private DateTime _lastSyncUtc = DateTime.MinValue;
        private ManagementObject _methodObj = null;

        public BrightnessWorker(Action<int> onBrightnessChanged)
        {
            _onBrightnessChanged = onBrightnessChanged;
            _thread = new Thread(Run)
            {
                IsBackground = true,
                Name = "BrightnessWorker"
            };
            _thread.Start();
        }

        public void InvalidateCache()
        {
            lock (_lock)
            {
                if (_methodObj != null)
                {
                    try { _methodObj.Dispose(); } catch { }
                    _methodObj = null;
                }
                _lastSyncUtc = DateTime.MinValue;
            }
        }

        public void AdjustBy(int delta)
        {
            int target;
            lock (_lock)
            {
                if (_cachedLevel < 0 || (DateTime.UtcNow - _lastSyncUtc).TotalMilliseconds > 1500)
                {
                    int actual = ReadBrightnessNoThrow();
                    if (actual >= 0) _cachedLevel = actual;
                    else if (_cachedLevel < 0) _cachedLevel = 50;
                }
                target = Math.Max(0, Math.Min(100, _cachedLevel + delta));
                _cachedLevel = target;
                _lastSyncUtc = DateTime.UtcNow;
                _pendingLevel = target;
            }
            _signal.Set();
            if (_onBrightnessChanged != null)
            {
                _onBrightnessChanged(target);
            }
        }

        private void Run()
        {
            while (!_stop)
            {
                _signal.WaitOne(500);
                if (_stop) break;

                int levelToApply;
                lock (_lock)
                {
                    levelToApply = _pendingLevel;
                    _pendingLevel = -1;
                }
                if (levelToApply >= 0)
                {
                    ApplyBrightnessNoThrow(levelToApply);
                }
            }
        }

        private int ReadBrightnessNoThrow()
        {
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("root\\WMI", "SELECT CurrentBrightness FROM WmiMonitorBrightness"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        using (obj)
                        {
                            return Convert.ToInt32(obj["CurrentBrightness"]);
                        }
                    }
                }
            }
            catch { }
            return -1;
        }

        private void ApplyBrightnessNoThrow(int level)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    ManagementObject mo;
                    lock (_lock)
                    {
                        if (_methodObj == null)
                        {
                            using (ManagementObjectSearcher s = new ManagementObjectSearcher("root\\WMI", "SELECT * FROM WmiMonitorBrightnessMethods"))
                            {
                                foreach (ManagementObject obj in s.Get())
                                {
                                    _methodObj = obj;
                                    break;
                                }
                            }
                        }
                        mo = _methodObj;
                    }
                    if (mo == null) return;
                    mo.InvokeMethod("WmiSetBrightness", new object[] { (uint)1, (byte)level });
                    return;
                }
                catch
                {
                    InvalidateCache();
                }
            }
        }

        public void Dispose()
        {
            _stop = true;
            _signal.Set();
            try { _thread.Join(300); } catch { }
            InvalidateCache();
            _signal.Dispose();
        }
    }

    internal sealed class TrayAppContext : ApplicationContext
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "FnLockHelper";

        private readonly AppConfig _config;
        private readonly OsdForm _osd;
        private readonly BrightnessWorker _brightness;
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _miFnLock;
        private readonly ToolStripMenuItem _miF4;
        private readonly ToolStripMenuItem _miF7;
        private readonly ToolStripMenuItem _miF10;
        private readonly ToolStripMenuItem _miStep5;
        private readonly ToolStripMenuItem _miStep10;
        private readonly ToolStripMenuItem _miStartup;
        private readonly SynchronizationContext _uiCtx;

        private readonly NativeMethods.LowLevelKeyboardProc _hookProc;
        private IntPtr _hookId = IntPtr.Zero;
        private readonly HashSet<int> _suppressedKeys = new HashSet<int>();
        private Icon _iconOn;
        private Icon _iconOff;

        public TrayAppContext()
        {
            _uiCtx = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
            _config = AppConfig.Load();
            _osd = new OsdForm();
            // Force handle creation on UI thread
            IntPtr _ = _osd.Handle;

            _brightness = new BrightnessWorker(level =>
            {
                _uiCtx.Post(__ =>
                {
                    if (!_osd.IsDisposed) _osd.ShowMessage("Độ sáng", level);
                }, null);
            });

            _iconOn = CreateBadgeIcon(Color.FromArgb(0, 120, 212), Color.White, "FN");
            _iconOff = CreateBadgeIcon(Color.FromArgb(95, 95, 102), Color.FromArgb(225, 225, 225), "F5");

            ContextMenuStrip menu = new ContextMenuStrip();

            _miFnLock = new ToolStripMenuItem("Fn Lock (ưu tiên chức năng)")
            {
                CheckOnClick = false
            };
            _miFnLock.Click += (s, e) => ToggleFnLock();
            menu.Items.Add(_miFnLock);

            menu.Items.Add(new ToolStripSeparator());

            _miF4 = new ToolStripMenuItem("F4 → Tắt/Bật tiếng (Mute)");
            _miF4.Click += (s, e) =>
            {
                _config.MapF4Mute = !_config.MapF4Mute;
                _config.Save();
                UpdateMenuState();
            };
            menu.Items.Add(_miF4);

            _miF7 = new ToolStripMenuItem("F7 → Chuyển màn hình (Win+P)");
            _miF7.Click += (s, e) =>
            {
                _config.MapF7Project = !_config.MapF7Project;
                _config.Save();
                UpdateMenuState();
            };
            menu.Items.Add(_miF7);

            _miF10 = new ToolStripMenuItem("F10–F12 → Điều khiển nhạc (Media)");
            _miF10.Click += (s, e) =>
            {
                _config.MapF10to12Media = !_config.MapF10to12Media;
                _config.Save();
                UpdateMenuState();
            };
            menu.Items.Add(_miF10);

            ToolStripMenuItem stepMenu = new ToolStripMenuItem("Bước độ sáng (F8/F9)");
            _miStep5 = new ToolStripMenuItem("5%");
            _miStep5.Click += (s, e) => { _config.BrightnessStep = 5; _config.Save(); UpdateMenuState(); };
            _miStep10 = new ToolStripMenuItem("10%");
            _miStep10.Click += (s, e) => { _config.BrightnessStep = 10; _config.Save(); UpdateMenuState(); };
            stepMenu.DropDownItems.Add(_miStep5);
            stepMenu.DropDownItems.Add(_miStep10);
            menu.Items.Add(stepMenu);

            menu.Items.Add(new ToolStripSeparator());

            _miStartup = new ToolStripMenuItem("Tự chạy cùng Windows");
            _miStartup.Click += (s, e) =>
            {
                SetRunAtStartup(!IsRunAtStartupEnabled());
                UpdateMenuState();
            };
            menu.Items.Add(_miStartup);

            ToolStripMenuItem miInfo = new ToolStripMenuItem("Bật/tắt nhanh: Ctrl + Alt + Esc")
            {
                Enabled = false
            };
            menu.Items.Add(miInfo);

            ToolStripMenuItem miVer = new ToolStripMenuItem("Phiên bản: v" + AppInfo.Version)
            {
                Enabled = false
            };
            menu.Items.Add(miVer);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem miExit = new ToolStripMenuItem("Thoát");
            miExit.Click += (s, e) => ExitThread();
            menu.Items.Add(miExit);

            _trayIcon = new NotifyIcon
            {
                ContextMenuStrip = menu,
                Visible = true
            };
            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ToggleFnLock();
                }
            };

            // Enable auto-startup on very first launch (if not yet registered)
            if (!IsRunAtStartupEnabled() && !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".no_autostart")))
            {
                SetRunAtStartup(true);
            }

            UpdateMenuState();

            _hookProc = HookCallback;
            InstallHook();
            SystemEvents.PowerModeChanged += OnPowerModeChanged;

            _osd.ShowMessage(_config.FnLockEnabled ? "Fn Lock: BẬT" : "Fn Lock: TẮT", -1);
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Resume)
            {
                _brightness.InvalidateCache();
                _uiCtx.Post(__ =>
                {
                    UninstallHook();
                    InstallHook();
                }, null);
            }
        }

        private void InstallHook()
        {
            if (_hookId != IntPtr.Zero) return;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                _hookId = NativeMethods.SetWindowsHookEx(
                    NativeMethods.WH_KEYBOARD_LL,
                    _hookProc,
                    NativeMethods.GetModuleHandle(curModule.ModuleName),
                    0);
            }
        }

        private void UninstallHook()
        {
            if (_hookId != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
        }

        private void ToggleFnLock()
        {
            _config.FnLockEnabled = !_config.FnLockEnabled;
            _config.Save();
            _suppressedKeys.Clear();
            UpdateMenuState();
            _osd.ShowMessage(_config.FnLockEnabled ? "Fn Lock: BẬT" : "Fn Lock: TẮT", -1);
        }

        private void UpdateMenuState()
        {
            _miFnLock.Checked = _config.FnLockEnabled;
            _miF4.Checked = _config.MapF4Mute;
            _miF7.Checked = _config.MapF7Project;
            _miF10.Checked = _config.MapF10to12Media;
            _miStep5.Checked = _config.BrightnessStep == 5;
            _miStep10.Checked = _config.BrightnessStep == 10;
            _miStartup.Checked = IsRunAtStartupEnabled();

            _trayIcon.Icon = _config.FnLockEnabled ? _iconOn : _iconOff;
            string tip = _config.FnLockEnabled
                ? "FnLockHelper v" + AppInfo.Version + " - BẬT"
                : "FnLockHelper v" + AppInfo.Version + " - TẮT";
            _trayIcon.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
        }

        private static bool IsRunAtStartupEnabled()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (rk == null) return false;
                    object val = rk.GetValue(RunValueName);
                    return val != null && val.ToString().IndexOf(Application.ExecutablePath, StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        private static void SetRunAtStartup(bool enable)
        {
            try
            {
                string marker = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".no_autostart");
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (rk == null) return;
                    if (enable)
                    {
                        rk.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                        if (File.Exists(marker)) File.Delete(marker);
                    }
                    else
                    {
                        rk.DeleteValue(RunValueName, false);
                        File.WriteAllText(marker, "");
                    }
                }
            }
            catch { }
        }

        private static Icon CreateBadgeIcon(Color bg, Color fg, string label)
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                using (GraphicsPath path = new GraphicsPath())
                {
                    int d = 10;
                    Rectangle r = new Rectangle(1, 1, 29, 29);
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    using (SolidBrush br = new SolidBrush(bg))
                    {
                        g.FillPath(br, path);
                    }
                }

                using (Font f = new Font("Segoe UI", 11.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush br = new SolidBrush(fg))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(label, f, br, new RectangleF(0, 1, 32, 31), sf);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    return (Icon)Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                bool isKeyDown = (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN);
                bool isKeyUp = (msg == NativeMethods.WM_KEYUP || msg == NativeMethods.WM_SYSKEYUP);

                if (isKeyDown || isKeyUp)
                {
                    NativeMethods.KBDLLHOOKSTRUCT info = (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));
                    if ((info.flags & NativeMethods.LLKHF_INJECTED) == 0)
                    {
                        int vk = (int)info.vkCode;

                        if (isKeyUp && _suppressedKeys.Remove(vk))
                        {
                            return (IntPtr)1;
                        }

                        bool ctrl = NativeMethods.IsKeyDown(NativeMethods.VK_CONTROL);
                        bool alt = NativeMethods.IsKeyDown(NativeMethods.VK_MENU);
                        bool shift = NativeMethods.IsKeyDown(NativeMethods.VK_SHIFT);
                        bool win = NativeMethods.IsKeyDown(NativeMethods.VK_LWIN) || NativeMethods.IsKeyDown(NativeMethods.VK_RWIN);

                        // Ctrl + Alt + Esc toggles Fn Lock ON/OFF (ignore key repeat)
                        if (vk == NativeMethods.VK_ESCAPE && ctrl && alt && !shift && !win)
                        {
                            if (isKeyDown && !_suppressedKeys.Contains(vk))
                            {
                                _suppressedKeys.Add(vk);
                                _uiCtx.Post(__ => ToggleFnLock(), null);
                            }
                            return (IntPtr)1;
                        }

                        // Only remap plain F-keys (no Ctrl/Alt/Shift/Win held)
                        if (_config.FnLockEnabled && !ctrl && !alt && !shift && !win)
                        {
                            if (isKeyDown && HandleFnKey(vk))
                            {
                                _suppressedKeys.Add(vk);
                                return (IntPtr)1;
                            }
                        }
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private bool HandleFnKey(int vk)
        {
            switch (vk)
            {
                case NativeMethods.VK_F4:
                    if (!_config.MapF4Mute) return false;
                    NativeMethods.SendExtendedKey(NativeMethods.VK_VOLUME_MUTE);
                    return true;
                case NativeMethods.VK_F5:
                    NativeMethods.SendExtendedKey(NativeMethods.VK_VOLUME_DOWN);
                    return true;
                case NativeMethods.VK_F6:
                    NativeMethods.SendExtendedKey(NativeMethods.VK_VOLUME_UP);
                    return true;
                case NativeMethods.VK_F7:
                    if (!_config.MapF7Project) return false;
                    NativeMethods.SendWinP();
                    return true;
                case NativeMethods.VK_F8:
                    _brightness.AdjustBy(-_config.BrightnessStep);
                    return true;
                case NativeMethods.VK_F9:
                    _brightness.AdjustBy(_config.BrightnessStep);
                    return true;
                case NativeMethods.VK_F10:
                    if (!_config.MapF10to12Media) return false;
                    NativeMethods.SendExtendedKey(NativeMethods.VK_MEDIA_PREV_TRACK);
                    return true;
                case NativeMethods.VK_F11:
                    if (!_config.MapF10to12Media) return false;
                    NativeMethods.SendExtendedKey(NativeMethods.VK_MEDIA_PLAY_PAUSE);
                    return true;
                case NativeMethods.VK_F12:
                    if (!_config.MapF10to12Media) return false;
                    NativeMethods.SendExtendedKey(NativeMethods.VK_MEDIA_NEXT_TRACK);
                    return true;
                default:
                    return false;
            }
        }

        protected override void ExitThreadCore()
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            UninstallHook();
            _brightness.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            if (_iconOn != null) _iconOn.Dispose();
            if (_iconOff != null) _iconOff.Dispose();
            _osd.Dispose();
            base.ExitThreadCore();
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\ColorfulL1FnLockHelper_Mutex", out createdNew))
            {
                if (!createdNew) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayAppContext());
            }
        }
    }
}
