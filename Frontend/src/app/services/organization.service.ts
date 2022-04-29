import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

export interface Organization {
  id: string;
  name: string;
  email: string;
  location: {
    latitude: number;
    longitude: number;
  };
  capacity: number;
}

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {

  constructor(private http: HttpClient) { }

  findAll() {
    return this.http.get<Organization[]>(`${environment.API_URL}/v1/organization`);
  }
}
