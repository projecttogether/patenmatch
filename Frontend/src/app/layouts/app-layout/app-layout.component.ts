import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

import { AuthStore } from 'src/app/stores/auth.store';

@Component({
  selector: 'app-app-layout',
  templateUrl: './app-layout.component.html',
  styleUrls: ['./app-layout.component.scss']
})
export class AppLayoutComponent implements OnInit {

  constructor(private authStore: AuthStore, private router: Router) { }

  ngOnInit(): void {
  }

  logout() {
    this.authStore.clearApiKey();

    this.router.navigateByUrl('/login');
  }

}
