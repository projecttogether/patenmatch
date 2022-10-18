import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { Observable } from 'rxjs';

import { QaNotContactedDetailsComponent } from 'src/app/components/qa-not-contacted-details/qa-not-contacted-details.component';
import { NotContactedEntry, QaService } from 'src/app/services/qa.service';

@Component({
  selector: 'app-qa-not-contacted',
  templateUrl: './qa-not-contacted.component.html',
  styleUrls: ['./qa-not-contacted.component.scss']
})
export class QaNotContactedComponent implements OnInit, AfterViewInit {
  @ViewChild(QaNotContactedDetailsComponent)
  private detailsModal!: QaNotContactedDetailsComponent;

  notContacted$?: Observable<NotContactedEntry[]>;

  constructor(private qaService: QaService) { }

  ngOnInit(): void {
    this.reload();
  }

  ngAfterViewInit() {
    this.detailsModal.markedResolved.subscribe(() => this.reload());
  }

  reload() {
    this.notContacted$ = this.qaService.getNotContactedList();
  }

  openDetails(entry: NotContactedEntry) {
    this.detailsModal.loadAndShow(entry);
    this.detailsModal.show = true;
  }

}
