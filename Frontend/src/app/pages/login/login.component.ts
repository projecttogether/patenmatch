import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { AuthService } from 'src/app/services/auth.service';
import { AuthStore } from 'src/app/stores/auth.store';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  incorrectCreds = false;

  constructor(private authStore: AuthStore, private authService: AuthService, private router: Router) { }

  ngOnInit(): void {
  }

  async login(apiKey: string) {
    this.authStore.storeApiKey(apiKey);

    if (await this.authService.verifyAuth()) {
      this.router.navigateByUrl('/dashboard');
    } else {
      this.incorrectCreds = true;
    }
  }
}
