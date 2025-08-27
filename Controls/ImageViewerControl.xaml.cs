using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace BookingApp.Controls
{
    public partial class ImageViewerControl : UserControl
    {
        private List<string> _imagePaths = new List<string>();
        private int _currentIndex = 0;

        public static readonly DependencyProperty HasMultipleImagesProperty =
            DependencyProperty.Register("HasMultipleImages", typeof(bool), typeof(ImageViewerControl), new PropertyMetadata(false));

        public bool HasMultipleImages
        {
            get { return (bool)GetValue(HasMultipleImagesProperty); }
            set { SetValue(HasMultipleImagesProperty, value); }
        }

        public ImageViewerControl()
        {
            InitializeComponent();
        }

        public void SetImages(List<string> imagePaths)
        {
            _imagePaths = imagePaths ?? new List<string>();
            _currentIndex = 0;
            HasMultipleImages = _imagePaths.Count > 1;

            DisplayCurrentImage();
        }

        private void DisplayCurrentImage()
        {
            if (_imagePaths.Count == 0)
            {
                CurrentImage.Source = null;
                NoImageText.Visibility = Visibility.Visible;
                ImageCounter.Visibility = Visibility.Collapsed;
                return;
            }

            NoImageText.Visibility = Visibility.Collapsed;

            try
            {
                if (File.Exists(_imagePaths[_currentIndex]))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_imagePaths[_currentIndex], UriKind.Absolute);
                    bitmap.DecodePixelWidth = 100; // Optimizacija za performanse
                    bitmap.EndInit();
                    CurrentImage.Source = bitmap;
                }
                else
                {
                    CurrentImage.Source = null;
                }
            }
            catch
            {
                CurrentImage.Source = null;
            }

            // Ažuriraj counter
            if (_imagePaths.Count > 1)
            {
                ImageCounter.Text = $"{_currentIndex + 1}/{_imagePaths.Count}";
                ImageCounter.Visibility = Visibility.Visible;
            }
            else
            {
                ImageCounter.Visibility = Visibility.Collapsed;
            }
        }

        private void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count > 1)
            {
                _currentIndex = (_currentIndex - 1 + _imagePaths.Count) % _imagePaths.Count;
                DisplayCurrentImage();
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count > 1)
            {
                _currentIndex = (_currentIndex + 1) % _imagePaths.Count;
                DisplayCurrentImage();
            }
        }
    }
}