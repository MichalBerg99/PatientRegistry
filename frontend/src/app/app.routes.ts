import { Routes } from '@angular/router';
import { Login } from './login/login';
import { PatientRegistry } from './patient-registry/patient-registry';
import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'patients', component: PatientRegistry, canActivate: [authGuard] },
  { path: '', pathMatch: 'full', redirectTo: 'patients' },
  { path: '**', redirectTo: 'patients' },
];
