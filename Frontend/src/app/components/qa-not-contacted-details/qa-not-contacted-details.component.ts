import { Component, Input, OnInit } from '@angular/core';

import { NotContactedEntry } from 'src/app/services/qa.service';

@Component({
  selector: 'app-qa-not-contacted-details',
  templateUrl: './qa-not-contacted-details.component.html',
  styleUrls: ['./qa-not-contacted-details.component.scss']
})
export class QaNotContactedDetailsComponent implements OnInit {
  @Input()
  entry?: NotContactedEntry;

  @Input()
  show = false;

  matches = [
    { date: new Date(), resolved: false },
    { date: new Date('2022-09-27 18:00'), resolved: true },
    { date: new Date('2022-03-17 12:00'), resolved: true },
  ]

  constructor() { }

  ngOnInit(): void {
  }

}
