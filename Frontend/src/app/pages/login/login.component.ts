import { Component, OnInit } from '@angular/core';

import { AuthStore } from 'src/app/stores/auth.store';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {

  constructor(private authStore: AuthStore) { }

  ngOnInit(): void {
  }

  login(apiKey: string) {
    this.authStore.storeApiKey(apiKey);
  }
}
