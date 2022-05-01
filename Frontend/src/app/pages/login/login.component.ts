import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { AuthStore } from 'src/app/stores/auth.store';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {

  constructor(private authStore: AuthStore, private router: Router) { }

  ngOnInit(): void {
  }

  login(apiKey: string) {
    this.authStore.storeApiKey(apiKey);

    this.router.navigateByUrl('/dashboard');
  }
}
