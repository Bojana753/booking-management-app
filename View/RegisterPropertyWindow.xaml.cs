using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace BookingApp
{
    public partial class RegisterPropertyWindow : Window // REGISTRACIJA NOVIH SMESTAJA
    {
        private readonly User _loggedInUser;
        private readonly PropertyReservationRepository _repository;
        private readonly Property property;

        public RegisterPropertyWindow(User user)
        {
            InitializeComponent();
            _loggedInUser = user;
            _repository = new PropertyReservationRepository(); // Napravi PropertyRepository ako ne postoji
        }

        private void SaveProperty_Click(object sender, RoutedEventArgs e)
        {
            // Validacija unosa
            string name = txtName.Text.Trim();
            string city = txtCity.Text.Trim();
            string country = txtCountry.Text.Trim();
            string imagePath = txtImages.Text.Trim();

            if (!int.TryParse(txtMaxGuests.Text.Trim(), out int maxGuests) ||
                !int.TryParse(txtMinDays.Text.Trim(), out int minDays) ||
                !int.TryParse(txtCancelDays.Text.Trim(), out int cancelDays))
            {
                MessageBox.Show("Please enter valid numbers for guests and days.");
                return;
            }

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(country))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            // Parsiranje PropertyType iz ComboBox
            if (cbType.SelectedItem == null)
            {
                MessageBox.Show("Please select a property type.");
                return;
            }

            var selectedItem = cbType.SelectedItem as ComboBoxItem;
            PropertyType type = PropertyType.HOUSE; // default

            if (selectedItem != null)
            {
                switch (selectedItem.Content.ToString().ToUpper())
                {
                    case "HOUSE":
                        type = PropertyType.HOUSE;
                        break;
                    case "APARTMENT":
                        type = PropertyType.APARTMENT;
                        break;
                    case "COTTAGE":
                        type = PropertyType.COTTAGE;
                        break;
                    default:
                        type = PropertyType.HOUSE;
                        break;
                }
            }

            // Pravi novi objekat Property
            var property = new Property
            {
                Name = name,
                City = city,
                Country = country,
                Type = type,
                MaxGuests = maxGuests,
                MinReservationDays = minDays,
                CancellationDeadlineDays = cancelDays,
                ImagePaths = imagePath.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList()
            };

            // Sada sacuvaj
            _repository.Save(property);

            MessageBox.Show("Property registered successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }


    }
}
    

