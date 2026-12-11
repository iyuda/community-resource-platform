import { Routes } from '@angular/router';
import { BenefitsPageComponent } from './features/benefits/benefits-page.component';
import { OrganizationDetailComponent } from './features/organizations/organization-detail.component';
import { OrganizationFormComponent } from './features/organizations/organization-form.component';
import { OrganizationListComponent } from './features/organizations/organization-list.component';
import { ResourceDetailComponent } from './features/resources/resource-detail.component';
import { ResourceFormComponent } from './features/resources/resource-form.component';
import { ResourceListComponent } from './features/resources/resource-list.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'resources' },
  {
    path: 'resources/new',
    component: ResourceFormComponent,
    title: 'Add resource | Community Resource Platform'
  },
  {
    path: 'resources/:id/edit',
    component: ResourceFormComponent,
    title: 'Edit resource | Community Resource Platform'
  },
  {
    path: 'resources/:id',
    component: ResourceDetailComponent,
    title: 'Resource details | Community Resource Platform'
  },
  {
    path: 'resources',
    pathMatch: 'full',
    component: ResourceListComponent,
    title: 'Resources | Community Resource Platform'
  },
  {
    path: 'organizations/new',
    component: OrganizationFormComponent,
    title: 'Add organization | Community Resource Platform'
  },
  {
    path: 'organizations/:id/edit',
    component: OrganizationFormComponent,
    title: 'Edit organization | Community Resource Platform'
  },
  {
    path: 'organizations/:id',
    component: OrganizationDetailComponent,
    title: 'Organization details | Community Resource Platform'
  },
  {
    path: 'organizations',
    pathMatch: 'full',
    component: OrganizationListComponent,
    title: 'Organizations | Community Resource Platform'
  },
  {
    path: 'benefits',
    component: BenefitsPageComponent,
    title: 'Benefits & Assistance | Community Resource Platform'
  },
  { path: '**', redirectTo: 'resources' }
];

