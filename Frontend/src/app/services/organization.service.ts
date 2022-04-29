import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

import { Organization } from './organization';
import { GeoPosition } from './geo-position';

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {

  constructor(private http: HttpClient) { }

  /**
   * Returns all organizations
   * @returns Observable array of organizations
   */
  findAll() {
    return this.http.get<Organization[]>(`${environment.API_URL}/v1/organization`);
  }

  /**
   * Creates a new organization
   * @param name Organization name
   * @param email E-Mail
   * @param purposes List of purposes
   * @param location Geo location
   * @returns Observable organization
   */
  create(name: string, email: string, purposes: number[], location: GeoPosition) {
    return this.http.post(`${environment.API_URL}/v1/organization`, {
      name,
      email,
      provided_purposes: purposes,
      location,
    });
  }

  /**
   * Deletes an organization by its ID
   * @param organizationId Organization id
   * @returns Observable http result
   */
  delete(organizationId: string) {
    return this.http.delete<Organization[]>(`${environment.API_URL}/v1/organization/${organizationId}`);
  }
}
