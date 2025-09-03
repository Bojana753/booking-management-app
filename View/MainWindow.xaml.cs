using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Resources.Data;
using BookingApp.Service;
using BookingApp.Controls;

namespace BookingApp
{
    public partial class MainWindow : Window
    {
        private List<Tour> _tours;
        private List<Reservation> _allReservations;
        private List<PeopleOnTour> _allPeopleOnTour;
        private TourRepository _tourRepository;
        private User _user;
        private TourService _tourService;

        private readonly string _reviewsFilePath = "reviews.csv";
        private List<Review> _reviews = new List<Review>();

        public MainWindow(User user)
        {
            InitializeComponent();
            _allReservations = new List<Reservation>();
            _allPeopleOnTour = new PeopleOnTourRepository().GetAll();
            _tourRepository = new TourRepository();
            _user = user;
            _tourService = new TourService();

            LoadTours();
            LoadMyTours();
            LoadReviewsFromFile();
            LoadActiveTours();
        }

        private void LoadTours()
        {
            _tours = _tourRepository.GetAll();
            UpdateDataGrid(_tours);
        }

        private void UpdateDataGrid(List<Tour> toursToShow)
        {
            var displayList = toursToShow.Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.Duration,
                t.Language,
                AvailableSlots = t.GetAvailableSeats(_allReservations, _allPeopleOnTour)
            }).ToList();

