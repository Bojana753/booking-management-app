using BookingApp.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp
{
    public partial class AlternativeToursWindow : Window
    {
        public Tour SelectedTour { get; private set; }
        private List<Tour> _alternativeTours;
        private List<Reservation> _allReservations;
        private List<PeopleOnTour> _allPeopleOnTour;

        public AlternativeToursWindow(List<Tour> alternativeTours, List<Reservation> allReservations, List<PeopleOnTour> allPeopleOnTour)
        {
            InitializeComponent();
            _alternativeTours = alternativeTours;
            _allReservations = allReservations;
            _allPeopleOnTour = allPeopleOnTour;
            LoadAlternatives();
        }

        private void LoadAlternatives()
        {
            var displayList = _alternativeTours.Select(t => new
            {
                t.Id,
                t.Name,
                t.Duration,
                t.Language,
                AvailableSlots = t.GetAvailableSeats(_allReservations, _allPeopleOnTour)
            }).ToList();

            AlternativeToursDataGrid.ItemsSource = displayList;
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e)
        {
            if (AlternativeToursDataGrid.SelectedItem != null)
            {
                dynamic row = AlternativeToursDataGrid.SelectedItem;
                int tourId = row.Id;
                SelectedTour = _alternativeTours.FirstOrDefault(t => t.Id == tourId);
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Select a tour first!");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
