import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

import { GeoPosition } from 'src/app/services/geo-position';
import { MatchQueryService, MatchResult } from 'src/app/services/match-query.service';
import { PurposeItem, PurposeService } from 'src/app/services/purpose.service';

@Component({
  selector: 'app-match-query',
  templateUrl: './match-query.component.html',
  styleUrls: ['./match-query.component.scss']
})
export class MatchQueryComponent implements OnInit {
  matchResults$?: Observable<MatchResult[]>;
  purposes$?: Observable<PurposeItem[]>;

  form: FormGroup;

  constructor(private matchQueryService: MatchQueryService, private purposeService: PurposeService, formBuilder: FormBuilder) {
    this.form = formBuilder.group({
      firstName: new FormControl('Max', [Validators.required]),
      lastName: new FormControl('Mustermann', [Validators.required]),
      email: new FormControl('test@example.com', [Validators.required, Validators.email]),
      address: new FormControl(''),
      latitude: new FormControl(0.0, [Validators.min(-90), Validators.max(90)]),
      longitude: new FormControl(0.0, [Validators.min(-180), Validators.max(180)]),
      purpose: new FormControl(0, [Validators.required]),
    })
  }

  ngOnInit(): void {
    this.purposes$ = this.purposeService.findAll();
  }

  search() {
    if (this.form.invalid) {
      return;
    }

    // Prefer address if available
    let address: string|null = null;
    let location: GeoPosition|null = null;
    if (this.form.value.address != '') {
      address = this.form.value.address;
    } else {
      location = {
        latitude: this.form.value.latitude,
        longitude: this.form.value.longitude,
      };
    }

    this.matchResults$ = this.matchQueryService.getMatchResults(this.form.value.firstName, this.form.value.lastName, this.form.value.email,
      location, address, this.form.value.purpose);
  }
}
