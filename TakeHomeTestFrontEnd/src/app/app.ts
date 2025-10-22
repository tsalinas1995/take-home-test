import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LoanListComponent } from './components/loan-list/loan-list';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, LoanListComponent, HttpClientModule, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private auth = inject(AuthService);
  protected readonly title = signal('TakeHomeTestFrontEnd');

  ngOnInit(): void {
    this.auth.login().subscribe({
      next: () => console.log('Login success'),
      error: err => console.error('Error al hacer login automático', err)
    });
    }
}
