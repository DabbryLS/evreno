using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace StreamOverlay {
    public class Program {
        [STAThread]
        public static void Main() {
            var app = new Application();
            var win = new OverlayWindow();
            app.Run(win);
        }
    }

    public class OverlayWindow : Window {
        public OverlayWindow() {
            Title = "STREAM COMPANION"; Width = 800; Height = 450;
            WindowStyle = WindowStyle.None; AllowsTransparency = true;
            Background = Brushes.Transparent; Topmost = true;
            ShowInTaskbar = false;

            var canvas = new Canvas();
            Content = canvas;

            Loaded += (s, e) => {
                var hwnd = new WindowInteropHelper(this).Handle;
                NativeWindow.SetClickThrough(hwnd);
                var txt = new TextBlock { Text = "SISTEM AKTIF! DISERILER GELIYOR...", Foreground = Brushes.Lime, FontSize = 30, FontWeight = FontWeights.Bold };
                canvas.Children.Add(txt);
            };
        }
    }

    internal static class NativeWindow {
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        public static void SetClickThrough(IntPtr hwnd) {
            SetWindowLong(hwnd, -20, GetWindowLong(hwnd, -20) | 0x20 | 0x80000);
        }
    }
}