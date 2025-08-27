using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service
{
    public class TourService
    {
        private readonly TourRepository _tourRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly PeopleOnTourRepository _peopleOnTourRepository;
        private readonly KeyPointRepository _keyPointRepository;

        public TourService()
        {
            _tourRepository = new TourRepository();
            _reservationRepository = new ReservationRepository();
            _peopleOnTourRepository = new PeopleOnTourRepository();
            _keyPointRepository = new KeyPointRepository();
        }

        public List<Tour> GetActiveToursForUser(int userId)
        {
            var allTours = _tourRepository.GetAll();
            var allReservations = _reservationRepository.GetAll();
            var allPeopleOnTour = _peopleOnTourRepository.GetAll();

            // Pronađi ID-jeve tura na koje je korisnik rezervisan
            var userTourIds = allPeopleOnTour
                .Where(p => p.PeopleId == userId)
                .Select(p => p.TourId)
                .Distinct()
                .ToList();

            // Vrati samo ture koje su počele i još nisu završene
            return allTours.Where(t =>
                userTourIds.Contains(t.Id) &&
                IsActiveTour(t)).ToList();
        }

        public bool IsActiveTour(Tour tour)
        {
            DateTime now = DateTime.Now;
            DateTime endDate = tour.StartDate.AddDays(tour.Duration);

            // Tura je aktivna ako je počela ali nije završena
            return tour.StartDate <= now && now <= endDate;
        }

        public bool CanUserJoinTour(int userId, int tourId)
        {
            var peopleOnTour = _peopleOnTourRepository.GetAll()
                .Where(p => p.PeopleId == userId && p.TourId == tourId)
                .FirstOrDefault();

            if (peopleOnTour == null)
                return false; // Korisnik nije rezervisan za ovu turu

            if (peopleOnTour.IsPresent)
                return false; // Korisnik se već priključio

            return true;
        }

        public void JoinUserToTour(int userId, int tourId)
        {
            var peopleOnTour = _peopleOnTourRepository.GetAll()
                .Where(p => p.PeopleId == userId && p.TourId == tourId)
                .FirstOrDefault();

            if (peopleOnTour != null && !peopleOnTour.IsPresent)
            {
                // Dobij trenutni KeyPoint ture
                var currentKeyPointOrder = _keyPointRepository.GetCurrentKeyPointOrderForTour(tourId);
                var currentKeyPoint = _keyPointRepository.GetByTourId(tourId)
                    .Where(kp => kp.Order == currentKeyPointOrder && kp.IsReached)
                    .FirstOrDefault();

                peopleOnTour.IsPresent = true;
                peopleOnTour.KeyPointId = currentKeyPoint?.Id;

                _peopleOnTourRepository.Update(peopleOnTour);
            }
        }

        public List<KeyPoint> GetKeyPointsForTour(int tourId)
        {
            return _keyPointRepository.GetByTourId(tourId);
        }

        public KeyPoint GetCurrentKeyPointForUser(int userId, int tourId)
        {
            var peopleOnTour = _peopleOnTourRepository.GetAll()
                .Where(p => p.PeopleId == userId && p.TourId == tourId)
                .FirstOrDefault();

            if (peopleOnTour?.KeyPointId != null)
            {
                return _keyPointRepository.GetById(peopleOnTour.KeyPointId.Value);
            }

            return null;
        }

        public bool IsUserAtSameKeyPointAsGroup(int userId, int tourId)
        {
            var currentKeyPointOrder = _keyPointRepository.GetCurrentKeyPointOrderForTour(tourId);
            var userKeyPoint = GetCurrentKeyPointForUser(userId, tourId);

            return userKeyPoint != null && userKeyPoint.Order == currentKeyPointOrder;
        }
    }
}