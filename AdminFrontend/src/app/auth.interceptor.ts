import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { AuthStore } from './stores/auth.store';

/**
 * Appends the access token to all HTTP requests by
 * intercepting HTTP requests
 */
@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(private authStore: AuthStore, private router: Router) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const apiKey = this.authStore.ApiKey;
    if (apiKey) {
      request = request.clone({
        setHeaders: {
          API_KEY: apiKey,
        }
      });
    }

    return next.handle(request).pipe(
      catchError(err => {
        if (err instanceof HttpErrorResponse) {
          if (err.status === 401 && !request.url.endsWith('/auth/verify')) { // Unauthorized
            this.router.navigateByUrl('/login');
          }
        }

        return throwError(err);
      })
    );
  }
}
