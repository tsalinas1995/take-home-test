import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { HttpClientModule, provideHttpClient, withInterceptors } from '@angular/common/http';
import { importProvidersFrom } from '@angular/core';
import { provideRouter } from '@angular/router';
import { JwtInterceptor } from './app/services/auth.interceptor';


bootstrapApplication(App, {
  providers: [
    importProvidersFrom(HttpClientModule),
    provideHttpClient(withInterceptors([JwtInterceptor])),
    provideRouter([]),
    ...appConfig.providers 
  ]
}).catch(err => console.error(err));
