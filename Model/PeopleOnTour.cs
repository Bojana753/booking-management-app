using BookingApp.Serializer;
using System;

namespace BookingApp.Model
{
    public class PeopleOnTour : ISerializable
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int PeopleId { get; set; }
        public int TourId { get; set; }
        public int? KeyPointId { get; set; } // Nullable jer možda osoba nije još stigla do nijedne tačke
        public bool IsPresent { get; set; } // Da li je osoba prisutna na turi

        public PeopleOnTour() { }

        public PeopleOnTour(int reservationId, int peopleId, int tourId, int? keyPointId = null, bool isPresent = false)
        {
            ReservationId = reservationId;
            PeopleId = peopleId;
            TourId = tourId;
            KeyPointId = keyPointId;
            IsPresent = isPresent;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
                PeopleId.ToString(),
                TourId.ToString(),
                KeyPointId?.ToString() ?? "",
                IsPresent.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            PeopleId = int.Parse(values[2]);
            TourId = int.Parse(values[3]);
            KeyPointId = string.IsNullOrEmpty(values[4]) ? null : (int?)int.Parse(values[4]);
            IsPresent = values.Length > 5 ? bool.Parse(values[5]) : false;
        }
    }
}