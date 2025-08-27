using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace BookingApp
{
    public partial class ReviewsWindow : Window
    {
        private List<string> _images = new List<string>();
        private string _tourName;
        private readonly string _imagesFolder;

        public ReviewsWindow(string tourName)
        {
            InitializeComponent();
            _tourName = tourName;
            InfoLabel.Content = $"Leave a review for: {_tourName}";

            // Kreiraj folder za slike ako ne postoji
            _imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            if (!Directory.Exists(_imagesFolder))
                Directory.CreateDirectory(_imagesFolder);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp, *.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Title = "Select an Image";

            if (openFileDialog.ShowDialog() == true)
            {
                string selectedPath = openFileDialog.FileName;
                string fileName = Path.GetFileName(selectedPath);

                // Kopiraj sliku u folder aplikacije
                string destPath = Path.Combine(_imagesFolder, $"{Guid.NewGuid()}_{fileName}");
                File.Copy(selectedPath, destPath, true);

                _images.Add(destPath);
                ImagesListView.Items.Add(fileName);

                DisplayImage(destPath);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ImagesListView.SelectedIndex >= 0)
            {
                int index = ImagesListView.SelectedIndex;
                string path = _images[index];

                _images.RemoveAt(index);
                ImagesListView.Items.RemoveAt(index);

                if (File.Exists(path))
                    File.Delete(path);

                ReviewImage.Source = null;
            }
        }

        private void ImagesListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ImagesListView.SelectedIndex >= 0)
            {
                DisplayImage(_images[ImagesListView.SelectedIndex]);
            }
        }

        private void DisplayImage(string imagePath)
        {
            try
            {
                if (File.Exists(imagePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ReviewImage.Source = bitmap;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
                ReviewImage.Source = null;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CommentTextBox.Text) || CommentTextBox.Text == "Enter comment here...")
            {
                MessageBox.Show("Please enter a comment before saving.");
                return;
            }

            this.DialogResult = true;
            this.Close();
        }

        private void CommentTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CommentTextBox.Text == "Enter comment here...")
                CommentTextBox.Clear();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        public string GetReviewText() => CommentTextBox.Text;
        public List<string> GetImages() => _images;

        public int GetKnowledgeRating() => KnowledgeComboBox.SelectedItem != null
            ? int.Parse((KnowledgeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString())
            : 0;

        public int GetLanguageRating() => LanguageComboBox.SelectedItem != null
            ? int.Parse((LanguageComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString())
            : 0;

        public int GetExperienceRating() => ExperienceComboBox.SelectedItem != null
            ? int.Parse((ExperienceComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString())
            : 0;
    }
}
