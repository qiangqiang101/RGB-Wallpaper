using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace Wallpaper_UI;

public partial class MainWindow : Window
{
    public RGBClient? rgbClient = null;
    public Thread? rgbThread = null;

    private string? connectString = null;
    private bool drawErrorStringOnScreen = true;
    private DispatcherTimer tmConfig;
    private DispatcherTimer tmCheckRGBSoftware;
    private DispatcherTimer tmUpdate;

    private string? _currentLoadedImage = null;
    private IImage? _cachedImage = null;
    private bool _portResolved = false;
#if WINDOWS
    private DispatcherTimer? _startupTimer = null;
    private int _startupTicksCount = 0;
    private RECT _lastStartupRect;
    private int _stableStartupTicks = 0;
    private int _pendingDisplayTicks = 0;
#endif

#if WINDOWS
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);

    [DllImport("user32.dll")]
    private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    private const uint MONITOR_DEFAULTTONEAREST = 2;
    private const uint MONITORINFOF_PRIMARY = 1;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr GetParent(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string? lpszClass, string? lpszWindow);

    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

    [DllImport("user32.dll")]
    private static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetProp(IntPtr hWnd, string lpString);

    [DllImport("ole32.dll")]
    private static extern int RevokeDragDrop(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

    private const int SW_SHOWNA = 8;

    private const uint GW_HWNDNEXT = 2;
    private const uint GA_PARENT = 1;
    private const int GWL_STYLE = -16;
    private const int GWL_EXSTYLE = -20;
    private const int WS_POPUP = unchecked((int)0x80000000);
    private const int WS_CHILD = 0x40000000;
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_NOACTIVATE = 0x08000000;
    private const int WS_EX_TOOLWINDOW = 0x00000080;

    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOACTIVATE = 0x0010;

    /// <summary>True if <paramref name="hwnd"/> is a sibling below <paramref name="above"/> in Z-order.</summary>
    private static bool IsBehind(IntPtr hwnd, IntPtr above)
    {
        for (IntPtr h = GetWindow(above, GW_HWNDNEXT); h != IntPtr.Zero; h = GetWindow(h, GW_HWNDNEXT))
        {
            if (h == hwnd) return true;
        }
        return false;
    }

    private static void AlignZOrder(IntPtr hwnd, IntPtr parent)
    {
        // 1. Check if SHELLDLL_DefView is a child of the same parent (sibling layout)
        IntPtr shellDlg = FindWindowEx(parent, IntPtr.Zero, "SHELLDLL_DefView", null);
        if (shellDlg != IntPtr.Zero)
        {
            // Sibling layout: place our window behind the desktop icons container.
            // Only touch the Z-order when it is actually wrong: this runs on a timer, and calling
            // SetWindowPos inside Explorer's window tree while an icon is being dragged breaks the drag.
            if (!IsBehind(hwnd, shellDlg))
            {
                SetWindowPos(hwnd, shellDlg, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE);
            }
            return;
        }

        // 2. Multi-parent layout (e.g. Windows 11 24H2): find the top-level window containing SHELLDLL_DefView
        IntPtr shellViewParent = IntPtr.Zero;
        EnumWindows((tophandle, topparamhandle) =>
        {
            IntPtr p = FindWindowEx(tophandle, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (p != IntPtr.Zero)
            {
                shellViewParent = tophandle;
                return false; // Stop enumeration
            }
            return true;
        }, IntPtr.Zero);

        // Only reorder the host when it is itself a top-level window (classic WorkerW layout).
        // If the host is a child window (e.g. Wallpaper Engine's container inside Progman/WorkerW),
        // shellViewParent is not its sibling and SetWindowPos would shuffle the host's window into
        // an arbitrary position, which can hide the wallpaper.
        if (shellViewParent != IntPtr.Zero && parent != shellViewParent &&
            GetAncestor(parent, GA_PARENT) == GetDesktopWindow() &&
            !IsBehind(parent, shellViewParent))
        {
            // Place our parent window immediately behind the icons' parent window in top-level Z-order
            SetWindowPos(parent, shellViewParent, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE);
        }
    }

    private const uint WM_MOUSEFIRST = 0x0200;
    private const uint WM_MOUSELAST = 0x020E;
    private const uint WM_POINTERFIRST = 0x0241; // WM_POINTERUPDATE
    private const uint WM_POINTERLAST = 0x0257;

    private static IntPtr SwallowMouseInput(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if ((msg >= WM_MOUSEFIRST && msg <= WM_MOUSELAST) || (msg >= WM_POINTERFIRST && msg <= WM_POINTERLAST))
        {
            handled = true;
        }
        return IntPtr.Zero;
    }

    /// <summary>
    /// Called once the host (Lively / Wallpaper Engine) has parented our window into the desktop.
    /// </summary>
    private static void ConfigureAsDesktopChild(IntPtr hwnd, IntPtr parent)
    {
        // WS_CHILD and WS_POPUP are mutually exclusive; a window with both behaves unpredictably.
        int style = GetWindowLong(hwnd, GWL_STYLE);
        int newStyle = (style | WS_CHILD) & ~WS_POPUP;
        if (newStyle != style)
        {
            SetWindowLong(hwnd, GWL_STYLE, newStyle);
        }

        // Applied only after embedding so hosts can still discover us as a normal app window at startup.
        // On 24H2 hosts add WS_EX_LAYERED, and LAYERED + TRANSPARENT makes the window ignore mouse hit-testing.
        int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
        int newExStyle = exStyle | WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
        if (newExStyle != exStyle)
        {
            SetWindowLong(hwnd, GWL_EXSTYLE, newExStyle);
        }

        // Avalonia registers an OLE drop target on every window. On 24H2 our window sits directly under
        // the transparent SHELLDLL_DefView inside Progman, so dragging desktop icons over empty space
        // resolves to our (refusing) drop target instead of Explorer's one on Progman. Revoke it so the
        // lookup walks up to Progman.
        if (GetProp(hwnd, "OleDropTargetInterface") != IntPtr.Zero)
        {
            RevokeDragDrop(hwnd);
        }

        // Align the window Z-order so it is placed behind the desktop icons but in front of Windows wallpaper
        AlignZOrder(hwnd, parent);

        // Wallpaper Engine reparents *every* top-level window of our process (Avalonia helper windows,
        // the .NET SystemEvents window, ...) into its WPEAppIntermediateWorker and sometimes leaves our
        // main window hidden, so the wallpaper stays black on that display. Make sure it is visible.
        if (!IsWindowVisible(hwnd) && GetClassName(parent) == "WPEAppIntermediateWorker")
        {
            ShowWindow(hwnd, SW_SHOWNA);
        }
    }

    private static string GetClassName(IntPtr hwnd)
    {
        var sb = new System.Text.StringBuilder(256);
        return GetClassName(hwnd, sb, sb.Capacity) > 0 ? sb.ToString() : string.Empty;
    }
#endif

    public MainWindow()
    {
        InitializeComponent();

#if DEBUG
        WindowDecorations = global::Avalonia.Controls.WindowDecorations.BorderOnly;
#endif

        tmConfig = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5), IsEnabled = true };
        tmConfig.Tick += tmConfig_Tick;

        tmCheckRGBSoftware = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10), IsEnabled = false };
        tmCheckRGBSoftware.Tick += tmCheckRGBSoftware_Tick;

        tmUpdate = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1), IsEnabled = true };
        tmUpdate.Tick += tmUpdate_Tick;

        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private void MainWindow_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            Utils.LoadConfiguration();
            UpdateVisuals();

