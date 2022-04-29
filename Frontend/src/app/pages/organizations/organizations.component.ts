import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';

import { Organization, OrganizationService } from 'src/app/services/organization.service';

@Component({
  selector: 'app-organizations',
  templateUrl: './organizations.component.html',
  styleUrls: ['./organizations.component.scss']
})
export class OrganizationsComponent implements OnInit {
  organizations$?: Observable<Organization[]>;

  constructor(private organizationService: OrganizationService) { }

  ngOnInit(): void {
    this.organizations$ = this.organizationService.findAll();
  }

}
