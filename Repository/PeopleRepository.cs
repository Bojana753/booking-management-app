using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class PeopleRepository
    {
        private const string FilePath = "../../../Resources/Data/people.csv";
        private readonly Serializer<People> _serializer;
        private List<People> _people;

        public PeopleRepository()
        {
            _serializer = new Serializer<People>();
            _people = _serializer.FromCSV(FilePath);
        }

        public List<People> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public People Save(People person)
        {
            person.Id = NextId();
            _people = _serializer.FromCSV(FilePath);
            _people.Add(person);
            _serializer.ToCSV(FilePath, _people);
            return person;
        }

        public int NextId()
        {
            _people = _serializer.FromCSV(FilePath);
            if (_people.Count < 1)
                return 1;
            return _people.Max(p => p.Id) + 1;
        }

        public void Delete(People person)
        {
            _people = _serializer.FromCSV(FilePath);
            People found = _people.Find(p => p.Id == person.Id);
            if (found != null)
            {
                _people.Remove(found);
                _serializer.ToCSV(FilePath, _people);
            }
        }

        public People GetById(int id)
        {
            return _people.Find(p => p.Id == id);
        }

        public List<People> GetByIds(List<int> ids)
        {
            _people = _serializer.FromCSV(FilePath); 
            return _people.Where(p => ids.Contains(p.Id)).ToList();
        }

    }
}
