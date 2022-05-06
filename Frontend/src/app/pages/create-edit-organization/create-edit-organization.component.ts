import { Component, Directive, ElementRef, OnInit, QueryList, ViewChildren, Input, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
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

  set Checked(value) {
    this.hostElement.nativeElement.checked = value;
  }
}

@Component({
  selector: 'app-create-edit-organization',
  templateUrl: './create-edit-organization.component.html',
  styleUrls: ['./create-edit-organization.component.scss']
})
export class CreateEditOrganizationComponent implements OnInit, AfterViewInit {
  form: FormGroup;

  purposes$?: Observable<PurposeItem[]>;

  changedOrganizationId?: string;

  @ViewChildren(PurposeCheckboxDirective)
  private purposesCheckboxes!: QueryList<PurposeCheckboxDirective>;

  constructor(private purposeService: PurposeService, private organizationService: OrganizationService,
    private router: Router, private activatedRoute: ActivatedRoute, formBuilder: FormBuilder,
    private changeDetector: ChangeDetectorRef) {

    this.form = formBuilder.group({
      name: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.required, Validators.email]),
      latitude: new FormControl(0.0, [Validators.required]),
      longitude: new FormControl(0.0, [Validators.required]),
      maxDistance: new FormControl(0.0, [Validators.required]),
      capacity: new FormControl(0, [Validators.required]),
    });
  }

  ngOnInit(): void {
    this.purposes$ = this.purposeService.findAll();
  }

  ngAfterViewInit() {
    this.activatedRoute.params.subscribe(params => {
      this.changedOrganizationId = params['id'];
      this.changeDetector.detectChanges(); // Run change detector to mitigate ExpressionChangedAfterItHasBeenCheckedError

      if (this.changedOrganizationId !== undefined) {
        this.loadOrganization(this.changedOrganizationId);
      }
    });
  }

  private getSelectedPurposes() {
    return this.purposesCheckboxes?.filter(item => item.Checked)
                                   .map(item => item.id);
  }

  private setSelectedPurposes(purposes: number[]) {
    this.purposesCheckboxes?.filter(checkbox => purposes.includes(checkbox.id))
                            .forEach(checkbox => checkbox.Checked = true);
  }

  isEditing() {
    return this.changedOrganizationId != undefined;
  }

  private loadOrganization(id: string){
    this.organizationService.findById(id).subscribe(organization => {
      this.form.setValue({
        name: organization.name,
        email: organization.email,
        latitude: organization.location.latitude,
        longitude: organization.location.longitude,
        maxDistance: organization.max_distance,
        capacity: organization.capacity,
      });

      this.setSelectedPurposes(organization.provided_purposes);
    });
  }

  save() {
    const purposes = this.getSelectedPurposes();
    const location: GeoPosition = {
      latitude: this.form.value.latitude,
      longitude: this.form.value.longitude
    };

    if (this.changedOrganizationId === undefined) {
      this.organizationService.create(this.form.value.name, this.form.value.email, purposes, location,
        this.form.value.maxDistance, this.form.value.capacity).subscribe(() => {
        this.router.navigateByUrl('/organizations');
      });
    } else {
      this.organizationService.update(this.changedOrganizationId, this.form.value.name, this.form.value.email,
        purposes, location, this.form.value.maxDistance, this.form.value.capacity).subscribe(() => {
        this.router.navigateByUrl('/organizations');
      });
    }
  }
}
