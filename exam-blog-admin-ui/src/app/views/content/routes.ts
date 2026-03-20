import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'post-categories',
    loadComponent: () =>
      import('./post-categories/post-categories.component')
        .then(m => m.PostCategoriesComponent)
  },
  {
    path: 'posts',
    loadComponent: () =>
      import('./posts/post.component')
        .then(m => m.PostComponent)
  },
  {
    path: 'series',
    loadComponent: () =>
      import('./series/series.component')
        .then(m => m.SeriesComponent)
  },
  {
    path: 'royalty',
    loadComponent: () =>
      import('./royalty/royalty.component')
        .then(m => m.RoyaltyComponent)
  }
];