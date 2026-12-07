import { Routes } from '@angular/router';

export const routes: Routes = [
    { path: '', redirectTo: 'categories', pathMatch: 'full' },
    {
        path: 'categories',
        loadComponent: () =>
            import('./features/categories/categories-page/categories-page').then(
                (m) => m.CategoriesPageComponent
            ),
    },
    {
        path: 'exercises',
        loadComponent: () =>
            import('./features/exercises/exercises-page/exercises-page').then(
                (m) => m.ExercisesPageComponent
            ),
    },
    {
        path: 'routines',
        loadComponent: () =>
            import('./features/routines/routines-page/routines-page').then(
                (m) => m.RoutinesPageComponent
            ),
    },
    {
        path: 'routines/:id',
        loadComponent: () =>
            import('./features/routines/routine-detail-page/routine-detail-page').then(
                (m) => m.RoutineDetailPageComponent
            ),
    },
];
