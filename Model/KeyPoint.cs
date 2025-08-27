using BookingApp.Serializer;
using System;

namespace BookingApp.Model
{
    public class KeyPoint : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TourId { get; set; }
        public int Order { get; set; } // Redosled ključnih tačaka u turi
        public bool IsReached { get; set; } // Da li je tura stigla do ove tačke

        public KeyPoint() { }

        public KeyPoint(int id, string name, int tourId, int order, bool isReached = false)
        {
            Id = id;
            Name = name;
            TourId = tourId;
            Order = order;
            IsReached = isReached;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                TourId.ToString(),
                Order.ToString(),
                IsReached.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            TourId = int.Parse(values[2]);
            Order = int.Parse(values[3]);
            IsReached = bool.Parse(values[4]);
        }
    }
}