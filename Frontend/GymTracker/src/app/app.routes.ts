import { Routes } from '@angular/router';

export const routes: Routes = [
    { path: '', redirectTo: 'categories', pathMatch: 'full' },
    {
        path: 'categories',
        loadComponent: () =>
            import('./features/categories/pages/categories-page/categories-page').then(
                (m) => m.CategoriesPageComponent
            ),
    },
    
    {
        path: 'exercises',
        loadComponent: () =>
            import('./features/exercises/pages/exercises-page/exercises-page').then(
                (m) => m.ExercisesPageComponent
            ),
    },

    {
        path: 'routines',
        loadComponent: () =>
            import('./features/routines/pages/routines-page/routines-page').then(
                (m) => m.RoutinesPageComponent
            ),
    },
    {
        path: 'routines/:id',
        loadComponent: () =>
            import('./features/routines/pages/routine-detail-page/routine-detail-page').then(
                (m) => m.RoutineDetailPageComponent
            ),
    },

    {
        path: 'workouts',
        loadComponent: () =>
            import('./features/workouts/pages/workouts-page/workouts-page').then(
                (m) => m.WorkoutsPageComponent
            ),
    },
    {
        path: 'workouts/:id',
        loadComponent: () =>
            import(
                './features/workouts/pages/workout-session-detail-page/workout-session-detail-page'
            ).then((m) => m.WorkoutSessionDetailPageComponent),
    },
];
