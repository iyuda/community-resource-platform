import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { OrganizationFormComponent } from './organization-form.component';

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

describe('OrganizationFormComponent', () => {
  let api: jasmine.SpyObj<OrganizationApiService>;
  let router: Router;
  let fixture: ComponentFixture<OrganizationFormComponent>;
  let component: OrganizationFormComponent;

  async function configure(routeId: string | null): Promise<void> {
    api = jasmine.createSpyObj<OrganizationApiService>(
      'OrganizationApiService',
      ['list', 'getById', 'create', 'update', 'deactivate']
    );
    api.getById.and.returnValue(of(sampleOrganization));
    api.create.and.returnValue(of(sampleOrganization));
    api.update.and.returnValue(of(sampleOrganization));

    await TestBed.configureTestingModule({
      imports: [OrganizationFormComponent],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: convertToParamMap(routeId ? { id: routeId } : {})
            }
          }
        },
        { provide: OrganizationApiService, useValue: api }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    spyOn(router, 'navigate').and.returnValue(Promise.resolve(true));
    fixture = TestBed.createComponent(OrganizationFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  }

  describe('create mode', () => {
    beforeEach(async () => configure(null));

    it('requires name and description before submitting', () => {
      component.submit();
      fixture.detectChanges();

      expect(api.create).not.toHaveBeenCalled();
      expect(component.form.controls.name.touched).toBeTrue();
      expect(fixture.nativeElement.textContent).toContain('This field is required.');
    });

    it('enforces the API maximum length before submitting', () => {
      component.form.patchValue({
        name: 'N'.repeat(201),
        description: 'A valid description.'
      });

      component.submit();
      fixture.detectChanges();

      expect(api.create).not.toHaveBeenCalled();
      expect(fixture.nativeElement.textContent).toContain('Maximum length is 200 characters.');
    });

    it('sends only name and description and navigates to the created organization', () => {
      component.form.patchValue({
        name: 'Community Support Center',
        description: 'Support for local families.'
      });

      component.submit();

      expect(api.create).toHaveBeenCalledOnceWith({
        name: 'Community Support Center',
        description: 'Support for local families.'
      });
      expect(router.navigate).toHaveBeenCalledOnceWith([
        '/organizations',
        sampleOrganization.id
      ]);
    });

    it('prevents a second create request while submission is in progress', () => {
      const response = new Subject<Organization>();
      api.create.and.returnValue(response);
      component.form.patchValue({
        name: 'Community Support Center',
        description: 'Support for local families.'
      });

      component.submit();
      component.submit();

      expect(api.create).toHaveBeenCalledTimes(1);
      expect(component.isSubmitting).toBeTrue();

      response.next(sampleOrganization);
      response.complete();

      expect(component.isSubmitting).toBeFalse();
    });

    it('shows backend validation errors next to the corresponding fields', () => {
      api.create.and.returnValue(throwError(() => new HttpErrorResponse({
        status: 400,
        error: {
          title: 'One or more validation errors occurred.',
          errors: {
            Name: ['Name is required.'],
            Description: ['Description is required.']
          }
        }
      })));
      component.form.patchValue({ name: 'Name', description: 'Description' });

      component.submit();
      fixture.detectChanges();

      expect(fixture.nativeElement.textContent).toContain('Name is required.');
      expect(fixture.nativeElement.textContent).toContain('Description is required.');
      expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
        .toContain('Please review the highlighted fields');
    });
  });

  describe('edit mode', () => {
    beforeEach(async () => configure('organization-1'));

    it('loads existing values and updates all editable fields', () => {
      expect(api.getById).toHaveBeenCalledWith('organization-1');
      expect(component.form.controls.name.value).toBe(sampleOrganization.name);
      expect(component.form.controls.websiteUrl.value)
        .toBe(sampleOrganization.websiteUrl ?? '');

      component.form.controls.city.setValue('Queens');
      component.submit();

      expect(api.update).toHaveBeenCalledWith('organization-1', {
        name: sampleOrganization.name,
        description: sampleOrganization.description,
        websiteUrl: sampleOrganization.websiteUrl,
        phoneNumber: sampleOrganization.phoneNumber,
        address: sampleOrganization.address,
        city: 'Queens',
        state: sampleOrganization.state,
        postalCode: sampleOrganization.postalCode
      });
      expect(router.navigate).toHaveBeenCalledWith([
        '/organizations',
        sampleOrganization.id
      ]);
    });

    it('renders a friendly not-found state when the organization no longer exists', async () => {
      api.getById.and.returnValue(throwError(() => new HttpErrorResponse({
        status: 404,
        error: { title: 'Organization not found.' }
      })));

      const newFixture = TestBed.createComponent(OrganizationFormComponent);
      newFixture.detectChanges();

      expect(newFixture.nativeElement.textContent)
        .toContain('We couldn’t find this organization');
    });
  });
});
