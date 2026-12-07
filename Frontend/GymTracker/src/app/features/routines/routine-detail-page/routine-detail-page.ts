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
import {
  RoutineItemInput,
  RoutineResponse,
  UpdateRoutineRequest,
} from '../../../core/models/routine.models';
import { TrackingType } from '../../../core/models/tracking-type.models';
import { ExerciseApiService } from '../../../core/services/exercise-api.service';
import { RoutineApiService } from '../../../core/services/routine-api.service';

interface EditableRoutineItem {
  clientKey: number;
  id: number | null;
  exerciseId: number | null;
  targetSets: number;
  targetWeightKg: number | null;
  targetReps: number | null;
  targetDurationMinutes: number | null;
  targetDurationRemainderSeconds: number | null;
}

@Component({
  selector: 'app-routine-detail-page',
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
  templateUrl: './routine-detail-page.html',
  styleUrl: './routine-detail-page.css',
})
export class RoutineDetailPageComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly routineApi = inject(RoutineApiService);
  private readonly exerciseApi = inject(ExerciseApiService);
  private readonly confirmationService = inject(ConfirmationService);

  readonly TrackingType = TrackingType;

  readonly routineId = signal<number | null>(null);
  readonly exercises = signal<ExerciseResponse[]>([]);
  readonly items = signal<EditableRoutineItem[]>([]);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly saveError = signal<string | null>(null);
  readonly savedMessage = signal<string | null>(null);

  readonly exerciseById = computed(() => {
    const map = new Map<number, ExerciseResponse>();
    for (const ex of this.exercises()) {
      map.set(ex.id, ex);
    }
    return map;
  });

  readonly canSave = computed(() => {
    if (!this.routineName.trim() || this.saving() || this.loading()) {
      return false;
    }

    return this.items().every(
      (item) => item.exerciseId != null && item.targetSets >= 1
    );
  });

  routineName = '';
  isArchived = false;

  private nextClientKey = 1;

  ngOnInit(): void {
    const rawId = this.route.snapshot.paramMap.get('id');
    const parsedId = rawId ? Number(rawId) : NaN;

    if (!Number.isFinite(parsedId) || parsedId <= 0) {
      this.errorMessage.set('Invalid routine ID.');
      return;
    }

    this.routineId.set(parsedId);
    this.loadExercises();
    this.loadRoutine(parsedId);
  }

  loadExercises(): void {
    this.exerciseApi.getAll().subscribe({
      next: (list) => {
        const sorted = [...list].sort((a, b) =>
          a.name.localeCompare(b.name, undefined, { sensitivity: 'base' })
        );
        this.exercises.set(sorted);
      },
      error: () => {
        // Handled gracefully if empty
      },
    });
  }

  loadRoutine(id: number): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.routineApi.getById(id).subscribe({
      next: (routine) => {
        this.applyRoutineResponse(routine);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load routine.');
        this.loading.set(false);
      },
    });
  }

  getExerciseTrackingType(exerciseId: number | null): TrackingType {
    if (exerciseId == null) {
      return TrackingType.WeightAndReps;
    }
    return this.exerciseById().get(exerciseId)?.trackingType ?? TrackingType.WeightAndReps;
  }

  addItem(): void {
    const firstExercise = this.exercises()[0] ?? null;
    const isDuration = firstExercise?.trackingType === TrackingType.Duration;

    this.savedMessage.set(null);
    this.items.update((current) => [
      ...current,
      {
        clientKey: this.nextClientKey++,
        id: null,
        exerciseId: firstExercise ? firstExercise.id : null,
        targetSets: isDuration ? 1 : 3,
        targetWeightKg: null,
        targetReps: isDuration ? null : 10,
        targetDurationMinutes: isDuration ? 30 : null,
        targetDurationRemainderSeconds: isDuration ? 0 : null,
      },
    ]);
  }

  onItemExerciseChange(index: number, exerciseId: number | null): void {
    const trackingType = this.getExerciseTrackingType(exerciseId);

    this.savedMessage.set(null);
    this.items.update((current) =>
      current.map((item, idx) => {
        if (idx !== index) {
          return item;
        }

        const isDuration = trackingType === TrackingType.Duration;
        return {
          ...item,
          exerciseId,
          targetWeightKg:
            trackingType === TrackingType.WeightAndReps ? item.targetWeightKg : null,
          targetReps: isDuration ? null : (item.targetReps ?? 10),
          targetDurationMinutes: isDuration ? (item.targetDurationMinutes ?? 30) : null,
          targetDurationRemainderSeconds: isDuration
            ? (item.targetDurationRemainderSeconds ?? 0)
            : null,
        };
      })
    );
  }

  moveItem(index: number, delta: -1 | 1): void {
    const targetIndex = index + delta;
    this.savedMessage.set(null);
    this.items.update((current) => {
      if (targetIndex < 0 || targetIndex >= current.length) {
        return current;
      }

      const copy = [...current];
      const [moved] = copy.splice(index, 1);
      copy.splice(targetIndex, 0, moved);
      return copy;
    });
  }

  removeItem(index: number): void {
    this.savedMessage.set(null);
    this.items.update((current) => current.filter((_, idx) => idx !== index));
  }

  saveRoutine(): void {
    const id = this.routineId();
    if (id == null || !this.canSave()) {
      return;
    }

    this.saving.set(true);
    this.saveError.set(null);
    this.savedMessage.set(null);

    const mappedItems: RoutineItemInput[] = this.items().map((item, index) => {
      const trackingType = this.getExerciseTrackingType(item.exerciseId);
      const isDuration = trackingType === TrackingType.Duration;

      return {
        id: item.id,
        exerciseId: item.exerciseId!,
        order: index + 1,
        targetSets: item.targetSets,
        targetWeightKg:
          trackingType === TrackingType.WeightAndReps ? item.targetWeightKg : null,
        targetReps: isDuration ? null : item.targetReps,
        targetDurationSeconds: isDuration
          ? this.combineDurationSeconds(
              item.targetDurationMinutes,
              item.targetDurationRemainderSeconds
            )
          : null,
      };
    });

    const request: UpdateRoutineRequest = {
      name: this.routineName.trim(),
      isArchived: this.isArchived,
      items: mappedItems,
    };

    this.routineApi.update(id, request).subscribe({
      next: (updated) => {
        this.applyRoutineResponse(updated);
        this.saving.set(false);
        this.savedMessage.set('Changes saved.');
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to save routine.';
        this.saveError.set(apiMessage);
        this.saving.set(false);
      },
    });
  }

  confirmDelete(): void {
    const id = this.routineId();
    if (id == null || this.saving()) {
      return;
    }

    this.confirmationService.confirm({
      header: 'Delete Routine',
      message: `Delete "${this.routineName || 'this routine'}"? This cannot be undone.`,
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
        this.performDelete(id);
      },
    });
  }

  private applyRoutineResponse(routine: RoutineResponse): void {
    this.routineName = routine.name;
    this.isArchived = routine.isArchived;

    const ordered = [...routine.items].sort((a, b) => a.order - b.order);
    this.items.set(
      ordered.map((item) => {
        const duration = this.splitDurationSeconds(item.targetDurationSeconds ?? null);
        return {
          clientKey: this.nextClientKey++,
          id: item.id,
          exerciseId: item.exerciseId,
          targetSets: item.targetSets,
          targetWeightKg: item.targetWeightKg ?? null,
          targetReps: item.targetReps ?? null,
          targetDurationMinutes: duration.minutes,
          targetDurationRemainderSeconds: duration.seconds,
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

    const safeTotal = Math.max(0, Math.floor(totalSeconds));
    return {
      minutes: Math.floor(safeTotal / 60),
      seconds: safeTotal % 60,
    };
  }

  private combineDurationSeconds(
    minutes: number | null,
    seconds: number | null
  ): number | null {
    if (minutes == null && seconds == null) {
      return null;
    }

    const total =
      Math.max(0, Math.floor(minutes ?? 0)) * 60 +
      Math.max(0, Math.floor(seconds ?? 0));
    return total > 0 ? total : null;
  }

  private performDelete(id: number): void {
    this.saving.set(true);
    this.saveError.set(null);

    this.routineApi.delete(id).subscribe({
      next: () => {
        this.saving.set(false);
        this.router.navigate(['/routines']);
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to delete routine.';
        this.saveError.set(apiMessage);
        this.saving.set(false);
      },
    });
  }
}