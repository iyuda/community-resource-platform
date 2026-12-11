import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Benefit } from '../models/benefit.model';

@Injectable({ providedIn: 'root' })
export class BenefitApiService {
  private readonly http = inject(HttpClient);
  private readonly benefitsUrl = `${environment.apiUrl}/benefits`;

  list(): Observable<Benefit[]> {
    return this.http.get<Benefit[]>(`${this.benefitsUrl}/`);
  }
}
