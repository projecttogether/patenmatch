import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

export interface QaProcessStats {
  num_emails_sent: number;
  num_processed: number;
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
}
