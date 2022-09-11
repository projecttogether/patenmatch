import { Component, OnInit } from '@angular/core';
import { EMPTY, Observable } from 'rxjs';

import { QaProcessStats, QaService } from 'src/app/services/qa.service';

@Component({
  selector: 'app-qa-process',
  templateUrl: './qa-process.component.html',
  styleUrls: ['./qa-process.component.scss']
})
export class QaProcessComponent implements OnInit {
  stats$: Observable<QaProcessStats> = EMPTY;

  constructor(private qaService: QaService) { }

  ngOnInit(): void {
  }

  launchProcess() {
    this.stats$ = EMPTY;
    this.stats$ = this.qaService.launchProcess();
  }

}
