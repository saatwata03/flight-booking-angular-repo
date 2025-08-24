namespace Project_Flights.ReadModules
{
    public record BookingRm(
        Guid FlightID,
        string Airline,
        string Price,
        TimePlaceRm Departure,
        TimePlaceRm Arrival,
        int NumberofBookedSeats,
        string PassengerEmail
        );
    
}
