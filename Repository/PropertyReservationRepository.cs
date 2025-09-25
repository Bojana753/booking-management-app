using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository
{
    public class PropertyReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/properties.csv";
        private readonly Serializer<Property> _serializer;
        private List<Property> _properties;

        public PropertyReservationRepository()
        {
            _serializer = new Serializer<Property>();

            // Ako fajl ne postoji, napravi ga
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
            }

            _properties = _serializer.FromCSV(FilePath);
        }

        public List<Property> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Property Save(Property property)
        {

            property.Id = NextId();

            _properties.Add(property);

            _serializer.ToCSV(FilePath, _properties);

            return property;
        }


        public int NextId()
        {
            _properties = _serializer.FromCSV(FilePath);
            if (_properties.Count < 1)
                return 1;
            return _properties.Max(p => p.Id) + 1;
        }

        public void Delete(Property property)
        {
            _properties = _serializer.FromCSV(FilePath);
            Property found = _properties.Find(p => p.Id == property.Id);
            if (found != null)
            {
                _properties.Remove(found);
                _serializer.ToCSV(FilePath, _properties);
            }
        }

        public Property GetById(int id)
        {
            _properties = _serializer.FromCSV(FilePath);
            return _properties.Find(p => p.Id == id);
        }

      //dodaj i druge pretrage
    }
}

