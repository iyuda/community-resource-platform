import { HttpErrorResponse } from '@angular/common/http';
import { fakeAsync, TestBed, tick } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { PagedResult } from '../../core/models/paged-result.model';
import { Resource, ResourceSearchFilters } from '../../core/models/resource.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import { ResourceListComponent } from './resource-list.component';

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
  description: 'Groceries and fresh produce for local families.',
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

function pagedResources(
  page: number,
  items: Resource[] = [sampleResource],
  totalCount = 21
): PagedResult<Resource> {
  return {
    items,
    page,
    pageSize: 10,
    totalCount,
    totalPages: Math.ceil(totalCount / 10)
  };
}

describe('ResourceListComponent', () => {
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
    resourceApi.search.and.callFake((filters?: ResourceSearchFilters) =>
      of(pagedResources(filters?.page ?? 1))
    );
    resourceApi.deactivate.and.returnValue(of(void 0));
    organizationApi.list.and.returnValue(of([sampleOrganization]));

    await TestBed.configureTestingModule({
      imports: [ResourceListComponent],
      providers: [
        provideRouter([]),
        { provide: ResourceApiService, useValue: resourceApi },
        { provide: OrganizationApiService, useValue: organizationApi }
      ]
    }).compileComponents();
  });

  it('loads the first search page and displays resources with organization names', () => {
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();
    const content = fixture.nativeElement as HTMLElement;

    expect(resourceApi.search).toHaveBeenCalledWith({ page: 1, pageSize: 10 });
    expect(content.textContent).toContain('Neighborhood Food Pantry');
    expect(content.textContent).toContain('Food');
    expect(content.textContent).toContain('12 Main Street · Brooklyn, NY · 11201');
    expect(content.textContent).toContain('Community Support Center');
    expect(content.textContent).toContain('Active');
    expect(content.querySelector('[aria-label="View Neighborhood Food Pantry"]')).not.toBeNull();
    expect(content.querySelector('[aria-label="Edit Neighborhood Food Pantry"]')).not.toBeNull();
  });

  it('looks up inactive organizations when they are not in the active organization list', () => {
    organizationApi.list.and.returnValue(of([]));
    organizationApi.getById.and.returnValue(of({
      ...sampleOrganization,
      isActive: false
    }));

    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();

    expect(organizationApi.getById).toHaveBeenCalledWith(sampleOrganization.id);
    expect(fixture.nativeElement.textContent).toContain(sampleOrganization.name);
  });

  it('searches by term and filters, resetting pagination to page one', fakeAsync(() => {
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.goToPage(2);
    expect(component.currentPage).toBe(2);

    component.filterForm.patchValue({
      searchTerm: '  pantry ',
      category: 'Food',
      city: 'Brooklyn',
      state: 'NY'
    });
    tick(251);
    fixture.detectChanges();

    expect(component.currentPage).toBe(1);
    expect(resourceApi.search).toHaveBeenCalledWith({
      searchTerm: 'pantry',
      category: 'Food',
      city: 'Brooklyn',
      state: 'NY',
      page: 1,
      pageSize: 10
    });
  }));

  it('preserves active filters when moving between server-side pages', () => {
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.filterForm.patchValue({
      searchTerm: 'clinic',
      category: 'Healthcare',
      city: 'Brooklyn',
      state: 'NY'
    });
    component.applyFilters();
    component.goToPage(2);

    expect(component.currentPage).toBe(2);
    expect(resourceApi.search).toHaveBeenCalledWith({
      searchTerm: 'clinic',
      category: 'Healthcare',
      city: 'Brooklyn',
      state: 'NY',
      page: 2,
      pageSize: 10
    });
  });

  it('shows an empty state when no resources match', () => {
    resourceApi.search.and.returnValue(of(pagedResources(1, [], 0)));
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No resources found');
  });

  it('shows a visible error and retry action when search fails', () => {
    resourceApi.search.and.returnValue(throwError(() => new HttpErrorResponse({
      status: 500,
      error: { title: 'The directory is temporarily unavailable.' }
    })));
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();
    const content = fixture.nativeElement as HTMLElement;

    expect(content.querySelector('[role="alert"]')?.textContent)
      .toContain('The directory is temporarily unavailable.');
    expect(content.querySelector('.feedback button')?.textContent).toContain('Try again');
  });

  it('confirms deactivation and refreshes the active results', () => {
    spyOn(window, 'confirm').and.returnValue(true);
    resourceApi.search.and.returnValues(
      of(pagedResources(1)),
      of(pagedResources(1, [], 0))
    );
    const fixture = TestBed.createComponent(ResourceListComponent);
    fixture.detectChanges();

    const deactivateButton = fixture.nativeElement.querySelector(
      '[aria-label="Deactivate Neighborhood Food Pantry"]'
    ) as HTMLButtonElement;
    deactivateButton.click();
    fixture.detectChanges();

    expect(resourceApi.deactivate).toHaveBeenCalledWith(sampleResource.id);
    expect(resourceApi.search).toHaveBeenCalledTimes(2);
    expect(fixture.nativeElement.textContent).toContain('has been deactivated');
    expect(fixture.nativeElement.textContent).toContain('No resources found');
  });
});
