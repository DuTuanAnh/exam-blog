import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./post-categories.component').then((m) => m.PostCategoriesComponent),
    data: {
      title: $localize`Content`
    }
  }
];