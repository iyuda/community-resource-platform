import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { getProblemMessage } from '../../core/utils/problem-details';

@Component({
  selector: 'app-organization-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './organization-list.component.html',
  styleUrl: './organization-list.component.scss'
})
export class OrganizationListComponent implements OnInit {
  private readonly api = inject(OrganizationApiService);
  private readonly destroyRef = inject(DestroyRef);

  organizations: Organization[] = [];
  isLoading = true;
  isDeactivatingId: string | null = null;
  errorMessage: string | null = null;
  statusMessage: string | null = null;

  ngOnInit(): void {
    this.loadOrganizations();
  }

  loadOrganizations(): void {
    this.isLoading = true;
    this.errorMessage = null;
    this.api.list()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: organizations => {
          this.organizations = organizations;
          this.isLoading = false;
        },
        error: error => {
          this.errorMessage = getProblemMessage(
            error,
            'Organizations could not be loaded. Please try again.'
          );
          this.isLoading = false;
        }
      });
  }

  locationLabel(organization: Organization): string {
    const cityState = [organization.city, organization.state]
      .filter(Boolean)
      .join(', ');
    const location = [
      organization.address,
      cityState,
      organization.postalCode
    ].filter(Boolean);

    return location.length > 0 ? location.join(' · ') : 'Location not provided';
  }

  deactivate(organization: Organization): void {
    if (
      !organization.isActive ||
      this.isDeactivatingId !== null ||
      !window.confirm(
        `Deactivate ${organization.name}? It will be removed from the active organization list.`
      )
    ) {
      return;
    }

    this.isDeactivatingId = organization.id;
    this.errorMessage = null;
    this.statusMessage = null;
    this.api.deactivate(organization.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isDeactivatingId = null;
        })
      )
      .subscribe({
        next: () => {
          this.organizations = this.organizations.filter(
            item => item.id !== organization.id
          );
          this.statusMessage = `${organization.name} has been deactivated.`;
        },
        error: error => {
          this.errorMessage = getProblemMessage(
            error,
            `Could not deactivate ${organization.name}. Please try again.`
          );
        }
      });
  }
}
