import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, debounceTime, distinctUntilChanged, finalize, map, of, Subject, switchMap } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { PagedResult } from '../../core/models/paged-result.model';
import { ResourceCategoryName } from '../../core/models/resource-category.model';
import { Resource, ResourceSearchFilters } from '../../core/models/resource.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import { getErrorStatus, getProblemMessage } from '../../core/utils/problem-details';
import { RESOURCE_CATEGORY_OPTIONS } from './resource-category-options';

type ResourceFilterValues = {
  searchTerm: FormControl<string>;
  category: FormControl<ResourceCategoryName | ''>;
  city: FormControl<string>;
  state: FormControl<string>;
};

type SearchOutcome =
  | { result: PagedResult<Resource> }
  | { error: unknown };

@Component({
  selector: 'app-resource-list',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './resource-list.component.html',
  styleUrl: './resource-list.component.scss'
})
export class ResourceListComponent implements OnInit {
  private readonly resourceApi = inject(ResourceApiService);
  private readonly organizationApi = inject(OrganizationApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly searchRequests = new Subject<ResourceSearchFilters>();
  private appliedFilterKey = '';

  readonly categoryOptions = RESOURCE_CATEGORY_OPTIONS;
  readonly pageSize = 10;
  readonly filterForm = new FormGroup<ResourceFilterValues>({
    searchTerm: new FormControl('', { nonNullable: true }),
    category: new FormControl<ResourceCategoryName | ''>('', { nonNullable: true }),
    city: new FormControl('', { nonNullable: true }),
    state: new FormControl('', { nonNullable: true })
  });

  pageResult: PagedResult<Resource> | null = null;
  currentPage = 1;
  isLoading = true;
  isDeactivatingId: string | null = null;
  errorMessage: string | null = null;
  organizationError: string | null = null;
  statusMessage: string | null = null;
  private organizationNames = new Map<string, string>();
  private readonly organizationLookups = new Set<string>();

  ngOnInit(): void {
    this.appliedFilterKey = this.filterKey();
    this.searchRequests.pipe(
      switchMap(filters => this.resourceApi.search(filters).pipe(
        map((result): SearchOutcome => ({ result })),
        catchError((error: unknown) => of<SearchOutcome>({ error }))
      )),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(outcome => {
      this.isLoading = false;
      if ('result' in outcome) {
        this.pageResult = outcome.result;
        this.currentPage = outcome.result.page;
        this.errorMessage = null;
        this.loadMissingOrganizationNames();
      } else {
        this.pageResult = null;
        this.errorMessage = getErrorStatus(outcome.error) === 404
          ? 'The resource directory could not be found.'
          : getProblemMessage(
            outcome.error,
            'Resources could not be loaded. Please try again.'
          );
      }
    });

    this.filterForm.valueChanges.pipe(
      debounceTime(250),
      map(() => this.filterKey()),
      distinctUntilChanged(),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(key => {
      if (key !== this.appliedFilterKey) {
        this.appliedFilterKey = key;
        this.currentPage = 1;
        this.requestSearch();
      }
    });

    this.loadOrganizationNames();
    this.requestSearch();
  }

  applyFilters(): void {
    this.currentPage = 1;
    this.appliedFilterKey = this.filterKey();
    this.requestSearch();
  }

  goToPage(page: number): void {
    if (
      this.isLoading ||
      !this.pageResult ||
      page < 1 ||
      page > this.pageResult.totalPages ||
      page === this.currentPage
    ) {
      return;
    }

    this.currentPage = page;
    this.requestSearch();
  }

  retry(): void {
    this.requestSearch();
  }

  categoryLabel(category: string): string {
    return category === 'LegalAid' ? 'Legal aid' : category;
  }

  locationLabel(resource: Resource): string {
    const cityState = [resource.city, resource.state].filter(Boolean).join(', ');
    const location = [resource.address, cityState, resource.postalCode].filter(Boolean);

    return location.length > 0 ? location.join(' · ') : 'Location not provided';
  }

  organizationName(organizationId: string): string {
    return this.organizationNames.get(organizationId) ?? 'Organization unavailable';
  }

  deactivate(resource: Resource): void {
    if (
      !resource.isActive ||
      this.isDeactivatingId !== null ||
      !window.confirm(
        `Deactivate ${resource.name}? It will be removed from the active resource directory.`
      )
    ) {
      return;
    }

    this.isDeactivatingId = resource.id;
    this.errorMessage = null;
    this.statusMessage = null;
    this.resourceApi.deactivate(resource.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isDeactivatingId = null;
        })
      )
      .subscribe({
        next: () => {
          this.statusMessage = `${resource.name} has been deactivated.`;
          const result = this.pageResult;
          if (result) {
            const remainingCount = Math.max(0, result.totalCount - 1);
            const remainingPages = Math.ceil(remainingCount / result.pageSize);
            this.currentPage = Math.min(
              this.currentPage,
              Math.max(remainingPages, 1)
            );
          }
          this.requestSearch();
        },
        error: error => {
          this.errorMessage = getProblemMessage(
            error,
            `Could not deactivate ${resource.name}. Please try again.`
          );
        }
      });
  }

  get firstItemNumber(): number {
    if (!this.pageResult || this.pageResult.items.length === 0) {
      return 0;
    }

    return (this.pageResult.page - 1) * this.pageResult.pageSize + 1;
  }

  get lastItemNumber(): number {
    if (!this.pageResult) {
      return 0;
    }

    return Math.min(
      this.pageResult.page * this.pageResult.pageSize,
      this.pageResult.totalCount
    );
  }

  private loadOrganizationNames(): void {
    this.organizationApi.list()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: organizations => {
          this.organizationNames = new Map(
            organizations.map((organization: Organization) => [
              organization.id,
              organization.name
            ])
          );
          this.organizationError = null;
          this.loadMissingOrganizationNames();
        },
        error: error => {
          this.organizationError = getProblemMessage(
            error,
            'Organization names could not be loaded.'
          );
        }
      });
  }

  private loadMissingOrganizationNames(): void {
    const organizationIds = new Set(
      this.pageResult?.items.map(resource => resource.organizationId) ?? []
    );

    for (const id of organizationIds) {
      if (this.organizationNames.has(id) || this.organizationLookups.has(id)) {
        continue;
      }

      this.organizationLookups.add(id);
      this.organizationApi.getById(id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: organization => {
            this.organizationNames.set(organization.id, organization.name);
          },
          error: error => {
            this.organizationError = getProblemMessage(
              error,
              'Organization names could not be loaded.'
            );
          }
        });
    }
  }

  private requestSearch(): void {
    const values = this.filterForm.getRawValue();
    const filters: ResourceSearchFilters = {
      page: this.currentPage,
      pageSize: this.pageSize
    };

    const searchTerm = values.searchTerm.trim();
    const city = values.city.trim();
    const state = values.state.trim();
    if (searchTerm) {
      filters.searchTerm = searchTerm;
    }
    if (values.category) {
      filters.category = values.category;
    }
    if (city) {
      filters.city = city;
    }
    if (state) {
      filters.state = state;
    }

    this.isLoading = true;
    this.errorMessage = null;
    this.searchRequests.next(filters);
  }

  private filterKey(): string {
    const values = this.filterForm.getRawValue();
    return JSON.stringify([
      values.searchTerm.trim(),
      values.category,
      values.city.trim(),
      values.state.trim()
    ]);
  }
}
