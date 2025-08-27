using BookingApp.Serializer;
using System;

namespace BookingApp.Model
{
    public class People : ISerializable
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public People() { }

        public People(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                FirstName,
                LastName,
                Age.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            FirstName = values[1];
            LastName = values[2];
            Age = int.Parse(values[3]);
        }
    }
}
