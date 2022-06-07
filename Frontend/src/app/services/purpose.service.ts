import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

export interface PurposeItem {
  id: number;
  name: string;
}

/**
 * Provides access to the available purposes
 */
@Injectable({
  providedIn: 'root'
})
export class PurposeService {

  constructor(private http: HttpClient) { }

  /**
   * Finds all available purposes
   * @returns Purposes incl. their textual name
   */
  findAll(language = 'de') {
    return this.http.get<PurposeItem[]>(`${environment.API_URL}/v1/purpose`, {
      params: {
        language
      }
    });
  }
}
