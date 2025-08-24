using Microsoft.AspNetCore.Mvc;
using Project_Flights.Domain.Entities;
using Project_Flights.ReadModules;
using System.Collections;
using Project_Flights.DTO_s;
using Project_Flights.Domain.Errors;
using Project_Flights.Data;
using Microsoft.EntityFrameworkCore;

namespace Project_Flights.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FlightController : ControllerBase
    {


        private readonly ILogger<FlightController> _logger;
        private readonly Entities _entities;






        public FlightController(ILogger<FlightController> logger, Entities entities)
        {
            _logger = logger;
            _entities = entities;
        }

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(IEnumerable<FlightRm>), 200)]


        [HttpGet]
    public IEnumerable<FlightRm>Search([FromQuery] SearchFlightParamDto param)
        {
            _logger.LogInformation("Searching for a flight for: {Destination}", param.Destination);

            IQueryable<Flight> flights = _entities.Flights;

            if(!string.IsNullOrWhiteSpace(param.Destination))
            {
                flights = flights.Where(f => f.Arrival.Place.Contains(param.Destination));
            }
            if (!string.IsNullOrWhiteSpace(param.From))
            {
                flights = flights.Where(f => f.Departure.Place.Contains(param.From));
            }
            if(param.FromDate != null) 
            {
                flights = flights.Where(f => f.Departure.Time >= param.FromDate.Value.Date);
            }
            if(param.ToDate != null)
            {
                flights = flights.Where(f => f.Arrival.Time >= param.ToDate.Value.Date);
            }
            if (param.NumberofPassengers != null && param.NumberofPassengers != 0)
            {
                flights = flights.Where(f => f.RemainingNoOfSeats >= param.NumberofPassengers);
            }
            else
                flights = flights.Where(f => f.RemainingNoOfSeats >= 1);

            var flightRmList= flights
               .Select(flight => new FlightRm(
                flight.Id,
                flight.Airline,
                flight.Price,
                new TimePlaceRm(flight.Departure.Place.ToString(), flight.Departure.Time),
                new TimePlaceRm(flight.Arrival.Place.ToString(), flight.Arrival.Time),
                flight.RemainingNoOfSeats
                )).ToArray();
            return flightRmList;
        }
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(FlightRm), 200)]

        public ActionResult<FlightRm> Find(Guid id)
        {
            var flight = _entities.Flights.SingleOrDefault(f => f.Id == id);
            if(flight == null)
            {
                return NotFound();
            }
            var ReadModel = new FlightRm(
                flight.Id,
                flight.Airline,
                flight.Price,
                new TimePlaceRm(flight.Departure.Place.ToString(),flight.Departure.Time),
                new TimePlaceRm(flight.Arrival.Place.ToString(), flight.Arrival.Time),
                flight.RemainingNoOfSeats
                );
            return Ok(ReadModel);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public IActionResult Book(BookPassengerDto dto)
        {

            System.Diagnostics.Debug.WriteLine($"Booking new flight with id: {dto.FlightID}");

            var flight = _entities.Flights.SingleOrDefault(f => f.Id == dto.FlightID);
            if(flight == null) {
                return NotFound();
            
            }
            
            var error = flight.MakeBooking(dto.Passengeremail, dto.NumberofSeats);
            if (error is OverbookError)
                return Conflict(new { message = "Not Enough Seats!" });

            try
            {
                _entities.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict(new { message = "Error ocurred while booking, Please try again later" });
            }
            
            

            return CreatedAtAction(nameof(Find), new { id = dto.FlightID });
        }


       
    }
}