            ToursDataGrid.ItemsSource = displayList;
        }

        private void LoadMyTours()
        {
            var myTourIds = _allPeopleOnTour
                .Where(p => p.PeopleId == _user.Id)
                .Select(p => p.TourId)
                .Distinct()
                .ToList();

            var myTours = _tours.Where(t => myTourIds.Contains(t.Id)).ToList();

            MyToursDataGrid.ItemsSource = myTours.Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.Duration,
                t.Language,
                AvailableSlots = t.GetAvailableSeats(_allReservations, _allPeopleOnTour)
            }).ToList();
        }

        private void LoadActiveTours()
        {
            try
            {
                var activeTours = _tourService.GetActiveToursForUser(_user.Id);

                var displayList = activeTours.Select(t => new
                {
                    t.Id,
                    t.Name,
                    t.City,
                    t.Country,
                    t.Duration,
                    t.Language,
                    t.StartDate,
                    StatusText = GetTourStatusForUser(t)
                }).ToList();

                ActiveToursDataGrid.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading active tours: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetTourStatusForUser(Tour tour)
        {
            if (_tourService.CanUserJoinTour(_user.Id, tour.Id))
            {
                return "ACTIVE";
            }
            else
            {
                var userKeyPoint = _tourService.GetCurrentKeyPointForUser(_user.Id, tour.Id);
                if (userKeyPoint != null)
                {
                    return "JOINED";
                }
            }
            return "ACTIVE";
        }

        private void ReserveButton_Click(object sender, RoutedEventArgs e)
        {
            OpenReservationWindow(ToursDataGrid);
        }

        private void OpenReservationWindow(DataGrid dataGrid)
        {
            if (dataGrid.SelectedItem != null)
            {
                dynamic selectedRow = dataGrid.SelectedItem;
                int tourId = selectedRow.Id;
                var selectedTour = _tours.FirstOrDefault(t => t.Id == tourId);

                if (selectedTour != null)
                {
                    ReservationWindow reservationWindow = new ReservationWindow(selectedTour, _allReservations, _tours, _allPeopleOnTour, _user);
                    if (reservationWindow.ShowDialog() == true)
                    {
                        UpdateDataGrid(_tours);
                        LoadMyTours();
                        LoadActiveTours();
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a tour first!");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            int? duration = int.TryParse(DurationFilter.Text, out int d) ? d : (int?)null;
            int? people = int.TryParse(PeopleFilter.Text, out int p) ? p : (int?)null;

            var filtered = _tours.Where(t =>
                (string.IsNullOrEmpty(CityFilter.Text) || t.Name.ToLower().Contains(CityFilter.Text.ToLower())) &&
                (string.IsNullOrEmpty(CountryFilter.Text) || t.Country.ToLower().Contains(CountryFilter.Text.ToLower())) &&
                (duration == null || t.Duration == duration) &&
                (string.IsNullOrEmpty(LanguageFilter.Text) || t.Language.ToLower().Contains(LanguageFilter.Text.ToLower())) &&
                (people == null || t.MaxNumberOfPeople >= people)
            ).ToList();

            UpdateDataGrid(filtered);
        }

        private void MyToursSearchButton_Click(object sender, RoutedEventArgs e)
        {
            int? duration = int.TryParse(MyToursDurationFilter.Text, out int d) ? d : (int?)null;
            int? people = int.TryParse(MyToursPeopleFilter.Text, out int p) ? p : (int?)null;

            var myTourIds = _allPeopleOnTour
                .Where(p => p.PeopleId == _user.Id)
                .Select(p => p.TourId)
                .Distinct()
                .ToList();

            var filtered = _tours.Where(t =>
                myTourIds.Contains(t.Id) &&
                (string.IsNullOrEmpty(MyToursCityFilter.Text) || t.Name.ToLower().Contains(MyToursCityFilter.Text.ToLower())) &&
                (string.IsNullOrEmpty(MyToursCountryFilter.Text) || t.Country.ToLower().Contains(MyToursCountryFilter.Text.ToLower())) &&
                (duration == null || t.Duration == duration) &&
                (string.IsNullOrEmpty(MyToursLanguageFilter.Text) || t.Language.ToLower().Contains(MyToursLanguageFilter.Text.ToLower())) &&
                (people == null || t.MaxNumberOfPeople >= people)
            ).ToList();

            MyToursDataGrid.ItemsSource = filtered.Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.Duration,
                t.Language,
                AvailableSlots = t.GetAvailableSeats(_allReservations, _allPeopleOnTour)
            }).ToList();
        }

        private void TrackTourButton_Click(object sender, RoutedEventArgs e)
        {
            if (ActiveToursDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = ActiveToursDataGrid.SelectedItem;
                int tourId = selectedRow.Id;
                var selectedTour = _tours.FirstOrDefault(t => t.Id == tourId);

                if (selectedTour != null)
                {
                    TrackingWindow trackingWindow = new TrackingWindow(selectedTour, _user);
                    trackingWindow.ShowDialog();
                    LoadActiveTours();
                }
            }
            else
            {
                MessageBox.Show("Select a tour to track first!", "Selection Required",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RefreshActiveToursButton_Click(object sender, RoutedEventArgs e)
        {
            LoadActiveTours();
        }

        private void LoadReviewsFromFile()
        {
            _reviews.Clear();

            if (File.Exists(_reviewsFilePath))
            {
                var lines = File.ReadAllLines(_reviewsFilePath);
                foreach (var line in lines)
                {
                    var parts = line.Split(';');
                    if (parts.Length >= 7)
                    {
                        var review = new Review
                        {
                            TourName = parts[0],
                            UserName = parts[1],
                            Date = parts[2],
                            Knowledge = int.Parse(parts[3]),
                            LanguageRating = int.Parse(parts[4]),
                            Experience = int.Parse(parts[5]),
                            Text = parts[6]
                        };

                        // Učitaj slike ako postoje
                        if (parts.Length > 7 && !string.IsNullOrEmpty(parts[7]))
                        {
                            review.Images = parts[7].Split('|').Where(img => !string.IsNullOrEmpty(img)).ToList();
                        }

                        _reviews.Add(review);
                    }
                }
            }

            UpdateReviewsDataGrid();
        }

        private void SaveReviewToFile(Review review)
        {
            string imagesPart = review.Images.Count > 0 ? string.Join("|", review.Images) : "";
            string line = $"{review.TourName};{review.UserName};{review.Date};{review.Knowledge};{review.LanguageRating};{review.Experience};{review.Text};{imagesPart}";
            File.AppendAllLines(_reviewsFilePath, new[] { line });
        }

        private void MyToursLeaveReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyToursDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = MyToursDataGrid.SelectedItem;
                int tourId = selectedRow.Id;
                var selectedTour = _tours.FirstOrDefault(t => t.Id == tourId);

                if (selectedTour != null)
                {
                    ReviewsWindow reviewWindow = new ReviewsWindow(selectedTour.Name);
                    if (reviewWindow.ShowDialog() == true)
                    {
                        string reviewText = reviewWindow.GetReviewText();
                        if (!string.IsNullOrEmpty(reviewText))
                        {
                            var newReview = new Review
                            {
                                TourName = selectedTour.Name,
                                UserName = _user.Username,
                                Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                                Text = reviewText,
                                Knowledge = reviewWindow.GetKnowledgeRating(),
                                LanguageRating = reviewWindow.GetLanguageRating(),
                                Experience = reviewWindow.GetExperienceRating(),
                                Images = reviewWindow.GetImages() // Dodaj slike iz review prozora
                            };

                            _reviews.Add(newReview);
                            SaveReviewToFile(newReview);
                            UpdateReviewsDataGrid();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a tour first!");
            }
        }

        private void UpdateReviewsDataGrid()
        {
            ReviewsDataGrid.ItemsSource = null;
            ReviewsDataGrid.ItemsSource = _reviews;
        }

        // Event handler za učitavanje slika u ImageViewerControl
        private void ImageViewer_Loaded(object sender, RoutedEventArgs e)
        {
            var imageViewer = sender as ImageViewerControl;
            var dataContext = ((FrameworkElement)sender).DataContext as Review;

            if (imageViewer != null && dataContext != null)
            {
                imageViewer.SetImages(dataContext.Images);
            }
        }

        private void DeleteReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (ReviewsDataGrid.SelectedItem != null)
            {
                var selectedReview = ReviewsDataGrid.SelectedItem as Review;

                if (selectedReview != null)
                {
                    var result = MessageBox.Show($"Are you sure you want to delete the review by {selectedReview.UserName} for {selectedReview.TourName}?",
                                                 "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        _reviews.Remove(selectedReview);
                        SaveAllReviewsToFile();
                        UpdateReviewsDataGrid();
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a review first!");
            }
        }

        private void SaveAllReviewsToFile()
        {
            var lines = _reviews.Select(r =>
            {
                string imagesPart = r.Images.Count > 0 ? string.Join("|", r.Images) : "";
                return $"{r.TourName};{r.UserName};{r.Date};{r.Knowledge};{r.LanguageRating};{r.Experience};{r.Text};{imagesPart}";
            });
            File.WriteAllLines(_reviewsFilePath, lines);
        }
    }
}