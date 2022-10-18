import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of } from 'rxjs';

import { AuthStore } from 'src/app/stores/auth.store';
import { VersionService } from 'src/app/services/version.service';

@Component({
  selector: 'app-app-layout',
  templateUrl: './app-layout.component.html',
  styleUrls: ['./app-layout.component.scss']
})
export class AppLayoutComponent implements OnInit {
  version$: Observable<string> = of('');

  constructor(private authStore: AuthStore, private router: Router, private versionService: VersionService) { }

  ngOnInit(): void {
    this.version$ = this.versionService.getVersion();
  }

  logout() {
    this.authStore.clearApiKey();

    this.router.navigateByUrl('/login');
  }

}
