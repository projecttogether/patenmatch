import { Component, Input, OnInit } from '@angular/core';
import { EMPTY, Observable, Subject } from 'rxjs';

import { MatchStat, NotContactedEntry, QaService } from 'src/app/services/qa.service';

@Component({
  selector: 'app-qa-not-contacted-details',
  templateUrl: './qa-not-contacted-details.component.html',
  styleUrls: ['./qa-not-contacted-details.component.scss']
})
export class QaNotContactedDetailsComponent implements OnInit {
  entry?: NotContactedEntry;

  show = false;

  matches$: Observable<MatchStat[]> = EMPTY;

  matches = [
    { date: new Date(), resolved: false },
    { date: new Date('2022-09-27 18:00'), resolved: true },
    { date: new Date('2022-03-17 12:00'), resolved: true },
  ]

  markedResolved = new Subject<void>();

  constructor(private qaService: QaService) { }

  ngOnInit(): void {
  }

  loadAndShow(entry: NotContactedEntry) {
    this.entry = entry;

    if (entry) {
      this.matches$ = this.qaService.getNotContactedByOrganization(this.entry.organization_id);
    }
  }

  markAllAsResolved() {
    if (!this.entry) {
      return;
    }

    this.qaService.markNotContactedAsResolved(this.entry.organization_id).subscribe(() => {
      this.show = false;

      this.markedResolved.next();
    });
  }
}
