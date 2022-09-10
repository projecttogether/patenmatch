import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

import { Organization } from './organization';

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
   * @param enabled Whether the organization is enabled
   * @param name Organization name
   * @param email E-Mail
   * @param targetGroups List of target groups
   * @param address Address
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @returns Observable organization
   */
  create(enabled: boolean, name: string, email: string, targetGroups: number[], address: string, maxDistance: number, capacity: number) {
    return this.http.post<Organization>(`${environment.API_URL}/v1/organization`, {
      enabled,
      name,
      email,
      target_groups: targetGroups,
      address,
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
   * @param enabled Whether the organization is enabled
   * @param name Organization name
   * @param email E-Mail
   * @param targetGroups List of target groups
   * @param address Address
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @returns Observable changed organization
   */
  update(id: string, enabled: boolean, name: string, email: string, targetGroups: number[], address: string, maxDistance: number, capacity: number) {
    return this.http.put<Organization>(`${environment.API_URL}/v1/organization/${id}`, {
      enabled,
      name,
      email,
      target_groups: targetGroups,
      address,
      max_distance: maxDistance,
      capacity,
    });
  }
}
