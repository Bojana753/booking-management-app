using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class TourRepository
    {

        private const string FilePath = "../../../Resources/Data/tours.csv";

        private readonly Serializer<Tour> _serializer;

        private List<Tour> _comments;

        public TourRepository()
        {
            _serializer = new Serializer<Tour>();
            _comments = _serializer.FromCSV(FilePath);
        }

        public List<Tour> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Tour Save(Tour comment)
        {
            comment.Id = NextId();
            _comments = _serializer.FromCSV(FilePath);
            _comments.Add(comment);
            _serializer.ToCSV(FilePath, _comments);
            return comment;
        }

        public int NextId()
        {
            _comments = _serializer.FromCSV(FilePath);
            if (_comments.Count < 1)
            {
                return 1;
            }
            return _comments.Max(c => c.Id) + 1;
        }

        public void Delete(Tour comment)
        {
            _comments = _serializer.FromCSV(FilePath);
            Tour founded = _comments.Find(c => c.Id == comment.Id);
            _comments.Remove(founded);
            _serializer.ToCSV(FilePath, _comments);
        }

        public Tour Update(Tour comment)
        {
            _comments = _serializer.FromCSV(FilePath);
            Tour current = _comments.Find(c => c.Id == comment.Id);
            int index = _comments.IndexOf(current);
            _comments.Remove(current);
            _comments.Insert(index, comment);      
            _serializer.ToCSV(FilePath, _comments);
            return comment;
        }

        public Tour GetById(int id)
        {

           return _comments.Find(t=>t.Id == id);
        }

        public List<Tour> SearchTours(string city, string country, string language, int? people = null, int? duration = null)
        {
           
            city = city?.ToLower() ?? "";
            country = country?.ToLower() ?? "";
            language = language?.ToLower() ?? "";

            List<Tour> found = _comments.Where(t =>
                (string.IsNullOrEmpty(city) || t.City.ToLower().Contains(city)) &&
                (string.IsNullOrEmpty(country) || t.Country.ToLower().Contains(country)) &&
                (string.IsNullOrEmpty(language) || t.Language.ToLower().Contains(language))
            ).ToList();

            if (people != null)
            {
                found = found.Where(t => t.MaxNumberOfPeople >= people).ToList();
            }

            if (duration != null)
            {
                found = found.Where(t => t.Duration == duration).ToList();
            }

            return found;
        }





    }
}
