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
];
