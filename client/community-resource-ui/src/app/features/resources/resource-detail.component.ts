import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, filter, finalize, map, Observable, of, switchMap, tap } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { Resource } from '../../core/models/resource.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import {
  getErrorStatus,
  getProblemMessage
} from '../../core/utils/problem-details';

type ResourceLoadResult =
  | { resource: Resource; organization: Organization }
  | { resource: Resource; organization: null; organizationError: unknown }
  | { resourceError: unknown };

@Component({
  selector: 'app-resource-detail',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './resource-detail.component.html',
  styleUrl: './resource-detail.component.scss'
})
export class ResourceDetailComponent implements OnInit {
  private readonly resourceApi = inject(ResourceApiService);
  private readonly organizationApi = inject(OrganizationApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  resource: Resource | null = null;
  organization: Organization | null = null;
  isLoading = true;
  isDeactivating = false;
  notFound = false;
  errorMessage: string | null = null;
  organizationError: string | null = null;
  statusMessage: string | null = null;

  ngOnInit(): void {
    this.route.paramMap.pipe(
      map(params => params.get('id')),
      filter((id): id is string => id !== null),
      tap(() => {
        this.isLoading = true;
        this.resource = null;
        this.organization = null;
        this.notFound = false;
        this.errorMessage = null;
        this.organizationError = null;
        this.statusMessage = null;
      }),
      switchMap(id => this.resourceApi.getById(id).pipe(
        switchMap(resource => this.organizationApi.getById(resource.organizationId).pipe(
          map((organization): ResourceLoadResult => ({ resource, organization })),
          catchError((error: unknown): Observable<ResourceLoadResult> =>
            of({ resource, organization: null, organizationError: error })
          )
        )),
        catchError((error: unknown): Observable<ResourceLoadResult> =>
          of({ resourceError: error })
        )
      )),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(result => {
      this.isLoading = false;
      if ('resourceError' in result) {
        this.notFound = getErrorStatus(result.resourceError) === 404;
        this.errorMessage = this.notFound
          ? 'This resource could not be found. It may no longer be available.'
          : getProblemMessage(
            result.resourceError,
            'Resource details could not be loaded. Please try again.'
          );
        return;
      }

      this.resource = result.resource;
      this.organization = result.organization;
      if ('organizationError' in result) {
        this.organizationError = getErrorStatus(result.organizationError) === 404
          ? 'The organization associated with this resource is no longer available.'
          : getProblemMessage(
            result.organizationError,
            'Organization details could not be loaded.'
          );
      }
    });
  }

  categoryLabel(category: string): string {
    return category === 'LegalAid' ? 'Legal aid' : category;
  }

  deactivate(): void {
    const resource = this.resource;
    if (
      !resource ||
      !resource.isActive ||
      this.isDeactivating ||
      !window.confirm(
        `Deactivate ${resource.name}? It will be removed from the active resource directory.`
      )
    ) {
      return;
    }

    this.isDeactivating = true;
    this.errorMessage = null;
    this.statusMessage = null;
    this.resourceApi.deactivate(resource.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isDeactivating = false;
        })
      )
      .subscribe({
        next: () => {
          this.resource = { ...resource, isActive: false };
          this.statusMessage = `${resource.name} has been deactivated.`;
        },
        error: error => {
          this.errorMessage = getProblemMessage(
            error,
            `Could not deactivate ${resource.name}. Please try again.`
          );
        }
      });
  }
}
