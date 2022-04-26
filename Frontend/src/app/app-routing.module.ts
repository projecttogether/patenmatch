import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AppLayoutComponent } from './layouts/app-layout/app-layout.component';

import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { LoginComponent } from './pages/login/login.component';
import { MatchQueryComponent } from './pages/match-query/match-query.component';
import { CreateOrganizationComponent } from './pages/create-organization/create-organization.component';
import { OrganizationsComponent } from './pages/organizations/organizations.component';

const routes: Routes = [
  // App routes (that have a full page layout incl. menus)
  {
    path: '',
    component: AppLayoutComponent,
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: DashboardComponent },
      { path: 'matchquery', component: MatchQueryComponent },
      { path: 'organizations', component: OrganizationsComponent },
      { path: 'create-organization', component: CreateOrganizationComponent },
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
