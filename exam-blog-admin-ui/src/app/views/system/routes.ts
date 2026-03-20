import { Routes } from '@angular/router';
import '@angular/localize/init';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./system.component').then((m) => m.SystemComponent),
    children: [
      {
        path: 'users',
        loadComponent: () =>
          import('./users/user.component').then(m => m.UserComponent),
        data: {
          title: 'Users'
        }
      },
      {
        path: 'roles',
        loadComponent: () =>
          import('./roles/roles.component').then(m => m.RoleComponent),
        data: {
          title: 'Roles'
        }
      }
    ]
  }
];