import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { OverlayModule } from '@angular/cdk/overlay'

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { AuthInterceptor } from './auth.interceptor';

import { AppLayoutComponent } from './layouts/app-layout/app-layout.component';

import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { LoginComponent } from './pages/login/login.component';
import { MatchQueryComponent } from './pages/match-query/match-query.component';
import { OrganizationsComponent } from './pages/organizations/organizations.component';
import { CreateEditOrganizationComponent, PurposeCheckboxDirective } from './pages/create-edit-organization/create-edit-organization.component';
import { QaProcessComponent } from './pages/qa-process/qa-process.component';
import { QaNotContactedComponent } from './pages/qa-not-contacted/qa-not-contacted.component';

import { PromptModalComponent } from './components/prompt-modal/prompt-modal.component';
import { GeoPositionComponent } from './components/geo-position/geo-position.component';

@NgModule({
  declarations: [
    AppComponent,

    AppLayoutComponent,

    DashboardComponent,
    LoginComponent,
    MatchQueryComponent,
    OrganizationsComponent,
    CreateEditOrganizationComponent,
    QaProcessComponent,
    QaNotContactedComponent,

    PromptModalComponent,
    GeoPositionComponent,

    PurposeCheckboxDirective,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    OverlayModule,
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    },
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
