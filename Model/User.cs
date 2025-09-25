using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;

namespace BookingApp.Model
{

    public class User : ISerializable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public UserType Type { get; set; }


        public User() { }

        public User(string username, string password,UserType type)
        {
            Username = username;
            Password = password;
            Type= type;

        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Username, Password,Type.ToString() };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Username = values[1];
            Password = values[2];
            Type= (UserType)Enum.Parse(typeof(UserType), values[3]);
        }
        public static User ParseFromString(string data)
        {
            var values = data.Split('|');
            User user = new User();
            user.FromCSV(values);
            return user;
        }
    }
}
