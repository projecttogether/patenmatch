import { Component, Directive, ElementRef, OnInit, QueryList, ViewChildren, Input, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';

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
  form: UntypedFormGroup;

  purposes$?: Observable<PurposeItem[]>;

  changedOrganizationId?: string;

  @ViewChildren(PurposeCheckboxDirective)
  private purposesCheckboxes!: QueryList<PurposeCheckboxDirective>;

  constructor(private purposeService: PurposeService, private organizationService: OrganizationService,
    private router: Router, private activatedRoute: ActivatedRoute, formBuilder: UntypedFormBuilder,
    private changeDetector: ChangeDetectorRef) {

    this.form = formBuilder.group({
      name: new UntypedFormControl('', [Validators.required]),
      email: new UntypedFormControl('', [Validators.required, Validators.email]),
      address: new UntypedFormControl(''),
      maxDistance: new UntypedFormControl(0.0),
      capacity: new UntypedFormControl(0, [Validators.required]),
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
        address: organization.address,
        maxDistance: organization.max_distance,
        capacity: organization.capacity,
      });

      if (organization.address == null) {
        this.form.controls['address'].disable();
        this.form.controls['maxDistance'].disable();
      }

      this.setSelectedPurposes(organization.provided_purposes);
    });
  }

  save() {
    const purposes = this.getSelectedPurposes();

    let address = this.form.value.address;
    let maxDistance = this.form.value.maxDistance;
    if (this.GloballyActive) {
      address = null;
      maxDistance = null;
    }

    // Manually validate address and maxDistance if it's a local organization
    if (!this.GloballyActive && (!address || !maxDistance)) {
      return;
    }

    if (this.changedOrganizationId === undefined) {
      this.organizationService.create(this.form.value.name, this.form.value.email, purposes, address,
        maxDistance, this.form.value.capacity).subscribe(() => {
        this.router.navigateByUrl('/organizations');
      });
    } else {
      this.organizationService.update(this.changedOrganizationId, this.form.value.name, this.form.value.email,
        purposes, address, maxDistance, this.form.value.capacity).subscribe(() => {
        this.router.navigateByUrl('/organizations');
      });
    }
  }

  changedGloballyActive() {
    const addressControl = this.form.controls['address'];
    const maxDistanceControl = this.form.controls['maxDistance'];
    if (addressControl.enabled) {
      addressControl.disable();
      maxDistanceControl.disable();
      addressControl.reset();
      maxDistanceControl.reset();
    } else {
      addressControl.enable();
      maxDistanceControl.enable();
    }
  }

  get GloballyActive() {
    return !this.form.controls['address'].enabled;
  }
}
