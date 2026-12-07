import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { PagedResult } from '../models/paged-result.model';
import {
  CreateResourceRequest,
  Resource,
  ResourceSearchFilters,
  UpdateResourceRequest
} from '../models/resource.model';

@Injectable({ providedIn: 'root' })
export class ResourceApiService {
  private readonly http = inject(HttpClient);
  private readonly resourcesUrl = `${environment.apiUrl}/resources`;

  list(): Observable<Resource[]> {
    return this.http.get<Resource[]>(`${this.resourcesUrl}/`);
  }

  search(filters: ResourceSearchFilters = {}): Observable<PagedResult<Resource>> {
    let params = new HttpParams();

    if (filters.searchTerm !== undefined) {
      params = params.set('searchTerm', filters.searchTerm);
    }

    if (filters.category !== undefined) {
      params = params.set('category', filters.category);
    }

    if (filters.city !== undefined) {
      params = params.set('city', filters.city);
    }

    if (filters.state !== undefined) {
      params = params.set('state', filters.state);
    }

    if (filters.page !== undefined) {
      params = params.set('page', filters.page);
    }

    if (filters.pageSize !== undefined) {
      params = params.set('pageSize', filters.pageSize);
    }

    return this.http.get<PagedResult<Resource>>(`${this.resourcesUrl}/search`, { params });
  }

  getById(id: string): Observable<Resource> {
    return this.http.get<Resource>(`${this.resourcesUrl}/${id}`);
  }

  create(request: CreateResourceRequest): Observable<Resource> {
    return this.http.post<Resource>(`${this.resourcesUrl}/`, request);
  }

  update(id: string, request: UpdateResourceRequest): Observable<void> {
    return this.http.put<void>(`${this.resourcesUrl}/${id}`, request);
  }

  deactivate(id: string): Observable<void> {
    return this.http.delete<void>(`${this.resourcesUrl}/${id}`);
  }
}
