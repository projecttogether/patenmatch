import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

export interface QaProcessStats {
  num_emails_sent: number;
  num_processed: number;
}

export interface NotContactedEntry {
  last_match_date: Date;
  organization_id: string;
  organization_name: string;
  num_open: number;
  num_total: number;
}

export interface MatchStat {
  created_at: Date;
  qa_resolved: boolean;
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

  /**
   * Retrieves the list of non-contacted entries
   * @returns List of non-contacted entries
   */
  getNotContactedList() {
    return this.http.get<NotContactedEntry[]>(`${environment.API_URL}/v1/qa/not_contacted`);
  }

  /**
   * Returns non-contacted match stats by their organization
   * @param organizationId Organization id
   * @returns List of not-contacted match stats
   */
  getNotContactedByOrganization(organizationId: string) {
    return this.http.get<MatchStat[]>(`${environment.API_URL}/v1/qa/not_contacted/${organizationId}`);
  }

  /**
   * Marks all non-contacted match stats as resolved for an organization
   * @param organizationId Organization id
   */
  markNotContactedAsResolved(organizationId: string) {
    return this.http.put(`${environment.API_URL}/v1/qa/not_contacted/${organizationId}/resolve`, null);
  }

}
