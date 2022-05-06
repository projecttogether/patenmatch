import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

import { Organization } from './organization';
import { GeoPosition } from './geo-position';

/**
 * Provides access to the system's organizations
 */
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
   * Returns a specific organization by its ID
   * @returns observable organization you looked for
   */
  findById(id: string) {
    return this.http.get<Organization>(`${environment.API_URL}/v1/organization/${id}`);
  }

  /**
   * Creates a new organization
   * @param name Organization name
   * @param email E-Mail
   * @param purposes List of purposes
   * @param location Geo location
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @returns Observable organization
   */
  create(name: string, email: string, purposes: number[], location: GeoPosition, maxDistance: number, capacity: number) {
    return this.http.post<Organization>(`${environment.API_URL}/v1/organization`, {
      name,
      email,
      provided_purposes: purposes,
      location,
      max_distance: maxDistance,
      capacity,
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

  /**
   * Updates the organization by replacing all its data
   * @param id Organization id
   * @param name Organization name
   * @param email E-Mail
   * @param purposes List of purposes
   * @param location Geo location
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @returns Observable changed organization
   */
  update(id: string, name: string, email: string, purposes: number[], location: GeoPosition, maxDistance: number, capacity: number) {
    return this.http.put<Organization>(`${environment.API_URL}/v1/organization/${id}`, {
      name,
      email,
      provided_purposes: purposes,
      location,
      max_distance: maxDistance,
      capacity,
    });
  }
}
