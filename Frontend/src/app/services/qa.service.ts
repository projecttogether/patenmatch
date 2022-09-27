import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { of } from 'rxjs';

import { environment } from 'src/environments/environment';

export interface QaProcessStats {
  num_emails_sent: number;
  num_processed: number;
}

export interface NotContactedEntry {
  date: Date;
  organization_name: string;
  amount_open: number;
  amount_overall: number;
}

@Injectable({
  providedIn: 'root'
})
export class QaService {

  constructor(private http: HttpClient) { }

  /**
   * Launches the QA process
   * @returns the process result report
   */
  launchProcess() {
    return this.http.post<QaProcessStats>(`${environment.API_URL}/v1/qa/launch_process`, null);
  }

  getNonContactedList() {
    return of<NotContactedEntry[]>([
      { date: new Date(), organization_name: 'ProjectTogether', amount_open: 1, amount_overall: 3 },
      { date: new Date(), organization_name: 'Patenmatch', amount_open: 1, amount_overall: 3 },
    ]);
  }

}
