using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;



namespace BookingApp.Model
{

    public class Property : ISerializable
    {
        public int Id { get; set; }  
        public string Name { get; set; }  
        public string City { get; set; } 
        public string Country { get; set; }  
        public PropertyType Type { get; set; }  
        public int MaxGuests { get; set; }  
        public int MinReservationDays { get; set; } 
        private int _cancellationDeadlineDays = 1;
        public int CancellationDeadlineDays
        {
            get => _cancellationDeadlineDays;
            set => _cancellationDeadlineDays = value > 0 ? value : 1;  // ne može biti manje od 1
        }

        public List<string> ImagePaths { get; set; } = new List<string>();

        public Property()
        {
            // Podrazumevani konstruktor
        }

        public Property(string name, string city, string country, PropertyType type, int maxGuests, int minReservationDays, int cancellationDeadlineDays = 1)
        {
            Name = name;
            City = city;
            Country = country;
            Type = type;
            MaxGuests = maxGuests;
            MinReservationDays = minReservationDays;
            CancellationDeadlineDays = cancellationDeadlineDays;
        }

        public string[] ToCSV()
        {
            // Slike spajamo u jedan string, odvojene zarezom
            string imagesJoined = string.Join(",", ImagePaths);

            return new string[]
            {
                Id.ToString(),
                Name,
                City,
                Country,
                Type.ToString(),
                MaxGuests.ToString(),
                MinReservationDays.ToString(),
                CancellationDeadlineDays.ToString(),
                imagesJoined
            };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 9)
                throw new ArgumentException("Neispravni podaci za deserijalizaciju Property objekta.");

            Id = int.Parse(values[0]);
            Name = values[1];
            City = values[2];
            Country = values[3];
            Type = (PropertyType)Enum.Parse(typeof(PropertyType), values[4]);
            MaxGuests = int.Parse(values[5]);
            MinReservationDays = int.Parse(values[6]);
            CancellationDeadlineDays = int.Parse(values[7]);

            ImagePaths = values[8]
                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }
    }
}