#if WINDOWS
            // Lively forwards desktop mouse input (WM_LBUTTONDOWN/WM_MOUSEMOVE/...) to "app" wallpapers.
            // Avalonia reacts to a button-down by taking mouse capture. Once embedded in the desktop our
            // thread's input state is attached to Explorer's, so that capture steals it from Explorer and
            // desktop icon drags get cancelled (very visible on 24H2). The wallpaper never needs mouse input.
            Win32Properties.AddWndProcHookCallback(this, SwallowMouseInput);

            // Start a fast startup timer to check for Lively's parenting immediately
            _startupTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50),
                IsEnabled = true
            };
            _startupTimer.Tick += tmStartupCheck_Tick;
            _startupTimer.Start();
#endif

            if (Utils.FixedPort is int fixedPort)
            {
                // Legacy per-display release (or Linux): config.json pins the port.
                StartListeningOn(fixedPort, 0);
            }
#if !WINDOWS
            else
            {
                StartListeningOn(Utils.BasePort, 1);
            }
#endif
            // Otherwise (Windows) the port depends on which display the host puts us on;
            // tmStartupCheck_Tick picks it once the window has been embedded and positioned.
        }
        catch (Exception ex)
        {
            Logger.Log($"{ex.Message} {ex.StackTrace}");
        }
    }

    /// <summary>
    /// Loads the settings for <paramref name="port"/> and starts listening on it. Called again when an
    /// auto-port instance ends up on a different display, in which case the old listener is replaced.
    /// </summary>
    private void StartListeningOn(int port, int displayNumber)
    {
        if (_portResolved && port == Utils.Port)
        {
            return;
        }

        if (_portResolved)
        {
            tmCheckRGBSoftware.Stop();
            if (rgbClient != null)
            {
                rgbClient.SettingsChanged -= rgbClient_SettingsChanged;
                rgbClient.StopListening();
                rgbThread?.Join(500);
            }
            rgbClient = null;
            rgbThread = null;
            ledCanvas.Client = null;
            Utils.MySave = new UserSave();
        }

        _portResolved = true;
        Utils.SetPort(port, displayNumber);
        Utils.LoadUserSave();
        UpdateVisuals();

        connectString = null;
        Connect();
        UpdateStatusText();
        UpdatePortOverlay();
    }

    public void Connect()
    {
        bool shouldConnect = Utils.IsProcessRunning("SignalRgb") || 
                             Utils.IsProcessRunning("OpenRGB") ||
                             !RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        if (shouldConnect)
        {
            try
            {
                if (rgbClient == null)
                {
                    rgbClient = new RGBClient(Utils.MySave, Utils.Port);
                    rgbClient.SettingsChanged += rgbClient_SettingsChanged;
                }

                tmCheckRGBSoftware.Stop();

                // Stop previous listening thread if running
                if (rgbThread != null && rgbThread.IsAlive)
                {
                    rgbClient.StopListening();
                    rgbThread.Join(500);
                }

                rgbThread = new Thread(rgbClient.StartListening)
                {
                    IsBackground = true
                };
                rgbThread.Start();

                connectString = null;
                UpdateStatusText();
                ledCanvas.Client = rgbClient;
            }
            catch (Exception ex)
            {
                Logger.Log($"{ex.Message} {ex.StackTrace}");
                connectString += $"{Environment.NewLine}[{DateTime.Now:hh:mm:ss tt}] Connection attempt failed, Local SignalRGB/OpenRGB server unavailable.";
                UpdateStatusText();
                tmCheckRGBSoftware.Start();
            }
        }
        else
        {
            connectString += $"{Environment.NewLine}[{DateTime.Now:hh:mm:ss tt}] Connection attempt failed, SignalRGB/OpenRGB isn't running.";
            UpdateStatusText();
            tmCheckRGBSoftware.Start();
        }
    }

    private void tmUpdate_Tick(object? sender, EventArgs e)
    {
        txtFPS.IsVisible = Utils.ShowFps != 0;
        if (Utils.ShowFps != 0)
        {
            txtFPS.Text = ledCanvas.CurrentFps;
        }

        UpdateStatusText();
        UpdatePortOverlay();

#if WINDOWS
        // Check if Lively has parented our window, and if so, dynamically configure it as a Z-ordered desktop child
        var hwnd = this.TryGetPlatformHandle()?.Handle;
        if (hwnd.HasValue && hwnd.Value != IntPtr.Zero)
        {
            IntPtr parent = GetParent(hwnd.Value);
            if (parent != IntPtr.Zero)
            {
                ConfigureAsDesktopChild(hwnd.Value, parent);
            }

            // Auto-port: follow the window if the host moves it to another display (or displays change).
            // Require two consecutive readings so a transient move doesn't restart the listener.
            if (_portResolved && Utils.FixedPort == null && _startupTimer == null)
            {
                int display = GetDisplayNumber(hwnd.Value);
                _pendingDisplayTicks = display != Utils.DisplayNumber ? _pendingDisplayTicks + 1 : 0;
                if (_pendingDisplayTicks >= 2)
                {
                    _pendingDisplayTicks = 0;
                    StartListeningOn(Utils.BasePort + display - 1, display);
                }
            }
        }
#endif
    }

