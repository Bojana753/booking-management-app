using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp

{
    public partial class ReservationWindow : Window
    {
        private TourRepository tourRepository;
        private ReservationRepository reservationRepository;

        private Tour _tour;
        private List<People> _people;
        private List<Reservation> _allReservations;
        private List<Tour> _allTours;
        private List<PeopleOnTour> _allPeopleOnTour;
        private User _user;

        private ReservationService _reservationService;

        public ReservationWindow(Tour tour, List<Reservation> allReservations, List<Tour> allTours, List<PeopleOnTour> allPeopleOnTour, User user)
        {
            InitializeComponent();
            _tour = tour;
            _allReservations = allReservations;
            _allTours = allTours;
            _allPeopleOnTour = allPeopleOnTour;

            _people = new List<People>();
            _user = user;
            tourRepository = new TourRepository();
            reservationRepository = new ReservationRepository();

            _reservationService = new ReservationService();

            RefreshUI();
        }

        private void RefreshUI()
        {
            int availableSlots = _tour.MaxNumberOfPeople - _people.Count;
            TourInfoText.Text = $"Tour: {_tour.Name}, {_tour.Country} ({availableSlots} slots left)";

            CurrentPeopleList.Items.Clear();
            foreach (var person in _people)
            {
                CurrentPeopleList.Items.Add($"{person.FirstName} {person.LastName}, {person.Age} years");
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && (tb.Text == "Name" || tb.Text == "Surname" || tb.Text == "Age"))
            {
                tb.Text = "";
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(SurnameTextBox.Text) ||
                !int.TryParse(AgeTextBox.Text, out int age))
            {
                MessageBox.Show("Enter valid person details!");
                return;
            }

            int availableSlots = _tour.MaxNumberOfPeople - _people.Count;

            if (availableSlots <= 0)
            {
                var alternativeTours = _allTours
                    .Where(t => t.Country == _tour.Country && t.Id != _tour.Id)
                    .Where(t => t.MaxNumberOfPeople - _reservationService.GetPersonsOnTour(t.Id).Count() > 0)
                    .ToList();

                if (alternativeTours.Count > 0)
                {
                    AlternativeToursWindow altWindow = new AlternativeToursWindow(alternativeTours, _allReservations, _allPeopleOnTour);
                    if (altWindow.ShowDialog() == true)
                    {
                        Tour selectedAlternative = altWindow.SelectedTour;
                        if (selectedAlternative != null)
                        {
                            MessageBox.Show($"You selected: {selectedAlternative.Name}");
                             ReservationWindow newResWindow = new ReservationWindow(selectedAlternative, _allReservations, _allTours, _allPeopleOnTour, _user);
                            newResWindow.ShowDialog();
                            this.Close();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No alternative tours are available at this location.");
                }
                return;
            }

            People person = new People
            {
                FirstName = NameTextBox.Text,
                LastName = SurnameTextBox.Text,
                Age = age
            };

            _people.Add(person);
            RefreshUI();

            NameTextBox.Text = "Name";
            SurnameTextBox.Text = "Surname";
            AgeTextBox.Text = "Age";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPeopleList.SelectedIndex >= 0)
            {
                _people.RemoveAt(CurrentPeopleList.SelectedIndex);
                RefreshUI();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_people.Count == 0)
            {
                MessageBox.Show("Add at least one person.");
                return;
            }

            var existingPeople = _reservationService.GetPersonsOnTour(_tour.Id);

            List<People> newPeople = _people.Except(existingPeople).ToList();

            if (newPeople.Count > 0)
            {
                int availableSlots = _tour.MaxNumberOfPeople - existingPeople.Count;
                if (newPeople.Count > availableSlots)
                {
                    MessageBox.Show($"Not enough slots left! Only {availableSlots} slot(s) available.");
                    return;
                }

                var reservation = new Reservation(_tour, _user);
                _allReservations.Add(reservation);

                MessageBox.Show($"Reservation saved for {newPeople.Count} people.\nSlots left: {_tour.MaxNumberOfPeople - (_people.Count + existingPeople.Count)}");
            }
            else
            {
                MessageBox.Show("No new people to reserve.");
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
