import { Injectable } from "@angular/core";

@Injectable({
  providedIn: 'root'
})
export class AuthStore {
  private apiKey?: string;

  /** Stores the `apiKey` */
  storeApiKey(apiKey: string) {
    this.apiKey = apiKey;
  }

  /** Deletes the api key */
  clearApiKey() {
    this.apiKey = undefined;
  }

  /** Returns the currently stored API key. May be undefined. */
  get ApiKey() {
    return this.apiKey;
  }

  /** Checks whether we're currently logged in */
  get LoggedIn() {
    return this.apiKey != undefined;
  }
}
