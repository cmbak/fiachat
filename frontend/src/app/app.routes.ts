import { Routes } from '@angular/router';
import { AuthComponent } from './auth/auth.component';
import { AuthMode } from '../types/AuthMode';

export const routes: Routes = [
  {
    path: 'login',
    component: AuthComponent,
    data: { mode: AuthMode.Login },
  },
  {
    path: 'signup',
    component: AuthComponent,
    data: { mode: AuthMode.Signup },
  },
];
