using System.ComponentModel.DataAnnotations;

namespace Project_Flights.DTO_s
{
    public record NewPassengerDto(
        [Required][EmailAddress][StringLength(100,MinimumLength =5)] string Email,
        [Required][MinLength(2)][MaxLength(50)] string Firstname,
        [Required][MinLength(2)][MaxLength(50)] string Lastname,
        [Required] bool Gender);
    
}