#if WINDOWS
    private void tmStartupCheck_Tick(object? sender, EventArgs e)
    {
        _startupTicksCount++;

        var hwnd = this.TryGetPlatformHandle()?.Handle;
        if (hwnd.HasValue && hwnd.Value != IntPtr.Zero)
        {
            IntPtr parent = GetParent(hwnd.Value);
            if (parent != IntPtr.Zero)
            {
                ConfigureAsDesktopChild(hwnd.Value, parent);

                if (!_portResolved)
                {
                    // Hosts reparent first and position/resize the window afterwards (or the other way
                    // round), so wait until the window has stayed put for ~500 ms before reading its display.
                    GetWindowRect(hwnd.Value, out RECT rect);
                    if (rect.Equals(_lastStartupRect))
                    {
                        _stableStartupTicks++;
                    }
                    else
                    {
                        _stableStartupTicks = 0;
                        _lastStartupRect = rect;
                    }

                    if (_stableStartupTicks < 10 && _startupTicksCount <= 200)
                    {
                        return;
                    }

                    StartAutoPort(hwnd.Value);
                }

                // Stop and clean up the startup timer
                _startupTimer?.Stop();
                _startupTimer = null;
                return;
            }
        }

        // Timeout after 10 seconds (200 ticks of 50ms) if no parent is found (e.g. debug mode)
        if (_startupTicksCount > 200)
        {
            if (!_portResolved)
            {
                StartAutoPort(hwnd ?? IntPtr.Zero);
            }

            _startupTimer?.Stop();
            _startupTimer = null;
        }
    }

    private void StartAutoPort(IntPtr hwnd)
    {
        int display = hwnd != IntPtr.Zero ? GetDisplayNumber(hwnd) : 1;
        StartListeningOn(Utils.BasePort + display - 1, display);
    }

    /// <summary>
    /// 1-based number of the display the window is on: the primary display is 1, the others follow
    /// left to right (then top to bottom). Display N listens on BasePort + N - 1. A window spanning
    /// several displays gets the lowest number among them.
    /// </summary>
    private static int GetDisplayNumber(IntPtr hwnd)
    {
        IntPtr target = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);

        var monitors = new System.Collections.Generic.List<(IntPtr Handle, RECT Bounds, bool Primary)>();
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMonitor, IntPtr hdc, ref RECT rc, IntPtr data) =>
        {
            var info = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (GetMonitorInfo(hMonitor, ref info))
            {
                monitors.Add((hMonitor, info.rcMonitor, (info.dwFlags & MONITORINFOF_PRIMARY) != 0));
            }
            return true;
        }, IntPtr.Zero);

        monitors.Sort((a, b) =>
        {
            if (a.Primary != b.Primary) return a.Primary ? -1 : 1;
            int byX = a.Bounds.Left.CompareTo(b.Bounds.Left);
            return byX != 0 ? byX : a.Bounds.Top.CompareTo(b.Bounds.Top);
        });

        // A window spanning several displays (e.g. a Wallpaper Engine monitor group) uses the first display
        // it covers at least half of, so the number is predictable instead of Windows' tie-break.
        if (GetWindowRect(hwnd, out RECT w))
        {
            for (int i = 0; i < monitors.Count; i++)
            {
                RECT m = monitors[i].Bounds;
                long overlapW = Math.Max(0, Math.Min(w.Right, m.Right) - Math.Max(w.Left, m.Left));
                long overlapH = Math.Max(0, Math.Min(w.Bottom, m.Bottom) - Math.Max(w.Top, m.Top));
                long area = (long)(m.Right - m.Left) * (m.Bottom - m.Top);
                if (area > 0 && overlapW * overlapH * 2 >= area)
                {
                    return i + 1;
                }
            }
        }

        int index = monitors.FindIndex(m => m.Handle == target);
        return index >= 0 ? index + 1 : 1;
    }
