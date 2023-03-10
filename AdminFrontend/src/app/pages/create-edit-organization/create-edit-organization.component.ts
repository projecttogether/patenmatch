import { Component, Directive, ElementRef, QueryList, ViewChildren, Input, AfterViewInit, ChangeDetectorRef, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';

import { OrganizationService } from 'src/app/services/organization.service';
import { TargetGroup, TargetGroupService } from 'src/app/services/target-group.service';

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
export class CreateEditOrganizationComponent implements AfterViewInit {
  form: FormGroup;
  loading = false;

  targetGroups?: TargetGroup[];

  changedOrganizationId?: string;

  @ViewChildren(PurposeCheckboxDirective)
  private targetGroupsCheckboxes!: QueryList<PurposeCheckboxDirective>;

  @ViewChild('logoUpload')
  private logoUploadElement!: ElementRef<HTMLInputElement>;

  logoUrl?: SafeUrl|string;

  constructor(private targetGroupService: TargetGroupService, private organizationService: OrganizationService,
    private router: Router, private activatedRoute: ActivatedRoute, formBuilder: FormBuilder,
    private changeDetector: ChangeDetectorRef, private sanitizer: DomSanitizer) {

    this.form = formBuilder.group({
      enabledNewcomer: new FormControl(false, [Validators.required]),
      enabledLocals: new FormControl(false, [Validators.required]),
      name: new FormControl('', [Validators.required]),
      email: new FormControl('', [Validators.required, Validators.email]),
      websiteUrl: new FormControl(''),
      address: new FormControl(''),
      maxDistance: new FormControl(0.0),
      capacity: new FormControl(1, [Validators.required]),
      infoText: new FormControl('', [Validators.maxLength(700)]),
    });
  }

  ngAfterViewInit() {
    this.activatedRoute.params.subscribe(params => {
      this.changedOrganizationId = params['id'];
      this.changeDetector.detectChanges(); // Run change detector to mitigate ExpressionChangedAfterItHasBeenCheckedError

      this.targetGroupService.findAll().subscribe(targetGroups => {
        this.targetGroups = targetGroups;
        if (this.changedOrganizationId !== undefined) {
          this.loadOrganization(this.changedOrganizationId);
        }
      });
    });
  }

  private getSelectedTargetGroups() {
    return this.targetGroupsCheckboxes?.filter(item => item.Checked)
                                   .map(item => item.id);
  }

  private setSelectedTargetGroups(targetGroups: number[]) {
    this.targetGroupsCheckboxes?.filter(checkbox => targetGroups.includes(checkbox.id))
                            .forEach(checkbox => checkbox.Checked = true);
  }

  isEditing() {
    return this.changedOrganizationId != undefined;
  }

  private loadOrganization(id: string){
    this.organizationService.findById(id).subscribe(organization => {
      this.form.setValue({
        enabledNewcomer: organization.enabled_newcomer,
        enabledLocals: organization.enabled_locals,
        name: organization.name,
        email: organization.email,
        websiteUrl: organization.website_url,
        address: organization.address,
        maxDistance: organization.max_distance,
        capacity: organization.capacity,
        infoText: organization.info_text,
      });

      if (organization.address == null) {
        this.form.controls['address'].disable();
        this.form.controls['maxDistance'].disable();
      }

      this.setSelectedTargetGroups(organization.target_groups);
      this.logoUrl = organization.logo_url;
    });
  }

  save() {
    if (this.form.invalid) {
      alert('Ungültige Eingaben');
      return;
    }

    const targetGroups = this.getSelectedTargetGroups();

    let address = this.form.value.address;
    let maxDistance = this.form.value.maxDistance;
    if (this.GloballyActive) {
      address = null;
      maxDistance = null;
    }

    // Manually validate address and maxDistance if it's a local organization
    if (!this.GloballyActive && (address === null || maxDistance === null)) {
      return;
    }

    const logoBlob = this.logoUploadElement.nativeElement.files?.item(0) ?? undefined;

    this.loading = true;
    if (this.changedOrganizationId === undefined) {
      this.organizationService.create(this.form.value.enabledNewcomer, this.form.value.enabledLocals,
        this.form.value.name, this.form.value.email, this.form.value.websiteUrl, targetGroups,
        address, maxDistance, this.form.value.capacity, this.form.value.infoText, logoBlob).subscribe(() => {
        this.router.navigateByUrl('/organizations');
        this.loading = false;
      }, err => alert(JSON.stringify(err)));
    } else {
      this.organizationService.update(this.changedOrganizationId, this.form.value.enabledNewcomer,
        this.form.value.enabledLocals, this.form.value.name, this.form.value.email, this.form.value.websiteUrl,
        targetGroups, address, maxDistance, this.form.value.capacity, this.form.value.infoText, logoBlob).subscribe(() => {
        this.router.navigateByUrl('/organizations');
        this.loading = false;
      }, err => alert(JSON.stringify(err)));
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

  updateLogoPreview() {
    const blob = this.logoUploadElement.nativeElement.files?.item(0);
    if (!blob) {
      return;
    }

    this.logoUrl = this.sanitizer.bypassSecurityTrustUrl(URL.createObjectURL(blob));
  }
}
