import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

import { GeoPosition } from 'src/app/services/geo-position';
import { MatchQueryService, MatchResult } from 'src/app/services/match-query.service';

@Component({
  selector: 'app-match-query',
  templateUrl: './match-query.component.html',
  styleUrls: ['./match-query.component.scss']
})
export class MatchQueryComponent implements OnInit {
  matchResults$?: Observable<MatchResult[]>;

  form: FormGroup;

  constructor(private matchQueryService: MatchQueryService, formBuilder: FormBuilder) {
    this.form = formBuilder.group({
      firstName: new FormControl('', [Validators.required]),
      lastName: new FormControl('', [Validators.required]),
      latitude: new FormControl(0.0),
      longitude: new FormControl(0.0),
    })
  }

  ngOnInit(): void {
  }

  search() {
    if (this.form.invalid) {
      return;
    }

    const location: GeoPosition = {
      latitude: this.form.value.latitude,
      longitude: this.form.value.longitude,
    };

    this.matchResults$ = this.matchQueryService.getMatchResults(this.form.value.firstName, this.form.value.lastName, location, 0);
  }
}
