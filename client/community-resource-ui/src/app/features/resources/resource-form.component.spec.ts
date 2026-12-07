import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';

import { Organization } from '../../core/models/organization.model';
import { OrganizationApiService } from '../../core/services/organization-api.service';
import { Resource } from '../../core/models/resource.model';
import { ResourceCategory } from '../../core/models/resource-category.model';
import { ResourceApiService } from '../../core/services/resource-api.service';
import { ResourceFormComponent } from './resource-form.component';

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

describe('ResourceFormComponent', () => {
  let resourceApi: jasmine.SpyObj<ResourceApiService>;
  let organizationApi: jasmine.SpyObj<OrganizationApiService>;
  let router: Router;
  let fixture: ComponentFixture<ResourceFormComponent>;
  let component: ResourceFormComponent;

  async function configure(routeId: string | null): Promise<void> {
    resourceApi = jasmine.createSpyObj<ResourceApiService>(
      'ResourceApiService',
      ['list', 'search', 'getById', 'create', 'update', 'deactivate']
    );
    organizationApi = jasmine.createSpyObj<OrganizationApiService>(
      'OrganizationApiService',
      ['list', 'getById', 'create', 'update', 'deactivate']
    );
    organizationApi.list.and.returnValue(of([sampleOrganization]));
    organizationApi.getById.and.returnValue(of(sampleOrganization));
    resourceApi.getById.and.returnValue(of(sampleResource));
    resourceApi.create.and.returnValue(of(sampleResource));
    resourceApi.update.and.returnValue(of(void 0));

    await TestBed.configureTestingModule({
      imports: [ResourceFormComponent],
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
        { provide: ResourceApiService, useValue: resourceApi },
        { provide: OrganizationApiService, useValue: organizationApi }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    spyOn(router, 'navigate').and.returnValue(Promise.resolve(true));
    fixture = TestBed.createComponent(ResourceFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  }

  describe('create mode', () => {
    beforeEach(async () => configure(null));

    it('requires name, description, category, and organization', () => {
      component.submit();
      fixture.detectChanges();

      expect(resourceApi.create).not.toHaveBeenCalled();
      expect(fixture.nativeElement.textContent).toContain('This field is required.');
      expect(component.form.controls.category.touched).toBeTrue();
      expect(component.form.controls.organizationId.touched).toBeTrue();
    });

    it('sends only the create request fields with the numeric category and navigates to details', () => {
      component.form.patchValue({
        name: 'Neighborhood Food Pantry',
        description: 'Groceries for local families.',
        category: ResourceCategory.Food,
        organizationId: sampleOrganization.id
      });

      component.submit();

      expect(resourceApi.create).toHaveBeenCalledOnceWith({
        name: 'Neighborhood Food Pantry',
        description: 'Groceries for local families.',
        category: ResourceCategory.Food,
        organizationId: sampleOrganization.id
      });
      expect(router.navigate).toHaveBeenCalledOnceWith([
        '/resources',
        sampleResource.id
      ]);
    });

    it('shows backend validation errors next to the relevant controls', () => {
      resourceApi.create.and.returnValue(throwError(() => new HttpErrorResponse({
        status: 400,
        error: {
          title: 'One or more validation errors occurred.',
          errors: {
            Category: ['Select a valid category.'],
            OrganizationId: ['An organization is required.']
          }
        }
      })));
      component.form.patchValue({
        name: 'Resource',
        description: 'Description',
        category: ResourceCategory.Food,
        organizationId: sampleOrganization.id
      });

      component.submit();
      fixture.detectChanges();

      expect(fixture.nativeElement.textContent).toContain('Select a valid category.');
      expect(fixture.nativeElement.textContent).toContain('An organization is required.');
    });

    it('prevents duplicate create requests while a submission is pending', () => {
      const response = new Subject<Resource>();
      resourceApi.create.and.returnValue(response);
      component.form.patchValue({
        name: 'Neighborhood Food Pantry',
        description: 'Groceries for local families.',
        category: ResourceCategory.Food,
        organizationId: sampleOrganization.id
      });

      component.submit();
      component.submit();

      expect(resourceApi.create).toHaveBeenCalledTimes(1);
      expect(component.isSubmitting).toBeTrue();

      response.next(sampleResource);
      response.complete();

      expect(component.isSubmitting).toBeFalse();
    });
  });

  describe('edit mode', () => {
    beforeEach(async () => configure('resource-1'));

    it('loads the resource and organization as read-only, then updates without organizationId', () => {
      expect(resourceApi.getById).toHaveBeenCalledWith('resource-1');
      expect(organizationApi.getById).toHaveBeenCalledWith(sampleOrganization.id);
      expect(component.form.controls.category.value).toBe(ResourceCategory.Food);
      expect(component.organizationName).toBe(sampleOrganization.name);
      expect(fixture.nativeElement.textContent)
        .toContain('The organization cannot be changed for an existing resource.');

      component.form.controls.city.setValue('Queens');
      component.submit();

      expect(resourceApi.update).toHaveBeenCalledWith('resource-1', {
        name: sampleResource.name,
        description: sampleResource.description,
        category: ResourceCategory.Food,
        address: sampleResource.address,
        city: 'Queens',
        state: sampleResource.state,
        postalCode: sampleResource.postalCode,
        phoneNumber: sampleResource.phoneNumber,
        websiteUrl: sampleResource.websiteUrl
      });
      expect(router.navigate).toHaveBeenCalledWith(['/resources', 'resource-1']);
    });

    it('handles a missing resource with a friendly not-found state', async () => {
      resourceApi.getById.and.returnValue(throwError(() => new HttpErrorResponse({
        status: 404,
        error: { title: 'Resource not found.' }
      })));

      const missingFixture = TestBed.createComponent(ResourceFormComponent);
      missingFixture.detectChanges();

      expect(missingFixture.nativeElement.textContent)
        .toContain('We couldn’t find this resource');
    });
  });
});
