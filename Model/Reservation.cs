using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model
{
    public class Reservation : ISerializable
    {
        public int Id { get; set; }
        public Tour Tour { get; set; } 
        public User User { get; set; }
       

        public Reservation() { }

        public Reservation(Tour tour, User user)
        {
            Tour = tour;
            User = user;
        }

        public string[] ToCSV()
        {
            string[] parts =
            {
                Id.ToString(),
                Tour.Id.ToString(),
                User.Id.ToString(),
            };

            return parts;   
           
        }

        public void FromCSV(string[] values)
        {

            Id = Convert.ToInt32(values[0]);

            Tour = new Tour
            {
                Id = Int32.Parse(values[1]),
               
            };

            User = new User
            {
                Id= Int32.Parse(values[2]),
            };

           
        }



    }
}
