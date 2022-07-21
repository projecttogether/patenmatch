import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

import { GeoPosition } from './geo-position';
import { Organization } from './organization';

export interface MatchQuery {
  firstName: string;
  lastName: string;
  email: string;
  geo_position: GeoPosition|null;
  postal_address: string|null;
  tartet_group: number;
  language: string;
}

export interface MatchResult {
  organization: Organization;
  score: number;
}

@Injectable({
  providedIn: 'root'
})
export class MatchQueryService {

  constructor(private http: HttpClient) { }

  /**
   * Returns the results for a match query
   */
  getMatchResults(matchQuery: MatchQuery) {
    return this.http.post<MatchResult[]>(`${environment.API_URL}/v1/match_query/result`, {
      first_name: matchQuery.firstName,
      last_name: matchQuery.lastName,
      email: matchQuery.email,
      geo_position: matchQuery.geo_position,
      postal_address: matchQuery.postal_address,
      target_group: matchQuery.tartet_group,
      language: matchQuery.language,
      integration_name: 'admin-frontend',
      integration_url: window.location.href,
      accept_privacy_policy: true
    });
  }

  /**
   * Starts the full match workflow (incl. sending emails)
   */
  doMatchProcess(matchQuery: MatchQuery) {
    return this.http.post<MatchResult[]>(`${environment.API_URL}/v1/match_query`, {
      first_name: matchQuery.firstName,
      last_name: matchQuery.lastName,
      email: matchQuery.email,
      geo_position: matchQuery.geo_position,
      postal_address: matchQuery.postal_address,
      target_group: matchQuery.tartet_group,
      language: matchQuery.language,
      integration_name: 'admin-frontend',
      integration_url: window.location.href,
      accept_privacy_policy: true
    }, {
      params: {
        redirect_url: window.location.href,
      }
    });
  }
}
