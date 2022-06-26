import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

import { GeoPosition } from 'src/app/services/geo-position';
import { MatchQuery, MatchQueryService, MatchResult } from 'src/app/services/match-query.service';
import { PurposeItem, PurposeService } from 'src/app/services/purpose.service';

enum QueryType {
  OnlyResults,
  FullWorkflow,
}

@Component({
  selector: 'app-match-query',
  templateUrl: './match-query.component.html',
  styleUrls: ['./match-query.component.scss']
})
export class MatchQueryComponent implements OnInit {
  matchResults$?: Observable<MatchResult[]>;
  purposes$?: Observable<PurposeItem[]>;
  showSuccessfullySent = false;

  form: UntypedFormGroup;

  // Expose enum to template
  QueryType = QueryType;

  constructor(private matchQueryService: MatchQueryService, private purposeService: PurposeService, formBuilder: UntypedFormBuilder) {
    this.form = formBuilder.group({
      queryType: new UntypedFormControl(QueryType.OnlyResults, [Validators.required]),
      firstName: new UntypedFormControl('Max', [Validators.required]),
      lastName: new UntypedFormControl('Mustermann', [Validators.required]),
      email: new UntypedFormControl('test@example.com', [Validators.required, Validators.email]),
      address: new UntypedFormControl(''),
      latitude: new UntypedFormControl(0.0, [Validators.min(-90), Validators.max(90)]),
      longitude: new UntypedFormControl(0.0, [Validators.min(-180), Validators.max(180)]),
      purpose: new UntypedFormControl(0, [Validators.required]),
      language: new UntypedFormControl('de', [Validators.required]),
    })
  }

  ngOnInit(): void {
    this.purposes$ = this.purposeService.findAll();
  }

  search() {
    this.showSuccessfullySent = false;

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

    const matchQuery: MatchQuery = {
      firstName: this.form.value.firstName,
      lastName: this.form.value.lastName,
      email: this.form.value.email,
      geo_position: location,
      postal_address: address,
      purpose: this.form.value.purpose,
      language: this.form.value.language,
    };

    if (this.form.value.queryType == QueryType.OnlyResults) {
      this.matchResults$ = this.matchQueryService.getMatchResults(matchQuery);
    } else if (this.form.value.queryType == QueryType.FullWorkflow) {
      this.matchResults$ = undefined;
      this.matchQueryService.doMatchProcess(matchQuery).subscribe(() => this.showSuccessfullySent = true);
    }
  }
}
