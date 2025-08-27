using BookingApp.Model;
using BookingApp.Service;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp
{
    public partial class TrackingWindow : Window
    {
        private Tour _tour;
        private User _user;
        private TourService _tourService;

        public TrackingWindow(Tour tour, User user)
        {
            InitializeComponent();
            _tour = tour;
            _user = user;
            _tourService = new TourService();

            LoadTourInfo();
            LoadKeyPoints();
        }

        private void LoadTourInfo()
        {
            TourNameTextBlock.Text = _tour.Name;
            TourInfoTextBlock.Text = $"{_tour.City}, {_tour.Country} | Duration: {_tour.Duration} days | Language: {_tour.Language}";
        }

        private void LoadKeyPoints()
        {
            var keyPoints = _tourService.GetKeyPointsForTour(_tour.Id);
            var userCurrentKeyPoint = _tourService.GetCurrentKeyPointForUser(_user.Id, _tour.Id);

            var displayList = keyPoints.Select(kp => new
            {
                kp.Id,
                kp.Order,
                kp.Name,
                kp.IsReached,
                StatusText = GetStatusText(kp, userCurrentKeyPoint)
            }).ToList();

            KeyPointsDataGrid.ItemsSource = displayList;

            UpdateCurrentStatus(userCurrentKeyPoint);
            UpdateJoinButton();
        }

        private string GetStatusText(KeyPoint keyPoint, KeyPoint userCurrentKeyPoint)
        {
            if (userCurrentKeyPoint != null && keyPoint.Id == userCurrentKeyPoint.Id)
            {
                return "CURRENT";
            }
            else if (keyPoint.IsReached)
            {
                return "REACHED";
            }
            else
            {
                return "PENDING";
            }
        }

        private void UpdateCurrentStatus(KeyPoint userCurrentKeyPoint)
        {
            if (!_tourService.CanUserJoinTour(_user.Id, _tour.Id) && userCurrentKeyPoint == null)
            {
                CurrentStatusTextBlock.Text = "You need to join the tour to start tracking.";
            }
            else if (userCurrentKeyPoint != null)
            {
                CurrentStatusTextBlock.Text = $"You are currently at: {userCurrentKeyPoint.Name}";

                if (!_tourService.IsUserAtSameKeyPointAsGroup(_user.Id, _tour.Id))
                {
                    CurrentStatusTextBlock.Text += " (You are behind the group)";
                }
            }
            else
            {
                CurrentStatusTextBlock.Text = "You haven't joined the tour yet.";
            }
        }

        private void UpdateJoinButton()
        {
            bool canJoin = _tourService.CanUserJoinTour(_user.Id, _tour.Id);
            JoinTourButton.IsEnabled = canJoin;

            if (!canJoin)
            {
                var userCurrentKeyPoint = _tourService.GetCurrentKeyPointForUser(_user.Id, _tour.Id);
                if (userCurrentKeyPoint != null)
                {
                    JoinTourButton.Content = "Already Joined";
                }
                else
                {
                    JoinTourButton.Content = "Cannot Join";
                }
            }
            else
            {
                JoinTourButton.Content = "Join Tour at Current Location";
            }
        }

        private void JoinTourButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _tourService.JoinUserToTour(_user.Id, _tour.Id);
                MessageBox.Show("Successfully joined the tour!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadKeyPoints(); // Refresh the display
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error joining tour: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadKeyPoints();
        }
    }
}

// Dodatno - KeyPoint Display Model za lakše prikazivanje
public class KeyPointDisplayModel
{
    public int Id { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public string StatusText { get; set; }
    public bool IsReached { get; set; }
}