#endif

    private void MainWindow_Closing(object? sender, WindowClosingEventArgs e)
    {
        if (rgbClient != null && rgbClient.IsListening)
        {
            rgbClient.StopListening();
            rgbThread = null;
        }
    }

    private void tmCheckRGBSoftware_Tick(object? sender, EventArgs e)
    {
        connectString += $"{Environment.NewLine}[{DateTime.Now:hh:mm:ss tt}] Attempting to connect to local SignalRGB/OpenRGB server.";
        UpdateStatusText();
        Connect();
    }

    private void UpdateVisuals()
    {
        try
        {
            Background = Utils.SetBrushColor(Utils.BackgroundColor);
            ledCanvas.SetBlurIntensity(Utils.BlurIntensity);
            DiffuserImage.Stretch = Utils.Stretch;

            if (Utils.BackgroundImage != _currentLoadedImage)
            {
                _currentLoadedImage = Utils.BackgroundImage;
                if (Utils.IsNoCoverImage(_currentLoadedImage))
                {
                    _cachedImage = null;
                    DiffuserImage.Source = null;
                }
                else
                {
                    string imgPath = _currentLoadedImage;
                    System.Threading.Tasks.Task.Run(() =>
                    {
                        var bmp = Utils.TryParseCoverImage(imgPath);
                        Dispatcher.UIThread.Post(() =>
                        {
                            if (Utils.BackgroundImage == imgPath)
                            {
                                _cachedImage = bmp;
                                DiffuserImage.Source = _cachedImage;
                            }
                        });
                    });
                }
            }
            else
            {
                DiffuserImage.Source = _cachedImage;
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"{ex.Message} {ex.StackTrace}");
        }
    }

    private void tmConfig_Tick(object? sender, EventArgs e)
    {
        UpdateVisuals();
    }

    private void rgbClient_SettingsChanged(object? sender, RGBSettingsChangedEventArgs e)
    {
        Utils.UpdateSRGBConfigValues(e);

        var s = Utils.MySave;
        s.MatrixSizeType = e.MatrixSizeType;
        s.MatrixSizeTier = e.MatrixSizeTier;
        s.ShutdownEffect = e.ShutdownEffect;
        s.ShowFps = e.ShowFps;
        s.BlurIntensity = e.BlurIntensity;
        s.LedShape = e.LEDShape;
        s.RoundedRectangleCornerRadius = e.RoundedRectangleCornerRadius;
        s.LedPadding = e.LEDPadding;
        s.FPS = e.FPS;
        s.CoverImageStretch = e.CoverImageStretch;
        s.BackgroundColor = e.BackgroundColor;
        s.CpuUsagePauseValue = e.CPUUsagePauseValue;
        s.CoverImage = e.CoverImage;
        s.ShutdownColor = e.ShutdownColor;

        Utils.MySave.Save(Utils.SaveFile);

        Dispatcher.UIThread.Post(() =>
        {
            ledCanvas.Client = rgbClient;
            UpdateVisuals();
        });
    }

    private void UpdateStatusText()
    {
        if (!drawErrorStringOnScreen)
        {
            return;
        }

        string text = (connectString ?? string.Empty).TrimStart('\r', '\n');
        txtConnectStatus.Text = text.Length > 0 ? text : null;
    }

    private static readonly TimeSpan NoDataTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// While no RGB data arrives (nothing received yet, or nothing for a few seconds), show this
    /// display's port in the middle of the screen so users know what to enter in the
    /// SignalRGB/OpenRGB plugin.
    /// </summary>
    private void UpdatePortOverlay()
    {
        bool noData = rgbClient == null || !rgbClient.HasReceivedData ||
                      DateTime.Now - rgbClient.LastPacketTime > NoDataTimeout;
        bool show = _portResolved && noData;

        if (show)
        {
            txtOverlayPort.Text = $"Port {Utils.Port}";
            string status = rgbClient?.ListenError ?? "waiting for RGB data";
            txtOverlayInfo.Text = Utils.DisplayNumber > 0
                ? $"Display {Utils.DisplayNumber} · {status}"
                : char.ToUpper(status[0]) + status[1..];
        }
        portOverlay.IsVisible = show;
    }
}