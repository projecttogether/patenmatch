import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

import { GeoPosition } from 'src/app/services/geo-position';
import { MatchQuery, MatchQueryService, MatchResult } from 'src/app/services/match-query.service';
import { TargetGroup, TargetGroupService } from 'src/app/services/target-group.service';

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
  targetGroups$?: Observable<TargetGroup[]>;
  showSuccessfullySent = false;

  form: UntypedFormGroup;

  // Expose enum to template
  QueryType = QueryType;

  constructor(private matchQueryService: MatchQueryService, private targetGroupService: TargetGroupService, formBuilder: UntypedFormBuilder) {
    this.form = formBuilder.group({
      queryType: new UntypedFormControl(QueryType.OnlyResults, [Validators.required]),
      firstName: new UntypedFormControl('Max', [Validators.required]),
      lastName: new UntypedFormControl('Mustermann', [Validators.required]),
      email: new UntypedFormControl('test@example.com', [Validators.required, Validators.email]),
      address: new UntypedFormControl(''),
      targetGroup: new UntypedFormControl(0, [Validators.required]),
      language: new UntypedFormControl('de', [Validators.required]),
    })
  }

  ngOnInit(): void {
    this.targetGroups$ = this.targetGroupService.findAll();
  }

  search() {
    this.showSuccessfullySent = false;

    if (this.form.invalid) {
      return;
    }

    const matchQuery: MatchQuery = {
      firstName: this.form.value.firstName,
      lastName: this.form.value.lastName,
      email: this.form.value.email,
      postal_address: this.form.value.address,
      tartet_group: this.form.value.targetGroup,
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
