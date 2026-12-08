import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateWorkoutSessionRequest,
  UpdateWorkoutSessionRequest,
  WorkoutSessionResponse,
} from '../models/workout-session.models';

@Injectable({ providedIn: 'root' })
export class WorkoutSessionApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/WorkoutSessions`;

  getByDateRange(fromDate?: string, toDate?: string): Observable<WorkoutSessionResponse[]> {
    let params = new HttpParams();
    if (fromDate) {
      params = params.set('fromDate', fromDate);
    }
    if (toDate) {
      params = params.set('toDate', toDate);
    }
    return this.http.get<WorkoutSessionResponse[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<WorkoutSessionResponse> {
    return this.http.get<WorkoutSessionResponse>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateWorkoutSessionRequest): Observable<WorkoutSessionResponse> {
    return this.http.post<WorkoutSessionResponse>(this.baseUrl, request);
  }

  update(id: number, request: UpdateWorkoutSessionRequest): Observable<WorkoutSessionResponse> {
    return this.http.put<WorkoutSessionResponse>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}