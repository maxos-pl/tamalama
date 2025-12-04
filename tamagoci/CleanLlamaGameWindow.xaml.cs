using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace tamagoci
{
    public partial class CleanLlamaGameWindow : Window
    {
        private Random _rnd = new Random();
        private List<Ellipse> _spots = new List<Ellipse>();
        private int _spotsToClean = 8;
        private Action<int> _onGameEnd;

        // Pack URIs for images; if not present, existing XAML Source will be used
        private readonly string _dirtyPack = "pack://application:,,,/Images/llama_dirty.png";
        private readonly string _cleanablePack = "pack://application:,,,/Images/llama_cleanable.png";
        private readonly string _cleanedPack = "pack://application:,,,/Images/llama_clean.png";

        public CleanLlamaGameWindow(Action<int> onGameEnd)
        {
            InitializeComponent();
            _onGameEnd = onGameEnd;
            Loaded += CleanLlamaGameWindow_Loaded;
        }

        private void CleanLlamaGameWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Try to load a cleaner/alternate llama image if available
            TrySetImageSource(LlamaImage, _cleanablePack, fallback: _dirtyPack);

            // Center the llama image in the canvas
            LlamaImage.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double canvasWidth = Math.Max(0, GameCanvas.ActualWidth);
            double canvasHeight = Math.Max(0, GameCanvas.ActualHeight);
            double left = Math.Max(0, (canvasWidth - LlamaImage.Width) / 2);
            double top = Math.Max(0, (canvasHeight - LlamaImage.Height) / 2);
            Canvas.SetLeft(LlamaImage, left);
            Canvas.SetTop(LlamaImage, top);

            CreateSpots();
        }

        private void TrySetImageSource(Image img, string packUriString, string fallback = null)
        {
            try
            {
                var uri = new Uri(packUriString, UriKind.Absolute);
                img.Source = new BitmapImage(uri);
                return;
            }
            catch { }

            if (!string.IsNullOrEmpty(fallback))
            {
                try
                {
                    var uri2 = new Uri(fallback, UriKind.Absolute);
                    img.Source = new BitmapImage(uri2);
                }
                catch { }
            }
        }

        private void CreateSpots()
        {
            GameCanvas.Children.Clear();
            GameCanvas.Children.Add(LlamaImage);
            _spots.Clear();
            double imgLeft = Canvas.GetLeft(LlamaImage);
            double imgTop = Canvas.GetTop(LlamaImage);
            for (int i = 0; i < _spotsToClean; i++)
            {
                var spot = new Ellipse
                {
                    Width = _rnd.Next(18, 36),
                    Height = 20,
                    Fill = System.Windows.Media.Brushes.SaddleBrown,
                    Opacity = 0.95
                };
                double left = imgLeft + _rnd.NextDouble() * Math.Max(0, (LlamaImage.Width - spot.Width));
                double top = imgTop + _rnd.NextDouble() * Math.Max(0, (LlamaImage.Height - spot.Height));
                Canvas.SetLeft(spot, left);
                Canvas.SetTop(spot, top);
                spot.MouseLeftButtonDown += Spot_MouseLeftButtonDown;
                _spots.Add(spot);
                GameCanvas.Children.Add(spot);
            }
            UpdateProgress();
        }

        private void Spot_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var spot = sender as Ellipse;
            if (spot == null) return;
            GameCanvas.Children.Remove(spot);
            _spots.Remove(spot);
            UpdateProgress();
            if (_spots.Count == 0)
            {
                WinGame();
            }
        }

        private void UpdateProgress()
        {
            int cleaned = _spotsToClean - _spots.Count;
            CleanProgressBar.Value = (cleaned * 100) / _spotsToClean;
        }

        private void WinGame()
        {
            // Try to show a cleaned version of the llama if available
            TrySetImageSource(LlamaImage, _cleanedPack, fallback: null);

            MessageBox.Show("Лама чиста! Вы заработали $10.");
            _onGameEnd?.Invoke(10);
            this.Close();
        }
    }
}
