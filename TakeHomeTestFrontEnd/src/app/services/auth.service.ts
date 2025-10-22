import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { appSettings } from '../app.settings';


export interface AuthResponse {
  token: string;
}

export interface LoginDto {
  username: string;
  password: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
private authUrl = appSettings.auth.loginUrl;

private defaultCredentials = appSettings.auth.defaultCredentials;

  constructor(private http: HttpClient) {}

  login(credentials: LoginDto = this.defaultCredentials): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(this.authUrl, credentials).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  getDefaultCredentials(): LoginDto {
    return this.defaultCredentials;
  }
}
