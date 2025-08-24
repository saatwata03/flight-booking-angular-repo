using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_Flights.Data;
using Project_Flights.Domain.Entities;
using Project_Flights.DTO_s;
using Project_Flights.ReadModules;

namespace Flights.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PassengerController : ControllerBase
    {
        private readonly Entities _entities;

        public PassengerController(Entities entities)
        {
            _entities = entities;
        }


        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult Register(NewPassengerDto dto)
        {
            _entities.Passengers.Add(new Passenger(
                dto.Email,
                dto.Firstname,
                dto.Lastname,
                dto.Gender
                ));

            _entities.SaveChanges();

            return CreatedAtAction(nameof(Find), new { email = dto.Email });
        }

        [HttpGet("{email}")]
        public ActionResult<PassengerRm> Find(string email)
        {
            var passenger = _entities.Passengers.FirstOrDefault(p => p.Email == email);

            if (passenger == null)
                return NotFound();

            var rm = new PassengerRm(
                passenger.Email,
                passenger.Firstname,
                passenger.Lastname,
                passenger.Gender
                );

            return Ok(rm);
        }
    }
}