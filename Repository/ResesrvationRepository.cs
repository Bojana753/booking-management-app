using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class ReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/reservations.csv";

        private readonly Serializer<Reservation> _serializer;
        private List<Reservation> _reservations;

        public ReservationRepository()
        {
            _serializer = new Serializer<Reservation>();
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<Reservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Reservation Save(Reservation reservation)
        {
            reservation.Id = NextId();
            _reservations = _serializer.FromCSV(FilePath);
            _reservations.Add(reservation);
            _serializer.ToCSV(FilePath, _reservations);
            return reservation;
        }

        public int NextId()
        {
            _reservations = _serializer.FromCSV(FilePath);
            if (_reservations.Count < 1)
                return 1;
            return _reservations.Max(r => r.Id) + 1;
        }

        public void Delete(Reservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            Reservation found = _reservations.Find(r => r.Id == reservation.Id);
            if (found != null)
            {
                _reservations.Remove(found);
                _serializer.ToCSV(FilePath, _reservations);
            }
        }

        public Reservation Update(Reservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            Reservation current = _reservations.Find(r => r.Id == reservation.Id);
            if (current != null)
            {
                int index = _reservations.IndexOf(current);
                _reservations.Remove(current);
                _reservations.Insert(index, reservation);
                _serializer.ToCSV(FilePath, _reservations);
            }
            return reservation;
        }

        public Reservation GetById(int id)
        {
            return _reservations.Find(r => r.Id == id);
        }

        
        public List<Reservation> SearchReservations(int? tourId = null)
        {
            List<Reservation> found = _reservations;

            if (tourId != null)
            {
                found = found.Where(r => r.Tour.Id == tourId).ToList();
            }

            return found;
        }
    }
}
