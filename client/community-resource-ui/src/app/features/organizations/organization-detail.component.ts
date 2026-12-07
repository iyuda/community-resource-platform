import { DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, filter, finalize, map, Observable, of, switchMap, tap } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import {
  getErrorStatus,
  getProblemMessage
} from '../../core/utils/problem-details';

type OrganizationLoadResult =
  | { organization: Organization }
  | { error: unknown };

@Component({
  selector: 'app-organization-detail',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './organization-detail.component.html',
  styleUrl: './organization-detail.component.scss'
})
export class OrganizationDetailComponent implements OnInit {
  private readonly api = inject(OrganizationApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  organization: Organization | null = null;
  isLoading = true;
  isDeactivating = false;
  notFound = false;
  errorMessage: string | null = null;
  statusMessage: string | null = null;

  ngOnInit(): void {
    this.route.paramMap.pipe(
      map(params => params.get('id')),
      filter((id): id is string => id !== null),
      tap(() => {
        this.isLoading = true;
        this.organization = null;
        this.errorMessage = null;
        this.notFound = false;
      }),
      switchMap(id => this.api.getById(id).pipe(
        map((organization): OrganizationLoadResult => ({ organization })),
        catchError((error: unknown): Observable<OrganizationLoadResult> => of({ error }))
      )),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(result => {
      this.isLoading = false;
      if ('organization' in result) {
        this.organization = result.organization;
        return;
      }

      this.notFound = getErrorStatus(result.error) === 404;
      this.errorMessage = this.notFound
        ? 'This organization could not be found. It may no longer be available.'
        : getProblemMessage(
          result.error,
          'Organization details could not be loaded. Please try again.'
        );
    });
  }

  deactivate(): void {
    const organization = this.organization;
    if (
      !organization ||
      !organization.isActive ||
      this.isDeactivating ||
      !window.confirm(
        `Deactivate ${organization.name}? It will be removed from the active organization list.`
      )
    ) {
      return;
    }

    this.isDeactivating = true;
    this.errorMessage = null;
    this.statusMessage = null;
    this.api.deactivate(organization.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isDeactivating = false;
        })
      )
      .subscribe({
        next: () => {
          this.organization = { ...organization, isActive: false };
          this.statusMessage = `${organization.name} has been deactivated.`;
        },
        error: error => {
          this.errorMessage = getProblemMessage(
            error,
            `Could not deactivate ${organization.name}. Please try again.`
          );
        },
      });
  }
}
