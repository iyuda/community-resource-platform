import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { OrganizationListComponent } from './organization-list.component';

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

describe('OrganizationListComponent', () => {
  let api: jasmine.SpyObj<OrganizationApiService>;

  beforeEach(async () => {
    api = jasmine.createSpyObj<OrganizationApiService>(
      'OrganizationApiService',
      ['list', 'getById', 'create', 'update', 'deactivate']
    );
    api.list.and.returnValue(of([sampleOrganization]));
    api.deactivate.and.returnValue(of(void 0));

    await TestBed.configureTestingModule({
      imports: [OrganizationListComponent],
      providers: [
        provideRouter([]),
        { provide: OrganizationApiService, useValue: api }
      ]
    }).compileComponents();
  });

  it('loads organization details and provides view and edit actions', () => {
    const fixture = TestBed.createComponent(OrganizationListComponent);
    fixture.detectChanges();
    const content = fixture.nativeElement as HTMLElement;

    expect(api.list).toHaveBeenCalled();
    expect(content.textContent).toContain('Community Support Center');
    expect(content.textContent).toContain('12 Main Street · Brooklyn, NY · 11201');
    expect(content.querySelector('[aria-label="View Community Support Center"]')).not.toBeNull();
    expect(content.querySelector('[aria-label="Edit Community Support Center"]')).not.toBeNull();
    expect(content.textContent).toContain('Active');
  });

  it('confirms deactivation and removes the soft-deactivated organization from the active list', () => {
    spyOn(window, 'confirm').and.returnValue(true);
    const fixture = TestBed.createComponent(OrganizationListComponent);
    fixture.detectChanges();

    const deactivateButton = fixture.nativeElement.querySelector(
      '[aria-label="Deactivate Community Support Center"]'
    ) as HTMLButtonElement;
    deactivateButton.click();
    fixture.detectChanges();

    expect(api.deactivate).toHaveBeenCalledWith(sampleOrganization.id);
    expect(fixture.nativeElement.textContent).toContain('has been deactivated');
    expect(fixture.nativeElement.textContent).toContain('No organizations yet');
  });

  it('shows an empty state when there are no organizations', () => {
    api.list.and.returnValue(of([]));
    const fixture = TestBed.createComponent(OrganizationListComponent);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No organizations yet');
  });

  it('shows a visible error and retry action when loading fails', () => {
    api.list.and.returnValue(throwError(() => new HttpErrorResponse({
      status: 404,
      error: { title: 'Organizations could not be found.' }
    })));
    const fixture = TestBed.createComponent(OrganizationListComponent);
    fixture.detectChanges();
    const content = fixture.nativeElement as HTMLElement;

    expect(content.querySelector('[role="alert"]')?.textContent)
      .toContain('Organizations could not be found.');
    expect(content.querySelector('button')?.textContent).toContain('Try again');
  });
});
