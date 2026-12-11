import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  CreateOrganizationRequest,
  Organization,
  UpdateOrganizationRequest
} from '../models/organization.model';

@Injectable({ providedIn: 'root' })
export class OrganizationApiService {
  private readonly http = inject(HttpClient);
  private readonly organizationsUrl = `${environment.apiUrl}/organizations`;

  list(): Observable<Organization[]> {
    return this.http.get<Organization[]>(`${this.organizationsUrl}/`);
  }

  getById(id: string): Observable<Organization> {
    return this.http.get<Organization>(`${this.organizationsUrl}/${id}`);
  }

  create(request: CreateOrganizationRequest): Observable<Organization> {
    return this.http.post<Organization>(`${this.organizationsUrl}/`, request);
  }

  update(id: string, request: UpdateOrganizationRequest): Observable<Organization> {
    return this.http.put<Organization>(`${this.organizationsUrl}/${id}`, request);
  }

  deactivate(id: string): Observable<void> {
    return this.http.delete<void>(`${this.organizationsUrl}/${id}`);
  }
}
