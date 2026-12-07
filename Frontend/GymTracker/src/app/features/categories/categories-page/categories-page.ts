import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConfirmationService } from 'primeng/api';
import { ButtonDirective } from 'primeng/button';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { Dialog } from 'primeng/dialog';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { CategoryResponse } from '../../../core/models/category.models';
import { CategoryApiService } from '../../../core/services/category-api.service';

type SortDirection = 'asc' | 'desc';

@Component({
  selector: 'app-categories-page',
  imports: [
    FormsModule,
    ButtonDirective,
    ConfirmDialog,
    Dialog,
    InputText,
    Message,
    TableModule,
  ],
  templateUrl: './categories-page.html',
  styleUrl: './categories-page.css',
})
export class CategoriesPageComponent implements OnInit, OnDestroy {
  private readonly categoryApi = inject(CategoryApiService);
  private readonly confirmationService = inject(ConfirmationService);

  readonly categories = signal<CategoryResponse[]>([]);
  readonly sortDirection = signal<SortDirection>('asc');
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly dialogError = signal<string | null>(null);
  readonly editingCategory = signal<CategoryResponse | null>(null);

  readonly sortedCategories = computed(() => {
    const direction = this.sortDirection();
    const factor = direction === 'asc' ? 1 : -1;

    return [...this.categories()].sort(
      (a, b) => a.name.localeCompare(b.name, undefined, { sensitivity: 'base' }) * factor
    );
  });

  dialogVisible = false;
  categoryName = '';

  private pressTimer: ReturnType<typeof setTimeout> | null = null;
  private suppressNextClick = false;
  private startX = 0;
  private startY = 0;

  ngOnInit(): void {
    this.loadCategories();
  }

  ngOnDestroy(): void {
    this.clearPressTimer();
  }

  loadCategories(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.categoryApi.getAll().subscribe({
      next: (items) => {
        this.categories.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load categories.');
        this.loading.set(false);
      },
    });
  }

  toggleSortDirection(): void {
    this.sortDirection.update((current) => (current === 'asc' ? 'desc' : 'asc'));
  }

  onRowPointerDown(category: CategoryResponse, event: PointerEvent): void {
    if (event.pointerType === 'mouse' && event.button !== 0) {
      return;
    }

    this.suppressNextClick = false;
    this.startX = event.clientX;
    this.startY = event.clientY;
    this.clearPressTimer();

    this.pressTimer = setTimeout(() => {
      this.suppressNextClick = true;
      this.openEditDialog(category);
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
    this.editingCategory.set(null);
    this.categoryName = '';
    this.dialogError.set(null);
    this.dialogVisible = true;
  }

  openEditDialog(category: CategoryResponse): void {
    this.editingCategory.set(category);
    this.categoryName = category.name;
    this.dialogError.set(null);
    this.dialogVisible = true;
  }

  saveCategory(): void {
    const trimmedName = this.categoryName.trim();
    if (!trimmedName || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.dialogError.set(null);

    const current = this.editingCategory();
    const request$ = current
      ? this.categoryApi.update(current.id, { name: trimmedName })
      : this.categoryApi.create({ name: trimmedName });

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.dialogVisible = false;
        this.loadCategories();
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.message === 'string'
            ? err.error.message
            : 'Failed to save category.';
        this.dialogError.set(apiMessage);
        this.saving.set(false);
      },
    });
  }

  confirmDeleteCurrent(): void {
    const current = this.editingCategory();
    if (!current) {
      return;
    }

    this.dialogVisible = false;
    this.confirmDelete(current);
  }

  confirmDelete(category: CategoryResponse): void {
    this.confirmationService.confirm({
      header: 'Delete Category',
      message: `Delete "${category.name}"? This cannot be undone.`,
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
        this.performDelete(category);
      },
    });
  }

  private performDelete(category: CategoryResponse): void {
    this.saving.set(true);
    this.errorMessage.set(null);

    this.categoryApi.delete(category.id).subscribe({
      next: () => {
        this.categories.update((items) =>
          items.filter((item) => item.id !== category.id)
        );
        this.saving.set(false);
      },
      error: (err) => {
        const apiMessage =
          typeof err?.error?.message === 'string'
            ? err.error.message
            : 'Failed to delete category.';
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