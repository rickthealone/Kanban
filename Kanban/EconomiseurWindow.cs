using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Kanban
{
    internal sealed class EconomiseurWindow : Window
    {
        private readonly string[] files;
        private readonly Image image;
        private readonly DispatcherTimer timer;
        private int index;
        private Point? mousePosition;

        public event EventHandler<Exception>? Failed;

        public EconomiseurWindow(string directory)
        {
            files = Directory.GetFiles(directory)
                .Where(path => string.Equals(Path.GetExtension(path), ".jpg", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".jpeg", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            if (files.Length == 0)
                throw new InvalidOperationException($"Aucune image JPG ou PNG dans le répertoire : {directory}");

            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            Background = Brushes.Black;
            ShowInTaskbar = false;
            Topmost = true;
            image = new Image { Stretch = Stretch.Uniform };
            var surface = new Grid { Background = Brushes.Black };
            surface.Children.Add(image);
            Content = surface;
            ShowImage();

            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(20) };
            timer.Tick += NextImage;
            Loaded += (_, _) =>
            {
                try
                {
                    CoverOwnerMonitor();
                    Keyboard.Focus(this);
                    mousePosition = Mouse.GetPosition(this);
                    timer.Start();
                }
                catch (Win32Exception ex)
                {
                    Close();
                    Failed?.Invoke(this, ex);
                }
            };
            Closed += (_, _) => timer.Stop();
            PreviewMouseMove += OnMouseMove;
            AddHandler(Mouse.PreviewMouseDownEvent, new MouseButtonEventHandler(OnMouseButton), true);
            AddHandler(Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(OnMouseButton), true);
            PreviewMouseWheel += (_, _) => Close();
            AddHandler(Keyboard.PreviewKeyDownEvent, new KeyEventHandler(OnKeyDown), true);
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            Close();
        }

        private void OnMouseButton(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Close();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Point position = e.GetPosition(this);
            if (mousePosition.HasValue && position != mousePosition.Value)
                Close();
            else
                mousePosition = position;
        }

        private void NextImage(object? sender, EventArgs e)
        {
            index = (index + 1) % files.Length;
            try
            {
                ShowImage();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException
                or InvalidOperationException or ArgumentException or FileFormatException or COMException)
            {
                timer.Stop();
                Close();
                Failed?.Invoke(this, ex);
            }
        }

        private void ShowImage()
        {
            using var stream = File.OpenRead(files[index]);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            image.Source = bitmap;
        }

        private void CoverOwnerMonitor()
        {
            IntPtr ownerHandle = new WindowInteropHelper(Owner).Handle;
            IntPtr monitor = MonitorFromWindow(ownerHandle, 2);
            var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
            if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info))
                throw new Win32Exception(Marshal.GetLastWin32Error());

            var bounds = info.Monitor;
            if (!SetWindowPos(new WindowInteropHelper(this).Handle, IntPtr.Zero, bounds.Left, bounds.Top,
                bounds.Right - bounds.Left, bounds.Bottom - bounds.Top, 0x0014))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RectNative
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int Size;
            public RectNative Monitor;
            public RectNative Work;
            public uint Flags;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
    }
}
