using System.ComponentModel.DataAnnotations;

namespace Project_Flights.DTO_s
{
    public record BookPassengerDto(
        [Required] Guid FlightID,
        [Required][EmailAddress][StringLength(100, MinimumLength =5)] string Passengeremail,
        [Required][Range(1,254)] byte NumberofSeats
        );
    
}
