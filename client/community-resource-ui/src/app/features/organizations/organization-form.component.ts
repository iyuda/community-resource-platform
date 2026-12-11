import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import {
  CreateOrganizationRequest,
  Organization,
  UpdateOrganizationRequest
} from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import {
  getErrorStatus,
  getProblemDetails,
  getProblemMessage
} from '../../core/utils/problem-details';

type OrganizationField = keyof UpdateOrganizationRequest;
type OrganizationFormControls = {
  [Field in OrganizationField]: FormControl<string>;
};

@Component({
  selector: 'app-organization-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './organization-form.component.html',
  styleUrl: './organization-form.component.scss'
})
export class OrganizationFormComponent implements OnInit {
  private readonly api = inject(OrganizationApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly form = new FormGroup<OrganizationFormControls>({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(200)]
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(2000)]
    }),
    websiteUrl: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(500)]
    }),
    phoneNumber: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(30)]
    }),
    address: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(300)]
    }),
    city: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(100)]
    }),
    state: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(100)]
    }),
    postalCode: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(20)]
    })
  });

  organizationId: string | null = null;
  isLoading = false;
  isSubmitting = false;
  loadFailed = false;
  notFound = false;
  formError: string | null = null;
  private serverErrors: Partial<Record<OrganizationField, string[]>> = {};

  get isEditMode(): boolean {
    return this.organizationId !== null;
  }

  ngOnInit(): void {
    this.organizationId = this.route.snapshot.paramMap.get('id');
    this.form.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.formError = null;
        this.serverErrors = {};
      });

    if (this.organizationId) {
      this.loadOrganization(this.organizationId);
    }
  }

  fieldErrors(field: OrganizationField): string[] {
    const control = this.form.controls[field];
    const errors = [...(this.serverErrors[field] ?? [])];

    if (control.touched || control.dirty) {
      if (control.hasError('required')) {
        errors.push('This field is required.');
      }

      const maxLengthError = control.getError('maxlength');
      if (maxLengthError) {
        errors.push(`Maximum length is ${maxLengthError['requiredLength']} characters.`);
      }
    }

    return errors;
  }

  retryLoad(): void {
    if (this.organizationId) {
      this.loadOrganization(this.organizationId);
    }
  }

  cancel(): void {
    void this.router.navigate(
      this.organizationId
        ? ['/organizations', this.organizationId]
        : ['/organizations']
    );
  }

  submit(): void {
    if (this.isSubmitting) {
      return;
    }

    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.formError = null;
    this.serverErrors = {};
    this.isSubmitting = true;

    const { name, description } = this.form.getRawValue();
    if (this.organizationId) {
      const values = this.form.getRawValue();
      const request: UpdateOrganizationRequest = {
        name,
        description,
        websiteUrl: this.optionalValue(values.websiteUrl),
        phoneNumber: this.optionalValue(values.phoneNumber),
        address: this.optionalValue(values.address),
        city: this.optionalValue(values.city),
        state: this.optionalValue(values.state),
        postalCode: this.optionalValue(values.postalCode)
      };

      this.api.update(this.organizationId, request)
        .pipe(
          takeUntilDestroyed(this.destroyRef),
          finalize(() => {
            this.isSubmitting = false;
          })
        )
        .subscribe({
          next: organization => this.goToDetails(organization),
          error: error => this.handleSubmitError(error)
        });
      return;
    }

    const request: CreateOrganizationRequest = { name, description };
    this.api.create(request)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isSubmitting = false;
        })
      )
      .subscribe({
        next: organization => this.goToDetails(organization),
        error: error => this.handleSubmitError(error)
      });
  }

  private loadOrganization(id: string): void {
    this.isLoading = true;
    this.loadFailed = false;
    this.notFound = false;
    this.formError = null;
    this.api.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({
        next: organization => this.populateForm(organization),
        error: error => {
          this.notFound = getErrorStatus(error) === 404;
          this.loadFailed = !this.notFound;
          this.formError = this.notFound
            ? 'This organization could not be found. It may no longer be available.'
            : getProblemMessage(
              error,
              'Organization details could not be loaded. Please try again.'
            );
        }
      });
  }

  private populateForm(organization: Organization): void {
    this.form.patchValue({
      name: organization.name,
      description: organization.description,
      websiteUrl: organization.websiteUrl ?? '',
      phoneNumber: organization.phoneNumber ?? '',
      address: organization.address ?? '',
      city: organization.city ?? '',
      state: organization.state ?? '',
      postalCode: organization.postalCode ?? ''
    });
  }

  private handleSubmitError(error: unknown): void {
    if (getErrorStatus(error) === 404 && this.isEditMode) {
      this.notFound = true;
      this.formError = 'This organization could not be found. It may no longer be available.';
      return;
    }

    const problem = getProblemDetails(error);
    if (problem?.errors) {
      const fieldNames: Record<string, OrganizationField> = {
        name: 'name',
        description: 'description',
        websiteurl: 'websiteUrl',
        phonenumber: 'phoneNumber',
        address: 'address',
        city: 'city',
        state: 'state',
        postalcode: 'postalCode'
      };

      for (const [serverField, messages] of Object.entries(problem.errors)) {
        const field = fieldNames[serverField.toLowerCase()];
        if (field && messages.length > 0) {
          this.serverErrors[field] = messages;
        }
      }

      this.formError = 'Please review the highlighted fields and try again.';
      return;
    }

    this.formError = getProblemMessage(
      error,
      'The organization could not be saved. Please try again.'
    );
  }

  private optionalValue(value: string): string | null {
    const trimmed = value.trim();
    return trimmed.length > 0 ? trimmed : null;
  }

  private goToDetails(organization: Organization): void {
    void this.router.navigate(['/organizations', organization.id]);
  }
}
