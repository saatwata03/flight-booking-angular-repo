using System.ComponentModel;

namespace Project_Flights.DTO_s
{
    public record SearchFlightParamDto(
        [DefaultValue("01/01/2024 10:00:00 AM")]
        DateTime? FromDate,

        [DefaultValue("02/01/2024 10:00:00 AM")]
        DateTime? ToDate,

        [DefaultValue("Kolkata")]
        string? From,

        [DefaultValue("Delhi")]
        string? Destination,

        [DefaultValue(1)]
        int? NumberofPassengers

        );
}
