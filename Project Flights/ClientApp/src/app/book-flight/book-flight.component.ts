import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FlightService } from './../api/services/flight.service';
import { BookPassengerDto, FlightRm } from '../api/models';
import { AuthService } from '../auth/auth.service';
import { FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-book-flight',
  templateUrl: './book-flight.component.html',
  styleUrls: ['./book-flight.component.css']
})
export class BookFlightComponent implements OnInit {

  constructor(private route: ActivatedRoute, private router: Router, private flightService: FlightService,
    private authservice: AuthService, 
    private fb: FormBuilder ) { }
  flightID: string = 'not loaded'
  flight: FlightRm = {}
  form = this.fb.group({
    number: [1, Validators.compose([Validators.required, Validators.min(1),Validators.max(254)])]
  })

  ngOnInit(): void {

    

    this.route.paramMap
      .subscribe(p => this.findFlight(p.get("flightID")))

  }
  private findFlight = (flightID : string | null) => {
    this.flightID = flightID ?? 'failed';

    this.flightService.findFlight({ id: this.flightID })
      .subscribe( flight => this.flight = flight,this.handleError)
  }

  private handleError = (err: any) => {
    if (err.status == 404) {
      alert("Flight Not Found!")
      this.router.navigate(['/search-flights'])
    }
    if (err.status == 409) {
      console.log("error:" + err);
      alert(JSON.parse(err.error).message)
    }
    console.log("Response Error. Status: ", err.status)
    console.log("Response Error. Status Text: ", err.statusText)
    console.log(err)

  }
  book() {
    console.log(`Booking ${this.form.get('number')?.value} passengers for the flight id: ${this.flight.id}`)

    const booking: BookPassengerDto = {
      flightID: this.flight.id,
      passengeremail: this.authservice.currentUser?.email,
      numberofSeats: this.form.get('number')!.value!
    }
    this.flightService.bookFlight({ body: booking })
      .subscribe(_ => this.router.navigate(['/my-bookings']),
       this.handleError)
    


  }
  get number() {
    return this.form.controls.number
  }

}
