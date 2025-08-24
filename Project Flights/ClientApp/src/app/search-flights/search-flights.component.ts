import { Component, OnInit } from '@angular/core';
import { Time } from '@angular/common';
import { FlightService } from './../api/services/flight.service';
import { FlightRm } from '../api/models';
import { NonNullableFormBuilder } from '@angular/forms';
import { __param, __values } from 'tslib';
import { searchFlight$Plain } from '../api/fn/flight/search-flight-plain';
import { SearchFlight$Params } from '../api/fn/flight/search-flight';

@Component({
  selector: 'app-search-flights',
  templateUrl: './search-flights.component.html',
  styleUrls: ['./search-flights.component.css']
})
export class SearchFlightsComponent implements OnInit {



  searchFl: FlightRm[] = []
  constructor(private flightService: FlightService,
    private fb: NonNullableFormBuilder) { }

  searchForm = this.fb.group({
    
    fromDate: [''],
    toDate: [''],
    from: [''],
    destination: [''],
    numberofPassengers: [1]
  })



  ngOnInit(): void {
    this.search();
  }


  search() {
    this.flightService.searchFlight(this.searchForm.value)
      .subscribe(response => this.searchFl = response,
        this.handleError)
  }
  
  private handleError(err: any) {
    console.log("Response Error. Status: ", err.status)
    console.log("Response Error. Status Text: ", err.statusText)
    console.log(err)

  }


}
