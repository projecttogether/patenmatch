import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

import { GeoPosition } from './geo-position';
import { Organization } from './organization';

export interface MatchResult {
  organization: Organization;
  score: number;
}

@Injectable({
  providedIn: 'root'
})
export class MatchQueryService {

  constructor(private http: HttpClient) { }

  getMatchResults(firstName: string, lastName: string, email: string, location: GeoPosition, purpose: number) {
    return this.http.post<MatchResult[]>(`${environment.API_URL}/v1/matchquery/result`, {
      first_name: firstName,
      last_name: lastName,
      email,
      location,
      purpose,
    });
  }
}
