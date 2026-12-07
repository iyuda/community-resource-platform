import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import {
  CreateResourceRequest,
  Resource,
  UpdateResourceRequest
} from '../../core/models/resource.model';
import { ResourceCategory } from '../../core/models/resource-category.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import {
  getErrorStatus,
  getProblemDetails,
  getProblemMessage
} from '../../core/utils/problem-details';
import { RESOURCE_CATEGORY_OPTIONS } from './resource-category-options';

type ResourceFormField =
  | 'name'
  | 'description'
  | 'category'
  | 'organizationId'
  | 'address'
  | 'city'
  | 'state'
  | 'postalCode'
  | 'phoneNumber'
  | 'websiteUrl';

type ResourceFormControls = {
  name: FormControl<string>;
  description: FormControl<string>;
  category: FormControl<ResourceCategory | null>;
  organizationId: FormControl<string>;
  address: FormControl<string>;
  city: FormControl<string>;
  state: FormControl<string>;
  postalCode: FormControl<string>;
  phoneNumber: FormControl<string>;
  websiteUrl: FormControl<string>;
};

@Component({
  selector: 'app-resource-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './resource-form.component.html',
  styleUrl: './resource-form.component.scss'
})
export class ResourceFormComponent implements OnInit {
  private readonly resourceApi = inject(ResourceApiService);
  private readonly organizationApi = inject(OrganizationApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly categoryOptions = RESOURCE_CATEGORY_OPTIONS;
  readonly form = new FormGroup<ResourceFormControls>({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(200)]
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(2000)]
    }),
    category: new FormControl<ResourceCategory | null>(null, Validators.required),
    organizationId: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required]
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
    }),
    phoneNumber: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(30)]
    }),
    websiteUrl: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(500)]
    })
  });

  resourceId: string | null = null;
  organizations: Organization[] = [];
  organizationName: string | null = null;
  isLoadingResource = false;
  isLoadingOrganizations = false;
  isSubmitting = false;
  loadFailed = false;
  notFound = false;
  formError: string | null = null;
  organizationError: string | null = null;
  private serverErrors: Partial<Record<ResourceFormField, string[]>> = {};

  get isEditMode(): boolean {
    return this.resourceId !== null;
  }

  ngOnInit(): void {
    this.resourceId = this.route.snapshot.paramMap.get('id');
    this.form.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.formError = null;
        this.serverErrors = {};
      });

    if (this.resourceId) {
      this.loadResource(this.resourceId);
    } else {
      this.loadOrganizations();
    }
  }

  fieldErrors(field: ResourceFormField): string[] {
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

  cancel(): void {
    void this.router.navigate(
      this.resourceId ? ['/resources', this.resourceId] : ['/resources']
    );
  }

  retryLoad(): void {
    if (this.resourceId) {
      this.loadResource(this.resourceId);
    }
  }

  retryOrganizations(): void {
    if (!this.isEditMode) {
      this.loadOrganizations();
    }
  }

  submit(): void {
    if (this.isSubmitting) {
      return;
    }

    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const values = this.form.getRawValue();
    const category = values.category;
    if (category === null) {
      return;
    }

    this.formError = null;
    this.serverErrors = {};
    this.isSubmitting = true;

    if (this.resourceId) {
      const request: UpdateResourceRequest = {
        name: values.name,
        description: values.description,
        category,
        address: this.optionalValue(values.address),
        city: this.optionalValue(values.city),
        state: this.optionalValue(values.state),
        postalCode: this.optionalValue(values.postalCode),
        phoneNumber: this.optionalValue(values.phoneNumber),
        websiteUrl: this.optionalValue(values.websiteUrl)
      };

      this.resourceApi.update(this.resourceId, request)
        .pipe(
          takeUntilDestroyed(this.destroyRef),
          finalize(() => {
            this.isSubmitting = false;
          })
        )
        .subscribe({
          next: () => {
            void this.router.navigate(['/resources', this.resourceId]);
          },
          error: error => this.handleSubmitError(error)
        });
      return;
    }

    const organizationId = values.organizationId;
    if (!organizationId) {
      return;
    }
    const request: CreateResourceRequest = {
      name: values.name,
      description: values.description,
      category,
      organizationId
    };

    this.resourceApi.create(request)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isSubmitting = false;
        })
      )
      .subscribe({
        next: resource => {
          void this.router.navigate(['/resources', resource.id]);
        },
        error: error => this.handleSubmitError(error)
      });
  }

  private loadResource(id: string): void {
    this.isLoadingResource = true;
    this.loadFailed = false;
    this.notFound = false;
    this.formError = null;
    this.resourceApi.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isLoadingResource = false;
        })
      )
      .subscribe({
        next: resource => {
          this.populateForm(resource);
          this.loadOrganizationName(resource.organizationId);
        },
        error: error => {
          this.notFound = getErrorStatus(error) === 404;
          this.loadFailed = !this.notFound;
          this.formError = this.notFound
            ? 'This resource could not be found. It may no longer be available.'
            : getProblemMessage(
              error,
              'Resource details could not be loaded. Please try again.'
            );
        }
      });
  }

  private loadOrganizations(): void {
    this.isLoadingOrganizations = true;
    this.organizationError = null;
    this.organizationApi.list()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isLoadingOrganizations = false;
        })
      )
      .subscribe({
        next: organizations => {
          this.organizations = organizations;
        },
        error: error => {
          this.organizationError = getProblemMessage(
            error,
            'Organizations could not be loaded. Try again before creating a resource.'
          );
        }
      });
  }

  private loadOrganizationName(id: string): void {
    this.organizationName = null;
    this.organizationError = null;
    this.organizationApi.getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: organization => {
          this.organizationName = organization.name;
        },
        error: error => {
          this.organizationName = 'Organization unavailable';
          this.organizationError = getErrorStatus(error) === 404
            ? 'The organization associated with this resource is no longer available.'
            : getProblemMessage(error, 'Organization details could not be loaded.');
        }
      });
  }

  private populateForm(resource: Resource): void {
    const category = this.categoryOptions.find(
      option => option.name === resource.category
    )?.value ?? null;

    this.form.patchValue({
      name: resource.name,
      description: resource.description,
      category,
      organizationId: resource.organizationId,
      address: resource.address ?? '',
      city: resource.city ?? '',
      state: resource.state ?? '',
      postalCode: resource.postalCode ?? '',
      phoneNumber: resource.phoneNumber ?? '',
      websiteUrl: resource.websiteUrl ?? ''
    });

    if (category === null) {
      this.formError = `The category “${resource.category}” is not supported. Choose a valid category before saving.`;
    }
  }

  private handleSubmitError(error: unknown): void {
    if (getErrorStatus(error) === 404 && this.isEditMode) {
      this.notFound = true;
      this.formError = 'This resource could not be found. It may no longer be available.';
      return;
    }

    const problem = getProblemDetails(error);
    if (problem?.errors) {
      const fieldNames: Record<string, ResourceFormField> = {
        name: 'name',
        description: 'description',
        category: 'category',
        organizationid: 'organizationId',
        address: 'address',
        city: 'city',
        state: 'state',
        postalcode: 'postalCode',
        phonenumber: 'phoneNumber',
        websiteurl: 'websiteUrl'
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
      'The resource could not be saved. Please try again.'
    );
  }

  private optionalValue(value: string): string | null {
    const trimmed = value.trim();
    return trimmed.length > 0 ? trimmed : null;
  }
}
