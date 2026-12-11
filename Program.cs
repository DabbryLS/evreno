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
            var ctrl = new ControlPanel();
            app.Run(ctrl);
        }
    }

    public class ControlPanel : Window {
        private OverlayWindow _overlay;
        public ControlPanel() {
            Title = "Stream Companion - KONTROL PANELI"; Width = 400; Height = 300;
            WindowStyle = WindowStyle.SingleBorderWindow;
            Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));

            var stack = new StackPanel { Margin = new Thickness(20), VerticalAlignment = VerticalAlignment.Center };

            var title = new TextBlock { 
                Text = "OYUN YAYIN YONETICISI", 
                Foreground = Brushes.Cyan, 
                FontSize = 20, 
                HorizontalAlignment = HorizontalAlignment.Center, 
                Margin = new Thickness(0,0,0,20),
                FontWeight = FontWeights.Bold 
            };

            var btnStart = new Button { Content = "OVERLAY'I AC", Width = 200, Height = 40, Margin = new Thickness(0,0,0,10) };
            var btnStop = new Button { Content = "OVERLAY'I KAPAT", Width = 200, Height = 40, Margin = new Thickness(0,0,0,10) };
            var btnExit = new Button { Content = "PROGRAMI TAMAMEN KAPAT", Width = 200, Height = 40, Foreground = Brushes.Red };

            btnStart.Click += (s, e) => {
                if (_overlay == null || _overlay.IsClosed) {
                    _overlay = new OverlayWindow();
                    _overlay.Show();
                }
            };

            btnStop.Click += (s, e) => {
                if (_overlay != null) _overlay.Close();
            };

            btnExit.Click += (s, e) => {
                if (_overlay != null) _overlay.Close();
                Application.Current.Shutdown();
            };

            stack.Children.Add(title);
            stack.Children.Add(btnStart);
            stack.Children.Add(btnStop);
            stack.Children.Add(btnExit);
            Content = stack;
        }
    }

    public class OverlayWindow : Window {
        public OverlayWindow() {
            Title = "GHOST LAYER"; Width = 800; Height = 450;
            WindowStyle = WindowStyle.None; AllowsTransparency = true;
            Background = Brushes.Transparent; Topmost = true;
            ShowInTaskbar = false;

            var canvas = new Canvas();
            Content = canvas;

            Loaded += (s, e) => {
                var hwnd = new WindowInteropHelper(this).Handle;
                NativeWindow.SetClickThrough(hwnd);
                var txt = new TextBlock { 
                    Text = "SISTEM SUAN CALISIYOR!", 
                    Foreground = Brushes.Lime, 
                    FontSize = 30, 
                    FontWeight = FontWeights.Bold,
                    Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 10, ShadowDepth = 0 }
                };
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