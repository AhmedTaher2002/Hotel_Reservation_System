import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/guards';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/login/login').then((m) => m.LoginPage) },
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: '', loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.DashboardPage) },
      { path: 'rooms', loadComponent: () => import('./features/rooms/rooms').then((m) => m.RoomsPage) },
      { path: 'facilities', loadComponent: () => import('./features/facilities/facilities').then((m) => m.FacilitiesPage) },
      { path: 'offers', loadComponent: () => import('./features/offers/offers').then((m) => m.OffersPage) },
      { path: 'reservations', loadComponent: () => import('./features/reservations/reservations').then((m) => m.ReservationsPage) },
      { path: 'feedback', canActivate: [roleGuard(['Admin', 'Staff'])], loadComponent: () => import('./features/feedback/feedback').then((m) => m.FeedbackPage) },
    ],
  },
  { path: '**', redirectTo: '' },
];
