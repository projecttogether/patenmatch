import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(private http: HttpClient) { }

  /**
   * Asynchronously verifies authentication credentials
   * @returns true if sucessfully authenticated, false otherwise
   */
  verifyAuth() {
    return new Promise<boolean>((resolve, reject) => {
      this.http.get(`${environment.API_URL}/v1/auth/verify`).subscribe(
        () => resolve(true),
        (err) => {
          if (err instanceof HttpErrorResponse && err.status === 401) {
            return resolve(false);
          }
          return reject(err);
        });
    });
  }
}
