import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { from, mergeMap, of } from 'rxjs';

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
   * @param enabledNewcomer Whether the organization is enabled for newcomer matching
   * @param enabledLocals Whether the organization is enabled for local matching
   * @param name Organization name
   * @param email E-Mail
   * @param websiteUrl Website URL
   * @param targetGroups List of target groups
   * @param address Address
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @param infoText Text that describes the organization
   * @returns Observable organization
   */
  create(enabledNewcomer: boolean, enabledLocals: boolean, name: string, email: string, websiteUrl: string,
    targetGroups: number[], address: string, maxDistance: number, capacity: number, infoText: string, logoBlob?: Blob) {

    const logoDataBase64$ = logoBlob ? from(this.blobToBase64(logoBlob)) : of(undefined as unknown);

    return logoDataBase64$.pipe(
      mergeMap(logoDataBase64 => this.http.post<Organization>(`${environment.API_URL}/v1/organization`, {
      enabled_newcomer: enabledNewcomer,
      enabled_locals: enabledLocals,
      name,
      email,
      website_url: websiteUrl,
      target_groups: targetGroups,
      address,
      max_distance: maxDistance,
      capacity,
      info_text: infoText,
      logo_data: logoDataBase64,
    })));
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
   * @param enabledNewcomer Whether the organization is enabled for newcomer matching
   * @param enabledLocals Whether the organization is enabled for local matching
   * @param name Organization name
   * @param email E-Mail
   * @param websiteUrl Website URL
   * @param targetGroups List of target groups
   * @param address Address
   * @param maxDistance Maximum distance in km
   * @param capacity Organization capacity
   * @param infoText Text that describes the organization
   * @returns Observable changed organization
   */
  update(id: string, enabledNewcomer: boolean, enabledLocals: boolean, name: string, email: string, websiteUrl: string,
    targetGroups: number[], address: string, maxDistance: number, capacity: number, infoText: string, logoBlob?: Blob) {

    const logoDataBase64$ = logoBlob ? from(this.blobToBase64(logoBlob)) : of(undefined as unknown);

    return logoDataBase64$.pipe(
      mergeMap(logoDataBase64 => this.http.put<Organization>(`${environment.API_URL}/v1/organization/${id}`, {
        enabled_newcomer: enabledNewcomer,
        enabled_locals: enabledLocals,
        name,
        email,
        website_url: websiteUrl,
        target_groups: targetGroups,
        address,
        max_distance: maxDistance,
        capacity,
        info_text: infoText,
        logo_data: logoDataBase64,
      })));
  }

  private blobToBase64(blob: Blob) {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(blob);
      reader.onload = () => resolve((reader.result as string).replace('data:', '').replace(/^.+,/, ''));
      reader.onerror = reject;
    });
  }
}
