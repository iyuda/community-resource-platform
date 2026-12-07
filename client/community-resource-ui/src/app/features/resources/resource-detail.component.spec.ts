import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { Resource } from '../../core/models/resource.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import { ResourceDetailComponent } from './resource-detail.component';

const sampleOrganization: Organization = {
  id: 'organization-1',
  name: 'Community Support Center',
  description: 'Support for local families.',
  websiteUrl: null,
  phoneNumber: null,
  address: null,
  city: 'Brooklyn',
  state: 'NY',
  postalCode: null,
  isActive: true,
  createdAtUtc: '2025-01-15T12:00:00Z'
};

const sampleResource: Resource = {
  id: 'resource-1',
  name: 'Neighborhood Food Pantry',
  description: 'Groceries for local families.',
  category: 'Food',
  organizationId: sampleOrganization.id,
  address: '12 Main Street',
  city: 'Brooklyn',
  state: 'NY',
  postalCode: '11201',
  phoneNumber: '555-0123',
  websiteUrl: 'https://support.example.org/pantry',
  isActive: true
};

describe('ResourceDetailComponent', () => {
  let resourceApi: jasmine.SpyObj<ResourceApiService>;
  let organizationApi: jasmine.SpyObj<OrganizationApiService>;

  beforeEach(async () => {
    resourceApi = jasmine.createSpyObj<ResourceApiService>(
      'ResourceApiService',
      ['list', 'search', 'getById', 'create', 'update', 'deactivate']
    );
    organizationApi = jasmine.createSpyObj<OrganizationApiService>(
      'OrganizationApiService',
      ['list', 'getById', 'create', 'update', 'deactivate']
    );
    resourceApi.search.and.returnValue(of({
      items: [],
      page: 1,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0
    }));
    resourceApi.getById.and.returnValue(of(sampleResource));
    resourceApi.deactivate.and.returnValue(of(void 0));
    organizationApi.list.and.returnValue(of([sampleOrganization]));
    organizationApi.getById.and.returnValue(of(sampleOrganization));

    await TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: '', pathMatch: 'full', redirectTo: 'resources/resource-1' },
          { path: 'resources/:id', component: ResourceDetailComponent },
          { path: '**', redirectTo: 'resources/resource-1' }
        ]),
        { provide: ResourceApiService, useValue: resourceApi },
        { provide: OrganizationApiService, useValue: organizationApi }
      ]
    }).compileComponents();
  });

  it('displays resource details and the associated organization name', async () => {
    const harness = await RouterTestingHarness.create();
    const component = await harness.navigateByUrl(
      `/resources/${sampleResource.id}`,
      ResourceDetailComponent
    );
    const content = harness.routeNativeElement as HTMLElement;

    expect(resourceApi.getById).toHaveBeenCalledWith(sampleResource.id);
    expect(organizationApi.getById).toHaveBeenCalledWith(sampleOrganization.id);
    expect(content.textContent).toContain(sampleResource.name);
    expect(content.textContent).toContain(sampleResource.description);
    expect(content.textContent).toContain('Food');
    expect(content.textContent).toContain(sampleOrganization.name);
    expect(content.textContent).toContain(sampleResource.address);
    expect(content.textContent).toContain(sampleResource.city);
    expect(content.textContent).toContain(sampleResource.state);
    expect(content.textContent).toContain(sampleResource.postalCode);
    expect(content.textContent).toContain(sampleResource.phoneNumber);
    expect(content.textContent).toContain(sampleResource.websiteUrl);
    expect(content.textContent).toContain('Active');
    expect(component.resource?.id).toBe(sampleResource.id);
  });

  it('confirms deactivation and updates status after the 204 response', async () => {
    spyOn(window, 'confirm').and.returnValue(true);
    const harness = await RouterTestingHarness.create();
    const component = await harness.navigateByUrl(
      `/resources/${sampleResource.id}`,
      ResourceDetailComponent
    );

    component.deactivate();
    harness.detectChanges();

    expect(resourceApi.deactivate).toHaveBeenCalledWith(sampleResource.id);
    expect(component.resource?.isActive).toBeFalse();
    expect(harness.routeNativeElement?.textContent).toContain('has been deactivated');
    expect(harness.routeNativeElement?.textContent).toContain('Inactive');
  });

  it('shows a friendly 404 state when the resource is missing', async () => {
    resourceApi.getById.and.returnValue(throwError(() => new HttpErrorResponse({
      status: 404,
      error: { title: 'Resource not found.' }
    })));
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(
      `/resources/${sampleResource.id}`,
      ResourceDetailComponent
    );

    expect(harness.routeNativeElement?.textContent)
      .toContain('We couldn’t find this resource');
  });
});
