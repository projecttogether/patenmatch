import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';

import { OrganizationService } from 'src/app/services/organization.service';
import { Organization } from 'src/app/services/organization';
import { PromptResult, PromptService } from 'src/app/services/prompt.service';

@Component({
  selector: 'app-organizations',
  templateUrl: './organizations.component.html',
  styleUrls: ['./organizations.component.scss']
})
export class OrganizationsComponent implements OnInit {
  organizations$?: Observable<Organization[]>;

  constructor(private organizationService: OrganizationService, private promptService: PromptService) { }

  ngOnInit(): void {
    this.reloadList();
  }

  private reloadList() {
    this.organizations$ = this.organizationService.findAll();
  }

  async deleteOrganization(organization: Organization) {
    const result = await this.promptService.showPrompt('Bestätigung', 'Bist du dir sicher, dass du die Organisation löschen möchtest?');
    if (result == PromptResult.Button1) {
      this.organizationService.delete(organization.id).subscribe(() => this.reloadList());
    }
  }

}
