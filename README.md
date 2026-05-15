# Booking App

> WPF desktop aplikacija za pretragu i rezervaciju tura, razvijena kao projekat na predmetu **Softversko inženjerstvo i informacioni sistemi (SIMS)** na Fakultetu tehničkih nauka u Novom Sadu.

---

## O projektu

Booking App omogućava turistima da pretražuju i rezervišu ture, prate status rezervacija, ostavljaju recenzije i kreiraju zahteve za prilagođenim turama. Aplikacija podržava generisanje PDF izveštaja i prikazuje statistike zahteva u realnom vremenu.

---

## Funkcionalnosti

### Ture
- Pretraga tura po gradu, državi, trajanju, jeziku i broju osoba
- Paginacija rezultata
- Rezervacija ture sa dodavanjem pratilaca

### Rezervacije
- Pregled sopstvenih rezervacija
- Otkazivanje rezervacije
- Ostavljanje recenzije nakon završene ture

### Zahtevi
- Kreiranje zahteva za prilagođenom turom (grad, država, jezik, datumi, broj osoba)
- Pregled statusa zahteva (Accepted, Pending, Expired)
- Brisanje zahteva

### Statistike
- Prikaz statusa zahteva putem pie chart-a (Accepted / Pending / Expired)
- Bar chart zahteva po jeziku i lokaciji
- Filtriranje po godini

### Ostalo
- Generisanje PDF izveštaja o turi
- Praćenje tura (Tracking)
- Kompleksni zahtevi (Complex Requests)
- Notifikacije

---

## Screenshots

### Pretraga tura
![Pretraga tura](https://i.imgur.com/ng5pJYn.png)

### Statistike zahteva
![Statistike](https://i.imgur.com/ZTyd14P.png)

### Rezervacija ture
![Rezervacija](https://i.imgur.com/Ew34kzQ.png)

---

## Pokretanje projekta

### Preduslovi

- Windows OS
- [Visual Studio 2022](https://visualstudio.microsoft.com/) sa instaliranim **.NET desktop development** radnim opterećenjem
- .NET 8 SDK

### Koraci

1. Kloniraj repozitorijum:
```bash
git clone https://github.com/Bojana753/sims-booking-app.git
```

2. Otvori fajl `BookingApp.sln` u Visual Studio-u

3. Pokreni aplikaciju pritiskom na **F5** ili dugme **Start**

---

## Struktura projekta

```
BookingApp/
├── Controls/
│   └── ImageViewerControl.xaml
├── Model/
│   ├── Enums/
│   ├── Comment.cs
│   ├── ComplexTourRequest.cs
│   ├── KeyPoint.cs
│   ├── Notification.cs
│   ├── People.cs
│   ├── PeopleOnTour.cs
│   ├── Reservation.cs
│   ├── Tour.cs
│   ├── TourRequest.cs
│   └── User.cs
├── Repository/
├── Resources/
│   ├── Data/              # CSV fajlovi sa podacima
│   └── Images/
├── Serializer/
├── Service/
└── View/                  # XAML prozori
```

---

## Tehnologije

- **C#** / **.NET 8**
- **WPF** (Windows Presentation Foundation)
- Podaci se čuvaju u `.csv` fajlovima
- PDF generisanje izveštaja

---

## Autori

- Bojana Milošević
- Vasilisa Petrović

Predmet: Softversko inženjerstvo i informacioni sistemi (SIMS)  
Fakultet tehničkih nauka, Novi Sad, 2025.
