import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { ButtonDirective } from 'primeng/button';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { Dialog } from 'primeng/dialog';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Select } from 'primeng/select';
import { TableModule } from 'primeng/table';
import { CategoryResponse } from '../../../core/models/category.models';
import { ExerciseResponse, TrackingType } from '../../../core/models/exercise.models';
import { CategoryApiService } from '../../../core/services/category-api.service';
import { ExerciseApiService } from '../../../core/services/exercise-api.service';

type SortDirection = 'asc' | 'desc';
type SortBy = 'name' | 'category';

interface TrackingTypeOption {
  label: string;
  value: TrackingType;
}

const TRACKING_TYPE_OPTIONS: TrackingTypeOption[] = [
  { label: 'Weight & Reps', value: TrackingType.WeightAndReps },
  { label: 'Reps Only', value: TrackingType.RepsOnly },
  { label: 'Duration', value: TrackingType.Duration },
];

const TRACKING_TYPE_LABELS: Record<TrackingType, string> = {
  [TrackingType.WeightAndReps]: 'Weight & Reps',
  [TrackingType.RepsOnly]: 'Reps Only',
  [TrackingType.Duration]: 'Duration',
};

@Component({
  selector: 'app-exercises-page',
  imports: [
    FormsModule,
    RouterLink,
    ButtonDirective,
    ConfirmDialog,
    Dialog,
    InputText,
    Message,
    Select,
    TableModule,
  ],
  templateUrl: './exercises-page.html',
  styleUrl: './exercises-page.css',
})
export class ExercisesPageComponent implements OnInit, OnDestroy {
  private readonly exerciseApi = inject(ExerciseApiService);
  private readonly categoryApi = inject(CategoryApiService);
  private readonly confirmationService = inject(ConfirmationService);

  readonly trackingTypeOptions = TRACKING_TYPE_OPTIONS;

  readonly exercises = signal<ExerciseResponse[]>([]);
  readonly categories = signal<CategoryResponse[]>([]);
  readonly selectedCategoryId = signal<number | null>(null);
  readonly sortBy = signal<SortBy>('name');
  readonly sortDirection = signal<SortDirection>('asc');
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly creatingCategory = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly dialogError = signal<string | null>(null);
  readonly inlineCategoryError = signal<string | null>(null);
  readonly editingExercise = signal<ExerciseResponse | null>(null);

  readonly categoryNameById = computed(() => {
    const map = new Map<number, string>();
    for (const cat of this.categories()) {
      map.set(cat.id, cat.name);
    }
    return map;
  });

  readonly filterOptions = computed(() => [
    { label: 'All Categories', value: null as number | null },
    ...this.categories().map((cat) => ({ label: cat.name, value: cat.id as number | null })),
  ]);

  readonly sortedExercises = computed(() => {
    const direction = this.sortDirection();
    const factor = direction === 'asc' ? 1 : -1;
    const mode = this.sortBy();
    const categoryMap = this.categoryNameById();

    return [...this.exercises()].sort((a, b) => {
      if (mode === 'category') {
        const catA = categoryMap.get(a.categoryId) ?? '';
        const catB = categoryMap.get(b.categoryId) ?? '';
        const catCompare = catA.localeCompare(catB, undefined, { sensitivity: 'base' });
        if (catCompare !== 0) {
          return catCompare * factor;
        }
      }

      return a.name.localeCompare(b.name, undefined, { sensitivity: 'base' }) * factor;
    });
  });

  dialogVisible = false;
  exerciseName = '';
  exerciseCategoryId: number | null = null;
  exerciseTrackingType: TrackingType = TrackingType.WeightAndReps;
  exerciseDefaultNotes = '';

  quickAddCategoryOpen = false;
  newCategoryName = '';

  private pressTimer: ReturnType<typeof setTimeout> | null = null;
  private suppressNextClick = false;
  private startX = 0;
  private startY = 0;

  ngOnInit(): void {
    this.loadCategories();
    this.loadExercises();
  }

  ngOnDestroy(): void {
    this.clearPressTimer();
  }

  loadCategories(): void {
    this.categoryApi.getAll().subscribe({
      next: (items) => this.categories.set(items),
      error: () => {
        // Non-blocking if exercises load independently
      },
    });
  }

  loadExercises(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.exerciseApi.getAll(this.selectedCategoryId()).subscribe({
      next: (items) => {
        this.exercises.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load exercises.');
        this.loading.set(false);
      },
    });
  }

  onFilterChange(categoryId: number | null): void {
    this.selectedCategoryId.set(categoryId);
    this.loadExercises();
  }

  toggleSortBy(): void {
    this.sortBy.update((current) => (current === 'name' ? 'category' : 'name'));
  }

  toggleSortDirection(): void {
    this.sortDirection.update((current) => (current === 'asc' ? 'desc' : 'asc'));
  }

  getCategoryName(categoryId: number): string {
    return this.categoryNameById().get(categoryId) ?? 'Uncategorized';
  }

  getTrackingTypeLabel(trackingType: TrackingType): string {
    return TRACKING_TYPE_LABELS[trackingType] ?? 'Weight & Reps';
  }

