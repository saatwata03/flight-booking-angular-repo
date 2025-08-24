using Project_Flights.Domain.Errors;

namespace Project_Flights.Domain.Entities
{
    public class Flight
       
    {

        
        public Guid Id { get; set; }
        public string Airline { get; set; }
        public string Price { get; set; }
        public TimePlace Departure { get; set; }
        public TimePlace Arrival { get; set; }
        public int RemainingNoOfSeats { get; set; }

        public IList<Booking> Bookings = new List<Booking>();

        public Flight() { }

        public Flight
        (
            Guid id,
            string airline,
            string price,
            TimePlace departure,
            TimePlace arrival,
            int remainingNoOfSeats
        )
        {
            Id = id;
            Airline = airline;
            Price = price;
            Departure = departure;
            Arrival = arrival;
            RemainingNoOfSeats = remainingNoOfSeats;
        }



        

        public object? MakeBooking(string PassengerEmail, byte NumberofSeats)
        {
            var flight = this;
            if (flight.RemainingNoOfSeats < NumberofSeats)
            {
                return new OverbookError();
            }


            flight.Bookings.Add(
                new Booking(
                    PassengerEmail,
                    NumberofSeats)
            );

            flight.RemainingNoOfSeats -= NumberofSeats;
            return null;
        }

        public object? CancelBooking(string passengerEmail, byte numberofSeats)
        {
            var booking = Bookings.FirstOrDefault(b => numberofSeats == b.NumberofSeats
            && passengerEmail.ToLower() == b.Passengeremail.ToLower());

            if (booking == null)
            {
                return new NotFoundError();
            }

            Bookings.Remove(booking);
            RemainingNoOfSeats += booking.NumberofSeats;

            return null;
        }
    }


}
