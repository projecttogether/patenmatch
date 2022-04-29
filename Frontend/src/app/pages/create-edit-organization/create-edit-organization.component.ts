import { Component, Directive, ElementRef, OnInit, QueryList, ViewChildren, Input } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';

import { GeoPosition } from 'src/app/services/geo-position';
import { OrganizationService } from 'src/app/services/organization.service';
import { PurposeItem, PurposeService } from 'src/app/services/purpose.service';

@Directive({
  selector: '[app-purpose-checkbox]',
})
export class PurposeCheckboxDirective {
  @Input()
  id!: number;

  constructor(private hostElement: ElementRef<HTMLInputElement>) {
  }

  get Checked() {
    return this.hostElement.nativeElement.checked;
  }
}

@Component({
  selector: 'app-create-edit-organization',
  templateUrl: './create-edit-organization.component.html',
  styleUrls: ['./create-edit-organization.component.scss']
})
export class CreateEditOrganizationComponent implements OnInit {
  form: FormGroup;

  purposes$?: Observable<PurposeItem[]>;

  @ViewChildren(PurposeCheckboxDirective)
  private purposesCheckboxes!: QueryList<PurposeCheckboxDirective>;

  constructor(private purposeService: PurposeService, private organizationService: OrganizationService,
    private router: Router, formBuilder: FormBuilder) {

    this.form = formBuilder.group({
      name: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.required, Validators.email]),
      latitude: new FormControl(0.0, [Validators.required]),
      longitude: new FormControl(0.0, [Validators.required]),
      capacity: new FormControl(0, [Validators.required]),
    });
  }

  ngOnInit(): void {
    this.purposes$ = this.purposeService.findAll();
  }

  private getSelectedPurposes() {
    return this.purposesCheckboxes?.filter(item => item.Checked)
                                   .map(item => item.id);
  }

  save() {
    const purposes = this.getSelectedPurposes();
    const location: GeoPosition = {
      latitude: this.form.value.latitude,
      longitude: this.form.value.longitude
    };

    this.organizationService.create(this.form.value.name, this.form.value.email, purposes, location).subscribe(() => {
      this.router.navigateByUrl('/organizations');
    });
  }
}
