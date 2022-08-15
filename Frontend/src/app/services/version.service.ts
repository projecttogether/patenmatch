import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class VersionService {

  constructor(private http: HttpClient) { }

  /**
   * Returns the backend API version
   * @returns Backend api version (e.g. 1.0.0)
   */
  getVersion() {
    return this.http.get(`${environment.API_URL}/v1/version`, {
      responseType: 'text'
    });
  }
}
