using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class PeopleOnTourRepository
    {
        private const string FilePath = "../../../Resources/Data/peopleOnTour.csv";
        private readonly Serializer<PeopleOnTour> _serializer;
        private List<PeopleOnTour> _peopleOnTour;

        public PeopleOnTourRepository()
        {
            _serializer = new Serializer<PeopleOnTour>();
            _peopleOnTour = _serializer.FromCSV(FilePath);
        }

        public List<PeopleOnTour> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public PeopleOnTour Save(PeopleOnTour peopleOnTour)
        {
            peopleOnTour.Id = NextId();
            _peopleOnTour = _serializer.FromCSV(FilePath);
            _peopleOnTour.Add(peopleOnTour);
            _serializer.ToCSV(FilePath, _peopleOnTour);
            return peopleOnTour;
        }

        public int NextId()
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            if (_peopleOnTour.Count < 1)
                return 1;
            return _peopleOnTour.Max(p => p.Id) + 1;
        }

        public void Delete(PeopleOnTour peopleOnTour)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            PeopleOnTour found = _peopleOnTour.Find(p => p.Id == peopleOnTour.Id);
            if (found != null)
            {
                _peopleOnTour.Remove(found);
                _serializer.ToCSV(FilePath, _peopleOnTour);
            }
        }

        public PeopleOnTour Update(PeopleOnTour peopleOnTour)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            PeopleOnTour current = _peopleOnTour.Find(p => p.Id == peopleOnTour.Id);
            if (current != null)
            {
                int index = _peopleOnTour.IndexOf(current);
                _peopleOnTour.Remove(current);
                _peopleOnTour.Insert(index, peopleOnTour);
                _serializer.ToCSV(FilePath, _peopleOnTour);
            }
            return peopleOnTour;
        }

        public PeopleOnTour GetById(int id)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            return _peopleOnTour.Find(p => p.Id == id);
        }

        public List<PeopleOnTour> GetByTourId(int tourId)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            return _peopleOnTour.Where(p => p.TourId == tourId).ToList();
        }

        public List<PeopleOnTour> GetByUserId(int userId)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            return _peopleOnTour.Where(p => p.PeopleId == userId).ToList();
        }

        public PeopleOnTour GetByUserAndTour(int userId, int tourId)
        {
            _peopleOnTour = _serializer.FromCSV(FilePath);
            return _peopleOnTour.FirstOrDefault(p => p.PeopleId == userId && p.TourId == tourId);
        }
    }
}