  onRowPointerDown(exercise: ExerciseResponse, event: PointerEvent): void {
    if (event.pointerType === 'mouse' && event.button !== 0) {
      return;
    }

    this.suppressNextClick = false;
    this.startX = event.clientX;
    this.startY = event.clientY;
    this.clearPressTimer();

    this.pressTimer = setTimeout(() => {
      this.suppressNextClick = true;
      this.openEditDialog(exercise);
    }, 500);
  }

  onRowPointerMove(event: PointerEvent): void {
    if (this.pressTimer === null) {
      return;
    }

    const movedX = Math.abs(event.clientX - this.startX);
    const movedY = Math.abs(event.clientY - this.startY);

    if (movedX > 10 || movedY > 10) {
      this.clearPressTimer();
    }
  }

  onRowPointerUp(): void {
    this.clearPressTimer();
  }

  onRowClick(event: MouseEvent): void {
    if (this.suppressNextClick) {
      this.suppressNextClick = false;
      event.preventDefault();
      event.stopPropagation();
    }
  }

  openCreateDialog(): void {
    this.editingExercise.set(null);
    this.exerciseName = '';
    this.exerciseCategoryId =
      this.selectedCategoryId() ?? this.categories()[0]?.id ?? null;
    this.exerciseTrackingType = TrackingType.WeightAndReps;
    this.exerciseDefaultNotes = '';
    this.dialogError.set(null);
    this.closeQuickAddCategory();
    this.dialogVisible = true;
  }

  openEditDialog(exercise: ExerciseResponse): void {
    this.editingExercise.set(exercise);
    this.exerciseName = exercise.name;
    this.exerciseCategoryId = exercise.categoryId;
    this.exerciseTrackingType = exercise.trackingType;
    this.exerciseDefaultNotes = exercise.defaultNotes ?? '';
    this.dialogError.set(null);
    this.closeQuickAddCategory();
    this.dialogVisible = true;
  }

  toggleQuickAddCategory(): void {
    if (this.quickAddCategoryOpen) {
      this.closeQuickAddCategory();
    } else {
      this.newCategoryName = '';
      this.inlineCategoryError.set(null);
      this.quickAddCategoryOpen = true;
    }
  }

  closeQuickAddCategory(): void {
    this.quickAddCategoryOpen = false;
    this.newCategoryName = '';
    this.inlineCategoryError.set(null);
  }

  createInlineCategory(): void {
    const trimmed = this.newCategoryName.trim();
    if (!trimmed || this.creatingCategory()) {
      return;
    }

    const duplicate = this.categories().find(
      (cat) => cat.name.trim().toLowerCase() === trimmed.toLowerCase()
    );
    if (duplicate) {
      this.exerciseCategoryId = duplicate.id;
      this.closeQuickAddCategory();
      return;
    }

    this.creatingCategory.set(true);
    this.inlineCategoryError.set(null);

    this.categoryApi.create({ name: trimmed }).subscribe({
      next: (created) => {
        this.categories.update((items) => [...items, created]);
        this.exerciseCategoryId = created.id;
        this.creatingCategory.set(false);
        this.closeQuickAddCategory();
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to create category.';
        this.inlineCategoryError.set(apiMessage);
        this.creatingCategory.set(false);
      },
    });
  }

  saveExercise(): void {
    const trimmedName = this.exerciseName.trim();
    const categoryId = this.exerciseCategoryId;
    if (!trimmedName || categoryId == null || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.dialogError.set(null);

    const trimmedNotes = this.exerciseDefaultNotes.trim();
    const payload = {
      name: trimmedName,
      categoryId,
      trackingType: this.exerciseTrackingType,
      defaultNotes: trimmedNotes ? trimmedNotes : null,
    };

    const current = this.editingExercise();
    const request$ = current
      ? this.exerciseApi.update(current.id, payload)
      : this.exerciseApi.create(payload);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.dialogVisible = false;
        this.closeQuickAddCategory();
        this.loadExercises();
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to save exercise.';
        this.dialogError.set(apiMessage);
        this.saving.set(false);
      },
    });
  }

  confirmDeleteCurrent(): void {
    const current = this.editingExercise();
    if (!current) {
      return;
    }

    this.dialogVisible = false;
    this.confirmDelete(current);
  }

  confirmDelete(exercise: ExerciseResponse): void {
    this.confirmationService.confirm({
      header: 'Delete Exercise',
      message: `Delete "${exercise.name}"? This cannot be undone.`,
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
        this.performDelete(exercise);
      },
    });
  }

  private performDelete(exercise: ExerciseResponse): void {
    this.saving.set(true);
    this.errorMessage.set(null);

    this.exerciseApi.delete(exercise.id).subscribe({
      next: () => {
        this.exercises.update((items) =>
          items.filter((item) => item.id !== exercise.id)
        );
        this.saving.set(false);
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to delete exercise.';
        this.errorMessage.set(apiMessage);
        this.saving.set(false);
      },
    });
  }

  private clearPressTimer(): void {
    if (this.pressTimer !== null) {
      clearTimeout(this.pressTimer);
      this.pressTimer = null;
    }
  }
}