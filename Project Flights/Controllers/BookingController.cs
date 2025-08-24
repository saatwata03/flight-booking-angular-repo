using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_Flights.Data;
using Project_Flights.ReadModules;
using Project_Flights.DTO_s;
using Project_Flights.Domain.Errors;

namespace Project_Flights.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class BookingController : ControllerBase
    {

        private readonly Entities _entities;
        public BookingController(Entities entities)
        {
            _entities = entities;

        }
        [HttpGet("{email}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(IEnumerable<BookingRm>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<BookingRm>> List(string email) 
        {
            var bookings = _entities.Flights.ToArray()
                .SelectMany(f => f.Bookings
                .Where(b => b.Passengeremail == email)
                .Select(b => new BookingRm(
                    f.Id,
                    f.Airline,
                    f.Price.ToString(),
                    new TimePlaceRm(f.Departure.Place, f.Departure.Time),
                    new TimePlaceRm(f.Arrival.Place, f.Arrival.Time),
                    b.NumberofSeats,
                    email)));
            return Ok(bookings);
            
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest | StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult Cancel(BookPassengerDto dto) 
        {
            var flight = _entities.Flights.Find(dto.FlightID);
            var error = flight?.CancelBooking(dto.Passengeremail, dto.NumberofSeats);

            if(error == null)
            {
                _entities.SaveChanges();
                return NoContent();
            }
            if(error is NotFoundError)
            {
                return NotFound();
            }

            throw new Exception($"The error of type: {error.GetType().Name} occurred while cancellation of booking by user email: {dto.Passengeremail}");
        }

    }
}
