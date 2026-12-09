# GBC Travel ERD

```mermaid
erDiagram
    AspNetUsers ||--o{ Booking : makes
    AspNetUsers ||--o{ AspNetUserRoles : has
    AspNetRoles ||--o{ AspNetUserRoles : assigned
    Flight |o--o{ Booking : "booked in"
    Hotel |o--o{ Booking : "booked in"
    CarRental |o--o{ Booking : "booked in"

    AspNetUsers { string Id PK
        string Email }
    AspNetRoles { string Id PK
        string Name }
    AspNetUserRoles { string UserId PK, FK
        string RoleId PK, FK }
    Booking { int BookingId PK
        string UserId FK
        string ServiceType
        int FlightId FK
        int HotelId FK
        int CarRentalId FK
        int Quantity
        datetime StartDate
        int Duration
        decimal TotalPrice
        datetime BookedOn }
    Flight { int FlightId PK
        string Airline
        string FlightNumber
        string Origin
        string Destination
        datetime DepartureTime
        datetime ArrivalTime
        decimal Price
        int SeatsAvailable }
    Hotel { int HotelId PK
        string Name
        string Location
        int StarRating
        decimal PricePerNight
        int RoomsAvailable
        string Amenities
        string ImageUrl }
    CarRental { int CarRentalId PK
        string Company
        string Model
        string CarType
        string PickupLocation
        decimal PricePerDay
        int CarsAvailable
        string ImageUrl }
```