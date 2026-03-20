import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: '',
    loadComponent: () => import('./layout').then(m => m.DefaultLayoutComponent),
    data: { title: 'Home' },
    children: [
      {
        path: 'dashboard',
        loadChildren: () => import('./views/dashboard/routes').then((m) => m.routes)
      },
      {
        path: 'content',
        loadChildren: () => import('./views/content/routes').then((m) => m.routes)
      },
      {
        path: 'system',
        loadChildren: () => import('./views/system/routes').then((m) => m.routes)
      }
    ]
  },
  {
    path: 'auth/login',
    loadComponent: () => import('./views/auth/login/login.component').then(m => m.LoginComponent),
    data: { title: 'Login Page' }
  },

  {
    path: '404',
    loadComponent: () => import('./views/auth/page404/page404.component').then(m => m.Page404Component),
    data: { title: 'Page 404' }
  },
  {
    path: '500',
    loadComponent: () => import('./views/auth/page500/page500.component').then(m => m.Page500Component),
    data: { title: 'Page 500' }
  },
  { path: '**', redirectTo: 'dashboard' }
];
