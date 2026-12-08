import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { ButtonDirective } from 'primeng/button';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { InputNumber } from 'primeng/inputnumber';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Select } from 'primeng/select';
import { ExerciseResponse } from '../../../core/models/exercise.models';
import { RoutineResponse } from '../../../core/models/routine.models';
import { TrackingType } from '../../../core/models/tracking-type.models';
import {
  LastExercisePerformance,
  UpdateWorkoutSessionRequest,
  WorkoutSessionResponse,
  WorkoutSetInput,
  WorkoutSetResponse,
} from '../../../core/models/workout-session.models';
import { ExerciseApiService } from '../../../core/services/exercise-api.service';
import { RoutineApiService } from '../../../core/services/routine-api.service';
import { WorkoutSessionApiService } from '../../../core/services/workout-session-api.service';

interface EditableWorkoutSet {
  clientKey: number;
  id: number | null;
  exerciseId: number | null;
  weightKg: number | null;
  reps: number | null;
  durationMinutes: number | null;
  durationRemainderSeconds: number | null;
  notes: string;
  collapsed: boolean;
}

interface ExerciseSetEntry {
  set: EditableWorkoutSet;
  flatIndex: number;
  exerciseSetNumber: number;
}

interface ExerciseGroup {
  groupKey: string;
  exerciseId: number | null;
  exerciseName: string;
  trackingType: TrackingType;
  entries: ExerciseSetEntry[];
  completedCount: number;
  lastPerformance: LastExercisePerformance | null;
}

type SetStatus = 'completed' | 'failed' | 'pending';

