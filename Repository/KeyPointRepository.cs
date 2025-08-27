using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class KeyPointRepository
    {
        private const string FilePath = "../../../Resources/Data/keyPoints.csv";
        private readonly Serializer<KeyPoint> _serializer;
        private List<KeyPoint> _keyPoints;

        public KeyPointRepository()
        {
            _serializer = new Serializer<KeyPoint>();
            _keyPoints = _serializer.FromCSV(FilePath);
        }

        public List<KeyPoint> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public List<KeyPoint> GetByTourId(int tourId)
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            return _keyPoints.Where(kp => kp.TourId == tourId).OrderBy(kp => kp.Order).ToList();
        }

        public KeyPoint Save(KeyPoint keyPoint)
        {
            keyPoint.Id = NextId();
            _keyPoints = _serializer.FromCSV(FilePath);
            _keyPoints.Add(keyPoint);
            _serializer.ToCSV(FilePath, _keyPoints);
            return keyPoint;
        }

        public int NextId()
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            if (_keyPoints.Count < 1)
                return 1;
            return _keyPoints.Max(kp => kp.Id) + 1;
        }

        public KeyPoint Update(KeyPoint keyPoint)
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            KeyPoint current = _keyPoints.Find(kp => kp.Id == keyPoint.Id);
            if (current != null)
            {
                int index = _keyPoints.IndexOf(current);
                _keyPoints.Remove(current);
                _keyPoints.Insert(index, keyPoint);
                _serializer.ToCSV(FilePath, _keyPoints);
            }
            return keyPoint;
        }

        public KeyPoint GetById(int id)
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            return _keyPoints.Find(kp => kp.Id == id);
        }

        public void Delete(KeyPoint keyPoint)
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            KeyPoint found = _keyPoints.Find(kp => kp.Id == keyPoint.Id);
            if (found != null)
            {
                _keyPoints.Remove(found);
                _serializer.ToCSV(FilePath, _keyPoints);
            }
        }

        public int GetCurrentKeyPointOrderForTour(int tourId)
        {
            _keyPoints = _serializer.FromCSV(FilePath);
            var reachedKeyPoints = _keyPoints
                .Where(kp => kp.TourId == tourId && kp.IsReached)
                .OrderBy(kp => kp.Order);

            return reachedKeyPoints.Any() ? reachedKeyPoints.Last().Order : 0;
        }
    }
}