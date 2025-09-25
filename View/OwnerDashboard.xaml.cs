using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service;
using BookingApp.Controls;
using BookingApp.Data;
using BookingApp.Resources.Data;

namespace BookingApp.View
{
    public partial class OwnerDashboard : Window
    {
        private User _loggedInUser;

        public OwnerDashboard(User user)
        {
            InitializeComponent();
            _loggedInUser = user;

            this.Title = $"Owner Dashboard - {user.Username}";
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Odjava korisnika...");
            this.Close();
        }

        private void RegisterProperty_Click(object sender, RoutedEventArgs e)
        {
            RegisterPropertyWindow window = new RegisterPropertyWindow(_loggedInUser);
            window.Show(); // ili ShowDialog() ako želiš modalni prozor
        }

    }
}
