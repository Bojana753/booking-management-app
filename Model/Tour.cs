using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BookingApp.Model
{
    public class Tour : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int Duration { get; set; }
        public string Language { get; set; }
        public int MaxNumberOfPeople { get; set; }
        public TourStatus Status { get; set; }

        // ✅ Novi atribut
        public DateTime StartDate { get; set; }

        public Tour() { }

        public Tour(int id, string name, string city, string country, int duration, string language, int maxNumberOfPeople, TourStatus status, DateTime startDate)
        {
            Id = id;
            Name = name;
            City = city;
            Country = country;
            Duration = duration;
            Language = language;
            MaxNumberOfPeople = maxNumberOfPeople;
            Status = status;
            StartDate = startDate;
        }

        public int GetAvailableSeats(List<Reservation> reservations, List<PeopleOnTour> peopleOnTour)
        {
            int booked = peopleOnTour
                .Where(p => reservations.Any(r => r.Id == p.ReservationId && r.Tour.Id == this.Id))
                .Count();

            return MaxNumberOfPeople - booked;
        }

        public bool IsFull(List<Reservation> reservations, List<PeopleOnTour> peopleOnTour)
        {
            return GetAvailableSeats(reservations, peopleOnTour) <= 0;
        }

        public bool HasAvailableSeats(List<Reservation> reservations, List<PeopleOnTour> peopleOnTour)
        {
            return GetAvailableSeats(reservations, peopleOnTour) > 0;
        }


        public bool NotStarted()
        {
            return StartDate > DateTime.Now;
        }


        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                City,
                Country,
                Duration.ToString(),
                Language,
                MaxNumberOfPeople.ToString(),
                Status.ToString(),
                StartDate.ToString("o") // ISO 8601 format
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Int32.Parse(values[0]);
            Name = values[1];
            City = values[2];
            Country = values[3];
            Duration = Int32.Parse(values[4]);
            Language = values[5];
            MaxNumberOfPeople = Int32.Parse(values[6]);
            Status = (TourStatus)Enum.Parse(typeof(TourStatus), values[7]);
            StartDate = DateTime.ParseExact(values[8],"yyyy-MM-dd",CultureInfo.InvariantCulture);
        }
    }
}
