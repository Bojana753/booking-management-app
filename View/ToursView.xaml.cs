using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Windows;

namespace BookingApp.View
{
    public partial class ToursView : Window
    {
        private TourRepository _tourRepository;

        public ToursView()
        {
            InitializeComponent();
            _tourRepository = new TourRepository();
            LoadAllTours();
        }

        private void LoadAllTours()
        {
            ToursDataGrid.ItemsSource = _tourRepository.GetAll();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string city = CityTextBox.Text;
            string country = CountryTextBox.Text;
            string language = LanguageTextBox.Text;

            int? duration = null;
            if (int.TryParse(DurationTextBox.Text, out int d))
                duration = d;

            int? people = null;
            if (int.TryParse(MaxNumberOfPeopleTextBox.Text, out int p))
                people = p;

            var results = _tourRepository.SearchTours(city, country, language, people, duration);
            ToursDataGrid.ItemsSource = results;
        }
    }
}
