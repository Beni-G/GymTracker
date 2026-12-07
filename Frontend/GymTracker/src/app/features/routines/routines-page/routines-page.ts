import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ButtonDirective } from 'primeng/button';
import { Dialog } from 'primeng/dialog';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { RoutineResponse } from '../../../core/models/routine.models';
import { RoutineApiService } from '../../../core/services/routine-api.service';

type SortDirection = 'asc' | 'desc';

@Component({
  selector: 'app-routines-page',
  imports: [
    FormsModule,
    ButtonDirective,
    Dialog,
    InputText,
    Message,
    TableModule,
  ],
  templateUrl: './routines-page.html',
  styleUrl: './routines-page.css',
})
export class RoutinesPageComponent implements OnInit, OnDestroy {
  private readonly routineApi = inject(RoutineApiService);
  private readonly router = inject(Router);

  readonly routines = signal<RoutineResponse[]>([]);
  readonly includeArchived = signal(false);
  readonly sortDirection = signal<SortDirection>('asc');
  readonly loading = signal(false);
  readonly creating = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly createDialogError = signal<string | null>(null);

  readonly sortedRoutines = computed(() => {
    const direction = this.sortDirection();
    const factor = direction === 'asc' ? 1 : -1;

    return [...this.routines()].sort(
      (a, b) => a.name.localeCompare(b.name, undefined, { sensitivity: 'base' }) * factor
    );
  });

  createDialogVisible = false;
  newRoutineName = '';

  private pressTimer: ReturnType<typeof setTimeout> | null = null;
  private suppressNextClick = false;
  private startX = 0;
  private startY = 0;

  ngOnInit(): void {
    this.loadRoutines();
  }

  ngOnDestroy(): void {
    this.clearPressTimer();
  }

  loadRoutines(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.routineApi.getAll(this.includeArchived()).subscribe({
      next: (items) => {
        this.routines.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load routines.');
        this.loading.set(false);
      },
    });
  }

  toggleIncludeArchived(): void {
    this.includeArchived.update((current) => !current);
    this.loadRoutines();
  }

  toggleSortDirection(): void {
    this.sortDirection.update((current) => (current === 'asc' ? 'desc' : 'asc'));
  }

  openCreateDialog(): void {
    this.newRoutineName = '';
    this.createDialogError.set(null);
    this.createDialogVisible = true;
  }

  createRoutine(): void {
    const trimmed = this.newRoutineName.trim();
    if (!trimmed || this.creating()) {
      return;
    }

    this.creating.set(true);
    this.createDialogError.set(null);

    this.routineApi.create({ name: trimmed }).subscribe({
      next: (created) => {
        this.creating.set(false);
        this.createDialogVisible = false;
        this.router.navigate(['/routines', created.id]);
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.error === 'string'
            ? err.error.error
            : typeof err?.error?.message === 'string'
              ? err.error.message
              : 'Failed to create routine.';
        this.createDialogError.set(apiMessage);
        this.creating.set(false);
      },
    });
  }

  openRoutineDetail(routine: RoutineResponse): void {
    this.router.navigate(['/routines', routine.id]);
  }

  onRowPointerDown(routine: RoutineResponse, event: PointerEvent): void {
    if (event.pointerType === 'mouse' && event.button !== 0) {
      return;
    }

    this.suppressNextClick = false;
    this.startX = event.clientX;
    this.startY = event.clientY;
    this.clearPressTimer();

    this.pressTimer = setTimeout(() => {
      this.suppressNextClick = true;
      this.openRoutineDetail(routine);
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

  onRowClick(routine: RoutineResponse, event: MouseEvent): void {
    if (this.suppressNextClick) {
      this.suppressNextClick = false;
      event.preventDefault();
      event.stopPropagation();
      return;
    }

    this.openRoutineDetail(routine);
  }

  private clearPressTimer(): void {
    if (this.pressTimer !== null) {
      clearTimeout(this.pressTimer);
      this.pressTimer = null;
    }
  }
}