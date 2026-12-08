import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ButtonDirective } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Select } from 'primeng/select';
import { ExerciseResponse } from '../../../core/models/exercise.models';
import { RoutineResponse } from '../../../core/models/routine.models';
import { TrackingType } from '../../../core/models/tracking-type.models';
import {
  WorkoutSessionResponse,
  WorkoutSetResponse,
} from '../../../core/models/workout-session.models';
import { ExerciseApiService } from '../../../core/services/exercise-api.service';
import { RoutineApiService } from '../../../core/services/routine-api.service';
import { WorkoutSessionApiService } from '../../../core/services/workout-session-api.service';

type PeriodPreset = '7d' | '30d' | '90d' | 'custom';

interface PeriodOption {
  label: string;
  value: PeriodPreset;
}

@Component({
  selector: 'app-workouts-page',
  imports: [
    FormsModule,
    RouterLink,
    ButtonDirective,
    InputText,
    Message,
    Select,
  ],
  templateUrl: './workouts-page.html',
  styleUrl: './workouts-page.css',
})
export class WorkoutsPageComponent implements OnInit {
  private readonly workoutApi = inject(WorkoutSessionApiService);
  private readonly routineApi = inject(RoutineApiService);
  private readonly exerciseApi = inject(ExerciseApiService);
  private readonly router = inject(Router);

  readonly periodOptions: PeriodOption[] = [
    { label: 'Last 7 days', value: '7d' },
    { label: 'Last 30 days', value: '30d' },
    { label: 'Last 90 days', value: '90d' },
    { label: 'Custom range', value: 'custom' },
  ];

  readonly sessions = signal<WorkoutSessionResponse[]>([]);
  readonly routines = signal<RoutineResponse[]>([]);
  readonly exercises = signal<ExerciseResponse[]>([]);
  readonly loading = signal(false);
  readonly creating = signal(false);
  readonly errorMessage = signal<string | null>(null);

  workoutDate = this.getLocalIsoDate(new Date());
  selectedRoutineId: number | null = null;
  sessionNotes = '';

  selectedPeriod: PeriodPreset = '7d';
  filterFromDate = this.getDaysAgoIsoDate(6);
  filterToDate = this.getLocalIsoDate(new Date());

  private exerciseTrackingById = new Map<number, TrackingType>();
  private plannedSetsByRoutineId = new Map<number, number>();

  ngOnInit(): void {
    this.loadExercises();
    this.loadRoutines();
    this.loadSessions();
  }

  loadExercises(): void {
    this.exerciseApi.getAll().subscribe({
      next: (list) => {
        this.exercises.set(list);
        const map = new Map<number, TrackingType>();
        for (const ex of list) {
          map.set(ex.id, ex.trackingType);
        }
        this.exerciseTrackingById = map;
      },
      error: () => {},
    });
  }

  loadRoutines(): void {
    this.routineApi.getAll().subscribe({
      next: (list) => {
        const plannedMap = new Map<number, number>();
        for (const r of list) {
          const totalSets = r.items.reduce((sum, item) => sum + Math.max(0, item.targetSets), 0);
          plannedMap.set(r.id, totalSets);
        }
        this.plannedSetsByRoutineId = plannedMap;

        const active = list
          .filter((r) => !r.isArchived)
          .sort((a, b) => a.name.localeCompare(b.name, undefined, { sensitivity: 'base' }));
        this.routines.set(active);
      },
      error: () => {
        // Optional routine list; scratch workouts still work
      },
    });
  }

  onPeriodChange(preset: PeriodPreset): void {
    this.selectedPeriod = preset;

    if (preset === 'custom') {
      return;
    }

    const days = preset === '7d' ? 6 : preset === '30d' ? 29 : 89;
    this.filterFromDate = this.getDaysAgoIsoDate(days);
    this.filterToDate = this.getLocalIsoDate(new Date());
    this.loadSessions();
  }

  onCustomDateChange(): void {
    this.selectedPeriod = 'custom';
    if (this.filterFromDate && this.filterToDate && this.filterFromDate <= this.filterToDate) {
      this.loadSessions();
    }
  }

  loadSessions(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    const from = this.filterFromDate || undefined;
    const to = this.filterToDate || undefined;

    this.workoutApi.getByDateRange(from, to).subscribe({
      next: (list) => {
        const sorted = [...list].sort(
          (a, b) => b.workoutDate.localeCompare(a.workoutDate) || b.id - a.id
        );
        this.sessions.set(sorted);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load workout sessions.');
        this.loading.set(false);
      },
    });
  }

  isSetCompleted(set: WorkoutSetResponse): boolean {
    const trackingType =
      this.exerciseTrackingById.get(set.exerciseId) ?? TrackingType.WeightAndReps;

    if (trackingType === TrackingType.WeightAndReps) {
      return (set.weightKg ?? 0) > 0 && (set.reps ?? 0) > 0;
    }
    if (trackingType === TrackingType.RepsOnly) {
      return (set.reps ?? 0) > 0;
    }
    return (set.durationSeconds ?? 0) > 0;
  }

  getCompletedSetCount(session: WorkoutSessionResponse): number {
    return session.sets.filter((s) => this.isSetCompleted(s)).length;
  }

  getTargetSetCount(session: WorkoutSessionResponse): number {
    if (session.routineId != null) {
      const planned = this.plannedSetsByRoutineId.get(session.routineId);
      if (planned != null && planned > 0) {
        return Math.max(planned, session.sets.length);
      }
    }
    return session.sets.length;
  }

  isSessionComplete(session: WorkoutSessionResponse): boolean {
    if (session.sets.length === 0) {
      return false;
    }

    const allSetsSucceeded = session.sets.every((s) => this.isSetCompleted(s));
    if (!allSetsSucceeded) {
      return false;
    }

    if (session.routineId != null) {
      const planned = this.plannedSetsByRoutineId.get(session.routineId);
      if (planned != null && planned > 0 && session.sets.length < planned) {
        return false;
      }
    }

    return true;
  }

  startSession(): void {
    if (!this.workoutDate || this.creating()) {
      return;
    }

    this.creating.set(true);
    this.errorMessage.set(null);

    this.workoutApi
      .create({
        workoutDate: this.workoutDate,
        routineId: this.selectedRoutineId,
        notes: this.sessionNotes.trim() || null,
      })
      .subscribe({
        next: (created) => {
          this.creating.set(false);
          this.router.navigate(['/workouts', created.id], {
            queryParams: this.selectedRoutineId ? { routineId: this.selectedRoutineId } : {},
          });
        },
        error: (err) => {
          const msg =
            typeof err?.error?.error === 'string'
              ? err.error.error
              : 'Failed to create workout session.';
          this.errorMessage.set(msg);
          this.creating.set(false);
        },
      });
  }

  private getDaysAgoIsoDate(daysAgo: number): string {
    const d = new Date();
    d.setDate(d.getDate() - daysAgo);
    return this.getLocalIsoDate(d);
  }

  private getLocalIsoDate(d: Date): string {
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}