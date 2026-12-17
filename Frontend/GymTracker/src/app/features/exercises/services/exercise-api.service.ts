import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CreateExerciseRequest,
  ExerciseResponse,
  UpdateExerciseRequest,
} from '../models/exercise.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ExerciseApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/exercises`;

  getAll(categoryId?: number | null): Observable<ExerciseResponse[]> {
    let params = new HttpParams();
    if (categoryId != null) {
      params = params.set('categoryId', categoryId.toString());
    }

    return this.http.get<ExerciseResponse[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<ExerciseResponse> {
    return this.http.get<ExerciseResponse>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateExerciseRequest): Observable<ExerciseResponse> {
    return this.http.post<ExerciseResponse>(this.baseUrl, request);
  }

  update(id: number, request: UpdateExerciseRequest): Observable<ExerciseResponse> {
    return this.http.put<ExerciseResponse>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}