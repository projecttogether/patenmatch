import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';

export interface TargetGroup {
  id: number;
  name: string;
}

/**
 * Provides access to the available target groups
 */
@Injectable({
  providedIn: 'root'
})
export class TargetGroupService {

  constructor(private http: HttpClient) { }

  /**
   * Finds all available target groups
   * @returns Target groups incl. their textual name
   */
  findAll(language = 'de') {
    return this.http.get<TargetGroup[]>(`${environment.API_URL}/v1/target_group`, {
      params: {
        language
      }
    });
  }
}
