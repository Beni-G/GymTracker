import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CreateRoutineRequest,
  RoutineResponse,
  UpdateRoutineRequest,
} from '../models/routine.models';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RoutineApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/routines`;

  getAll(includeArchived = false): Observable<RoutineResponse[]> {
    const params = new HttpParams().set('includeArchived', String(includeArchived));
    return this.http.get<RoutineResponse[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<RoutineResponse> {
    return this.http.get<RoutineResponse>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateRoutineRequest): Observable<RoutineResponse> {
    return this.http.post<RoutineResponse>(this.baseUrl, request);
  }

  update(id: number, request: UpdateRoutineRequest): Observable<RoutineResponse> {
    return this.http.put<RoutineResponse>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}