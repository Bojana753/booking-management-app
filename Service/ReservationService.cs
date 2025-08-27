using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

public class ReservationService
{
    private readonly TourRepository _tourRepo;
    private readonly ReservationRepository _reservationRepo;
    private readonly PeopleRepository _peopleRepo;
    private readonly PeopleOnTourRepository _peopleOnTourRepo;

    public ReservationService()
    {
        _tourRepo = new TourRepository();
        _reservationRepo = new ReservationRepository();
        _peopleRepo = new PeopleRepository();
        _peopleOnTourRepo = new PeopleOnTourRepository();
    }

    public List<Reservation> GetByTourId(int tourId)
    {
         return _reservationRepo.GetAll().Where(r => r.Tour.Id == tourId).ToList();
    }

    public void MakeReservation(int tourId, List<People> people)
    {
        var tour = _tourRepo.GetById(tourId);
        if (tour == null)
        {
            Console.WriteLine("Tura ne postoji!");
            return;
        }

        var existingReservations = GetByTourId(tourId);
        var allPeopleOnTour = _peopleOnTourRepo.GetAll();

        int availableSeats = tour.GetAvailableSeats(existingReservations, allPeopleOnTour);

        if (people.Count > availableSeats)
        {
            Console.WriteLine($"Na turi nema dovoljno mesta. Slobodna mesta: {availableSeats}");

             var alternatives = _tourRepo.SearchTours(tour.City, tour.Country, tour.Language)
                                         .Where(t => t.Id != tourId && t.GetAvailableSeats(_reservationRepo.GetAll(), allPeopleOnTour) > 0)
                                         .ToList();

            if (alternatives.Count > 0)
            {
                Console.WriteLine("Alternativne ture na istoj lokaciji:");
                foreach (var alt in alternatives)
                {
                    int seats = alt.GetAvailableSeats(_reservationRepo.GetAll(), allPeopleOnTour);
                    Console.WriteLine($"- {alt.Name} (ID: {alt.Id}), slobodna mesta: {seats}");
                }
            }
            return;
        }

          foreach (var person in people)
        {
            _peopleRepo.Save(person);
        }

        Reservation reservation = new Reservation(tour, null);
        _reservationRepo.Save(reservation);

       foreach (var person in people)
        {
            PeopleOnTour pot = new PeopleOnTour
            {
                ReservationId = reservation.Id,
                PeopleId = person.Id,
                TourId = tour.Id
            };
            _peopleOnTourRepo.Save(pot);
        }

        Console.WriteLine($"Rezervacija uspešna! Broj ljudi: {people.Count}");
    }

    public List<People> GetPersonsOnTour(int tourId)
    {
        List<int> peopleIds = _peopleOnTourRepo.GetAll()
                                  .Where(p => p.TourId == tourId)
                                  .Select(p => p.PeopleId)
                                  .ToList();

        List<People> persons = _peopleRepo.GetByIds(peopleIds);
        return persons;
    }
}