@Component({
  selector: 'app-workout-session-detail-page',
  imports: [
    FormsModule,
    RouterLink,
    ButtonDirective,
    ConfirmDialog,
    InputNumber,
    InputText,
    Message,
    Select,
  ],
  templateUrl: './workout-session-detail-page.html',
  styleUrl: './workout-session-detail-page.css',
})
export class WorkoutSessionDetailPageComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly workoutApi = inject(WorkoutSessionApiService);
  private readonly routineApi = inject(RoutineApiService);
  private readonly exerciseApi = inject(ExerciseApiService);
  private readonly confirmationService = inject(ConfirmationService);

  readonly TrackingType = TrackingType;

  readonly sessionId = signal<number | null>(null);
  readonly exercises = signal<ExerciseResponse[]>([]);
  readonly routines = signal<RoutineResponse[]>([]);
  readonly sets = signal<EditableWorkoutSet[]>([]);
  readonly historySessions = signal<WorkoutSessionResponse[]>([]);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly saveError = signal<string | null>(null);
  readonly savedMessage = signal<string | null>(null);

  workoutDate = '';
  routineId: number | null = null;
  notes = '';

  private nextClientKey = 1;
  private autoAppliedRoutinePrefill = false;

  readonly exerciseById = computed(() => {
    const map = new Map<number, ExerciseResponse>();
    for (const ex of this.exercises()) {
      map.set(ex.id, ex);
    }
    return map;
  });

  readonly lastPerformanceByExercise = computed(() => {
    const currentId = this.sessionId();
    const map = new Map<number, LastExercisePerformance>();

    const priorSessions = [...this.historySessions()]
      .filter((s) => s.id !== currentId && s.workoutDate <= this.workoutDate)
      .sort((a, b) => b.workoutDate.localeCompare(a.workoutDate) || b.id - a.id);

    for (const session of priorSessions) {
      const groupedByExercise = new Map<number, WorkoutSetResponse[]>();
      for (const s of session.sets) {
        const list = groupedByExercise.get(s.exerciseId) ?? [];
        list.push(s);
        groupedByExercise.set(s.exerciseId, list);
      }

      for (const [exerciseId, exSets] of groupedByExercise.entries()) {
        if (!map.has(exerciseId)) {
          map.set(exerciseId, {
            workoutDate: session.workoutDate,
            sessionNotes: session.notes,
            sets: [...exSets].sort((a, b) => a.setNumber - b.setNumber),
          });
        }
      }
    }

    return map;
  });

  readonly exerciseGroups = computed<ExerciseGroup[]>(() => {
    const allSets = this.sets();
    const exMap = this.exerciseById();
    const lastMap = this.lastPerformanceByExercise();
    const groups: ExerciseGroup[] = [];
    const groupByExerciseKey = new Map<string, ExerciseGroup>();

    allSets.forEach((row, flatIndex) => {
      const key = row.exerciseId != null ? `ex-${row.exerciseId}` : `unassigned-${row.clientKey}`;
      let group = groupByExerciseKey.get(key);

      if (!group) {
        const ex = row.exerciseId != null ? exMap.get(row.exerciseId) : undefined;
        group = {
          groupKey: key,
          exerciseId: row.exerciseId,
          exerciseName: ex?.name ?? 'Select exercise',
          trackingType: ex?.trackingType ?? TrackingType.WeightAndReps,
          entries: [],
          completedCount: 0,
          lastPerformance: row.exerciseId != null ? (lastMap.get(row.exerciseId) ?? null) : null,
        };
        groupByExerciseKey.set(key, group);
        groups.push(group);
      }

      group.entries.push({
        set: row,
        flatIndex,
        exerciseSetNumber: group.entries.length + 1,
      });

      if (this.getSetStatus(row) === 'completed') {
        group.completedCount++;
      }
    });

    return groups;
  });

  readonly canSave = computed(() => {
    if (!this.workoutDate || this.saving() || this.loading()) {
      return false;
    }

    return this.sets().every((row) => {
      if (row.exerciseId == null) {
        return false;
      }

      const validWeight = row.weightKg == null || row.weightKg >= 0;
      const validReps = row.reps == null || row.reps >= 0;
      const validMinutes = row.durationMinutes == null || row.durationMinutes >= 0;
      const validSeconds =
        row.durationRemainderSeconds == null || row.durationRemainderSeconds >= 0;

      return validWeight && validReps && validMinutes && validSeconds;
    });
  });

  ngOnInit(): void {
    const rawId = this.route.snapshot.paramMap.get('id');
    const parsedId = rawId ? Number(rawId) : NaN;

    if (!Number.isFinite(parsedId) || parsedId <= 0) {
      this.errorMessage.set('Invalid workout session ID.');
      return;
    }

    const queryRoutineId = this.route.snapshot.queryParamMap.get('routineId');
    if (queryRoutineId) {
      const parsedRoutine = Number(queryRoutineId);
      if (Number.isFinite(parsedRoutine) && parsedRoutine > 0) {
        this.routineId = parsedRoutine;
      }
    }

    this.sessionId.set(parsedId);
    this.loadExercises();
    this.loadRoutines();
    this.loadSession(parsedId);
  }

  loadExercises(): void {
    this.exerciseApi.getAll().subscribe({
      next: (list) => {
        const sorted = [...list].sort((a, b) =>
          a.name.localeCompare(b.name, undefined, { sensitivity: 'base' })
        );
        this.exercises.set(sorted);
        this.tryPrefillFromRoutineIfEmpty();
      },
      error: () => {},
    });
  }

  loadRoutines(): void {
    this.routineApi.getAll().subscribe({
      next: (list) => {
        const sorted = [...list].sort((a, b) =>
          a.name.localeCompare(b.name, undefined, { sensitivity: 'base' })
        );
        this.routines.set(sorted);
        this.tryPrefillFromRoutineIfEmpty();
      },
      error: () => {},
    });
  }

  loadSession(id: number): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.workoutApi.getById(id).subscribe({
      next: (session) => {
        this.applySessionResponse(session);
        this.loadHistoryForDate(session.workoutDate);
        this.tryPrefillFromRoutineIfEmpty();
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load workout session.');
        this.loading.set(false);
      },
    });
  }

  loadHistoryForDate(referenceDate: string): void {
    const toDate = referenceDate;
    const base = new Date(`${referenceDate}T00:00:00`);
    base.setDate(base.getDate() - 365);
    const fromDate = `${base.getFullYear()}-${String(base.getMonth() + 1).padStart(2, '0')}-${String(
      base.getDate()
    ).padStart(2, '0')}`;

    this.workoutApi.getByDateRange(fromDate, toDate).subscribe({
      next: (list) => this.historySessions.set(list),
      error: () => {},
    });
  }

  applyRoutineTemplate(): void {
    if (this.routineId == null) {
      return;
    }

    const routine = this.routines().find((r) => r.id === this.routineId);
    if (!routine) {
      return;
    }

    const generated: EditableWorkoutSet[] = [];
    const orderedItems = [...routine.items].sort((a, b) => a.order - b.order);

    for (const item of orderedItems) {
      const count = Math.max(1, item.targetSets);

      for (let s = 0; s < count; s++) {
        generated.push({
          clientKey: this.nextClientKey++,
          id: null,
          exerciseId: item.exerciseId,
          weightKg: null,
          reps: null,
          durationMinutes: null,
          durationRemainderSeconds: null,
          notes: '',
          collapsed: s > 0,
        });
      }
    }

    this.savedMessage.set(null);
    this.sets.set(generated);
  }

  getExerciseTrackingType(exerciseId: number | null): TrackingType {
    if (exerciseId == null) {
      return TrackingType.WeightAndReps;
    }
    return this.exerciseById().get(exerciseId)?.trackingType ?? TrackingType.WeightAndReps;
  }

  hasAnyInput(row: EditableWorkoutSet): boolean {
    return (
      row.weightKg != null ||
      row.reps != null ||
      row.durationMinutes != null ||
      row.durationRemainderSeconds != null ||
      row.notes.trim().length > 0
    );
  }

  isPersistableSet(row: EditableWorkoutSet): boolean {
    if (row.exerciseId == null) {
      return false;
    }

    const trackingType = this.getExerciseTrackingType(row.exerciseId);

    if (trackingType === TrackingType.WeightAndReps) {
      return (
        row.weightKg != null &&
        row.weightKg >= 0 &&
        row.reps != null &&
        row.reps >= 0
      );
    }

    if (trackingType === TrackingType.RepsOnly) {
      const validAddedWeight = row.weightKg == null || row.weightKg >= 0;
      return validAddedWeight && row.reps != null && row.reps >= 0;
    }

    const validAddedWeight = row.weightKg == null || row.weightKg >= 0;
    const totalSeconds = this.combineDurationSeconds(
      row.durationMinutes,
      row.durationRemainderSeconds
    );
    return validAddedWeight && totalSeconds != null && totalSeconds >= 0;
  }

  getSetStatus(row: EditableWorkoutSet): SetStatus {
    if (!this.isPersistableSet(row)) {
      return 'pending';
    }

    const trackingType = this.getExerciseTrackingType(row.exerciseId);

    if (trackingType === TrackingType.WeightAndReps) {
      return (row.weightKg ?? 0) > 0 && (row.reps ?? 0) > 0 ? 'completed' : 'failed';
    }

    if (trackingType === TrackingType.RepsOnly) {
      return (row.reps ?? 0) > 0 ? 'completed' : 'failed';
    }

    const totalSeconds =
      this.combineDurationSeconds(row.durationMinutes, row.durationRemainderSeconds) ?? 0;
    return totalSeconds > 0 ? 'completed' : 'failed';
  }

  toggleSetCollapsed(flatIndex: number): void {
    this.sets.update((current) =>
      current.map((row, idx) =>
        idx === flatIndex ? { ...row, collapsed: !row.collapsed } : row
      )
    );
  }

  setGroupCollapsedState(exerciseId: number | null, collapsed: boolean): void {
    this.sets.update((current) =>
      current.map((row) =>
        row.exerciseId === exerciseId ? { ...row, collapsed } : row
      )
    );
  }

  applyLastSetToRow(flatIndex: number, lastSet: WorkoutSetResponse): void {
    const trackingType = this.getExerciseTrackingType(lastSet.exerciseId);
    const duration = this.splitDurationSeconds(lastSet.durationSeconds ?? null);

    this.savedMessage.set(null);
    this.sets.update((current) =>
      current.map((row, idx) => {
        if (idx !== flatIndex) {
          return row;
        }
        return {
          ...row,
          exerciseId: lastSet.exerciseId,
          weightKg: lastSet.weightKg ?? null,
          reps: trackingType === TrackingType.Duration ? null : (lastSet.reps ?? null),
          durationMinutes: trackingType === TrackingType.Duration ? duration.minutes : null,
          durationRemainderSeconds:
            trackingType === TrackingType.Duration ? duration.seconds : null,
          notes: lastSet.notes ?? row.notes,
        };
      })
    );
  }

  applyAllLastSetsForExercise(exerciseId: number | null): void {
    const last = exerciseId != null ? this.lastPerformanceByExercise().get(exerciseId) ?? null : null;
    if (!last || last.sets.length === 0 || exerciseId == null) {
      return;
    }

    const trackingType = this.getExerciseTrackingType(exerciseId);
    const replacementRows: EditableWorkoutSet[] = last.sets.map((ls, idx) => {
      const duration = this.splitDurationSeconds(ls.durationSeconds ?? null);
      return {
        clientKey: this.nextClientKey++,
        id: null,
        exerciseId,
        weightKg: ls.weightKg ?? null,
        reps: trackingType === TrackingType.Duration ? null : (ls.reps ?? null),
        durationMinutes: trackingType === TrackingType.Duration ? duration.minutes : null,
        durationRemainderSeconds:
          trackingType === TrackingType.Duration ? duration.seconds : null,
        notes: ls.notes ?? '',
        collapsed: idx > 0,
      };
    });

    this.savedMessage.set(null);
    this.sets.update((current) => {
      const firstIdx = current.findIndex((r) => r.exerciseId === exerciseId);
      if (firstIdx === -1) {
        return [...current, ...replacementRows];
      }
      const withoutExercise = current.filter((r) => r.exerciseId !== exerciseId);
      return [
        ...withoutExercise.slice(0, firstIdx),
        ...replacementRows,
        ...withoutExercise.slice(firstIdx),
      ];
    });
  }

  formatLastSetSummary(lastSet: WorkoutSetResponse, exerciseId: number | null): string {
    const trackingType = this.getExerciseTrackingType(exerciseId);
    const parts: string[] = [`Set ${lastSet.setNumber}`];

    if (trackingType === TrackingType.WeightAndReps) {
      if (lastSet.weightKg != null) parts.push(`${lastSet.weightKg} kg`);
      if (lastSet.reps != null) parts.push(`${lastSet.reps} reps`);
    } else if (trackingType === TrackingType.RepsOnly) {
      if (lastSet.weightKg != null && lastSet.weightKg > 0) parts.push(`+${lastSet.weightKg} kg`);
      if (lastSet.reps != null) parts.push(`${lastSet.reps} reps`);
    } else {
      if (lastSet.weightKg != null && lastSet.weightKg > 0) parts.push(`+${lastSet.weightKg} kg`);
      const d = this.splitDurationSeconds(lastSet.durationSeconds ?? null);
      if (d.minutes != null || d.seconds != null) {
        parts.push(`${d.minutes ?? 0}m ${d.seconds ?? 0}s`);
      }
    }

    if (lastSet.notes?.trim()) {
      parts.push(`"${lastSet.notes.trim()}"`);
    }

    return parts.join(' · ');
  }

  formatCurrentSetSummary(row: EditableWorkoutSet): string {
    const status = this.getSetStatus(row);
    if (status === 'pending' && !this.hasAnyInput(row)) {
      return 'Not logged yet';
    }

    const trackingType = this.getExerciseTrackingType(row.exerciseId);
    const parts: string[] = [];

    if (trackingType === TrackingType.WeightAndReps) {
      if (row.weightKg != null) parts.push(`${row.weightKg} kg`);
      if (row.reps != null) parts.push(`${row.reps} reps`);
    } else if (trackingType === TrackingType.RepsOnly) {
      if (row.weightKg != null && row.weightKg > 0) parts.push(`+${row.weightKg} kg`);
      if (row.reps != null) parts.push(`${row.reps} reps`);
    } else {
      if (row.weightKg != null && row.weightKg > 0) parts.push(`+${row.weightKg} kg`);
      if (row.durationMinutes != null || row.durationRemainderSeconds != null) {
        parts.push(`${row.durationMinutes ?? 0}m ${row.durationRemainderSeconds ?? 0}s`);
      }
    }

    if (status === 'failed') {
      parts.push('incomplete');
    } else if (status === 'pending') {
      parts.push('incomplete fields');
    }

    if (row.notes.trim()) {
      parts.push(`"${row.notes.trim()}"`);
    }

    return parts.join(' · ');
  }

  addExerciseGroup(): void {
    const usedIds = new Set(
      this.sets()
        .map((s) => s.exerciseId)
        .filter((id): id is number => id != null)
    );
    const nextExercise =
      this.exercises().find((ex) => !usedIds.has(ex.id)) ?? this.exercises()[0] ?? null;

    this.addSetForExercise(nextExercise?.id ?? null);
  }

  addSetForExercise(exerciseId: number | null): void {
    this.savedMessage.set(null);
    this.sets.update((current) => [
      ...current,
      {
        clientKey: this.nextClientKey++,
        id: null,
        exerciseId,
        weightKg: null,
        reps: null,
        durationMinutes: null,
        durationRemainderSeconds: null,
        notes: '',
        collapsed: false,
      },
    ]);
  }

  onGroupExerciseChange(oldExerciseId: number | null, newExerciseId: number | null): void {
    this.savedMessage.set(null);

    this.sets.update((current) =>
      current.map((row) => {
        if (row.exerciseId !== oldExerciseId) {
          return row;
        }
        return {
          ...row,
          exerciseId: newExerciseId,
          weightKg: null,
          reps: null,
          durationMinutes: null,
          durationRemainderSeconds: null,
        };
      })
    );
  }

  moveSet(flatIndex: number, delta: -1 | 1): void {
    const target = flatIndex + delta;
    this.savedMessage.set(null);
    this.sets.update((current) => {
      if (target < 0 || target >= current.length) {
        return current;
      }
      const copy = [...current];
      const [moved] = copy.splice(flatIndex, 1);
      copy.splice(target, 0, moved);
      return copy;
    });
  }

  removeSet(flatIndex: number): void {
    this.savedMessage.set(null);
    this.sets.update((current) => current.filter((_, idx) => idx !== flatIndex));
  }

  saveSession(): void {
    const id = this.sessionId();
    if (id == null || !this.canSave()) {
      return;
    }

    this.saving.set(true);
    this.saveError.set(null);
    this.savedMessage.set(null);

    const mappedSets: WorkoutSetInput[] = this.sets().map((row, idx) => {
      const trackingType = this.getExerciseTrackingType(row.exerciseId);

      if (trackingType === TrackingType.WeightAndReps) {
        return {
          id: row.id,
          exerciseId: row.exerciseId!,
          setNumber: idx + 1,
          weightKg: row.weightKg ?? 0,
          reps: row.reps ?? 0,
          durationSeconds: null,
          notes: row.notes.trim() || null,
        };
      }

      if (trackingType === TrackingType.RepsOnly) {
        return {
          id: row.id,
          exerciseId: row.exerciseId!,
          setNumber: idx + 1,
          weightKg: row.weightKg,
          reps: row.reps ?? 0,
          durationSeconds: null,
          notes: row.notes.trim() || null,
        };
      }

      return {
        id: row.id,
        exerciseId: row.exerciseId!,
        setNumber: idx + 1,
        weightKg: row.weightKg,
        reps: null,
        durationSeconds:
          this.combineDurationSeconds(row.durationMinutes, row.durationRemainderSeconds) ?? 0,
        notes: row.notes.trim() || null,
      };
    });

    const request: UpdateWorkoutSessionRequest = {
      workoutDate: this.workoutDate,
      routineId: this.routineId,
      notes: this.notes.trim() || null,
      sets: mappedSets,
    };

    this.workoutApi.update(id, request).subscribe({
      next: (updated) => {
        this.applySessionResponse(updated);
        this.saving.set(false);
        this.savedMessage.set('Changes saved.');
      },
      error: (err) => {
        const msg =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to save workout session.';
        this.saveError.set(msg);
        this.saving.set(false);
      },
    });
  }

  confirmDelete(): void {
    const id = this.sessionId();
    if (id == null || this.saving()) {
      return;
    }

    this.confirmationService.confirm({
      header: 'Delete Session',
      message: `Delete workout session from ${this.workoutDate || 'this date'}?`,
      icon: 'pi pi-exclamation-triangle',
      rejectButtonProps: {
        label: 'Cancel',
        severity: 'secondary',
        text: true,
      },
      acceptButtonProps: {
        label: 'Delete',
        severity: 'danger',
      },
      accept: () => {
        this.saving.set(true);
        this.workoutApi.delete(id).subscribe({
          next: () => {
            this.saving.set(false);
            this.router.navigate(['/workouts']);
          },
          error: () => {
            this.saveError.set('Failed to delete session.');
            this.saving.set(false);
          },
        });
      },
    });
  }

  private tryPrefillFromRoutineIfEmpty(): void {
    if (
      this.autoAppliedRoutinePrefill ||
      this.routineId == null ||
      this.sets().length > 0 ||
      this.routines().length === 0 ||
      this.exercises().length === 0
    ) {
      return;
    }

    this.autoAppliedRoutinePrefill = true;
    this.applyRoutineTemplate();
  }

  private applySessionResponse(session: WorkoutSessionResponse): void {
    this.workoutDate = session.workoutDate;
    this.routineId = session.routineId ?? this.routineId;
    this.notes = session.notes ?? '';

    const ordered = [...session.sets].sort((a, b) => a.setNumber - b.setNumber);
    this.sets.set(
      ordered.map((s, idx) => {
        const duration = this.splitDurationSeconds(s.durationSeconds ?? null);
        return {
          clientKey: this.nextClientKey++,
          id: s.id,
          exerciseId: s.exerciseId,
          weightKg: s.weightKg ?? null,
          reps: s.reps ?? null,
          durationMinutes: duration.minutes,
          durationRemainderSeconds: duration.seconds,
          notes: s.notes ?? '',
          collapsed: idx > 0,
        };
      })
    );
  }

  private splitDurationSeconds(totalSeconds: number | null): {
    minutes: number | null;
    seconds: number | null;
  } {
    if (totalSeconds == null) {
      return { minutes: null, seconds: null };
    }
    const safe = Math.max(0, Math.floor(totalSeconds));
    return {
      minutes: Math.floor(safe / 60),
      seconds: safe % 60,
    };
  }

  private combineDurationSeconds(
    minutes: number | null,
    seconds: number | null
  ): number | null {
    if (minutes == null && seconds == null) {
      return null;
    }
    return Math.max(0, Math.floor(minutes ?? 0)) * 60 + Math.max(0, Math.floor(seconds ?? 0));
  }
}