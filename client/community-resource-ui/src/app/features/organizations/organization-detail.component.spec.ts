import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';

import { routes } from '../../app.routes';
import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { OrganizationDetailComponent } from './organization-detail.component';

const sampleOrganization: Organization = {
  id: 'organization-1',
  name: 'Community Support Center',
  description: 'Support for local families.',
  websiteUrl: 'https://support.example.org',
  phoneNumber: '555-0123',
  address: '12 Main Street',
  city: 'Brooklyn',
  state: 'NY',
  postalCode: '11201',
  isActive: true,
  createdAtUtc: '2025-01-15T12:00:00Z'
};

describe('OrganizationDetailComponent', () => {
  let api: jasmine.SpyObj<OrganizationApiService>;

  beforeEach(async () => {
    api = jasmine.createSpyObj<OrganizationApiService>(
      'OrganizationApiService',
      ['list', 'getById', 'create', 'update', 'deactivate']
    );
    api.getById.and.returnValue(of(sampleOrganization));
    api.deactivate.and.returnValue(of(void 0));

    await TestBed.configureTestingModule({
      providers: [
        provideRouter(routes),
        { provide: OrganizationApiService, useValue: api }
      ]
    }).compileComponents();
  });

  it('displays the organization profile and its contact and address fields', async () => {
    const harness = await RouterTestingHarness.create();
    const component = await harness.navigateByUrl(
      `/organizations/${sampleOrganization.id}`,
      OrganizationDetailComponent
    );
    const content = harness.routeNativeElement as HTMLElement;

    expect(api.getById).toHaveBeenCalledWith(sampleOrganization.id);
    expect(content.textContent).toContain(sampleOrganization.name);
    expect(content.textContent).toContain(sampleOrganization.description);
    expect(content.textContent).toContain(sampleOrganization.websiteUrl);
    expect(content.textContent).toContain(sampleOrganization.phoneNumber);
    expect(content.textContent).toContain(sampleOrganization.address);
    expect(content.textContent).toContain(sampleOrganization.city);
    expect(content.textContent).toContain(sampleOrganization.state);
    expect(content.textContent).toContain(sampleOrganization.postalCode);
    expect(content.textContent).toContain('Active');
    expect(component.organization?.id).toBe(sampleOrganization.id);
  });

  it('confirms deactivation and updates the displayed status after the 204 response', async () => {
    spyOn(window, 'confirm').and.returnValue(true);
    const harness = await RouterTestingHarness.create();
    const component = await harness.navigateByUrl(
      `/organizations/${sampleOrganization.id}`,
      OrganizationDetailComponent
    );

    component.deactivate();
    harness.detectChanges();

    expect(api.deactivate).toHaveBeenCalledWith(sampleOrganization.id);
    expect(component.organization?.isActive).toBeFalse();
    expect(harness.routeNativeElement?.textContent).toContain('has been deactivated');
    expect(harness.routeNativeElement?.textContent).toContain('Inactive');
  });

  it('shows a friendly not-found state for a 404 response', async () => {
    api.getById.and.returnValue(throwError(() => new HttpErrorResponse({
      status: 404,
      error: { title: 'Organization not found.' }
    })));
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(
      `/organizations/${sampleOrganization.id}`,
      OrganizationDetailComponent
    );

    expect(harness.routeNativeElement?.textContent)
      .toContain('We couldn’t find this organization');
    expect(harness.routeNativeElement?.querySelector('[role="alert"]')).toBeNull();
  });
});
