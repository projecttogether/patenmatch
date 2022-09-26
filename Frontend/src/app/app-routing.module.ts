import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AppLayoutComponent } from './layouts/app-layout/app-layout.component';

import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { LoginComponent } from './pages/login/login.component';
import { MatchQueryComponent } from './pages/match-query/match-query.component';
import { OrganizationsComponent } from './pages/organizations/organizations.component';
import { CreateEditOrganizationComponent } from './pages/create-edit-organization/create-edit-organization.component';
import { QaProcessComponent } from './pages/qa-process/qa-process.component';
import { QaNotContactedComponent } from './pages/qa-not-contacted/qa-not-contacted.component';

import { AuthGuard } from './auth.guard';

const routes: Routes = [
  // App routes (that have a full page layout incl. menus)
  {
    path: '',
    component: AppLayoutComponent,
    canActivate: [AuthGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: DashboardComponent },

      { path: 'matchquery', component: MatchQueryComponent },

      { path: 'organizations', component: OrganizationsComponent },
      { path: 'create-organization', component: CreateEditOrganizationComponent },
      { path: 'organization/:id', component: CreateEditOrganizationComponent },

      { path: 'qa-process', component: QaProcessComponent },
      { path: 'qa-not-contacted', component: QaNotContactedComponent },
    ]
  },

  // No layout
  { path: 'login', component: LoginComponent },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
