import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  template: `
    <div class="auth-split">
      <div class="auth-hero">
        <div class="auth-hero-inner">
          <div class="brand-hero"><img src="logo.svg" alt="" width="52" height="52"><span>Grand Horizon</span></div>
          <h2>Every room, every booking, one desk.</h2>
          <p>Rooms, facilities, offers, reservations and guest reviews in one place, for the front desk and the back office.</p>
        </div>
      </div>

      <div class="auth-pane">
        <form class="card login-card" (ngSubmit)="submit()">
          <span class="eyebrow"><i class="fa-solid fa-bell-concierge" aria-hidden="true"></i>Welcome back</span>
          <h1>Sign in</h1>

          <div class="ds-field">
            <label class="ds-label" for="email">Email</label>
            <input class="ds-input" id="email" name="email" type="email" [(ngModel)]="email" autocomplete="username" required>
          </div>
          <div class="ds-field">
            <label class="ds-label" for="password">Password</label>
            <input class="ds-input" id="password" name="password" type="password" [(ngModel)]="password" autocomplete="current-password" required>
          </div>

          @if (error()) { <p class="err" role="alert">{{ error() }}</p> }

          <button class="ds-btn ds-primary auth-submit" [disabled]="busy() || !email || !password">
            {{ busy() ? 'Signing in...' : 'Sign in' }}
          </button>

          <p class="muted login-note">Demo accounts: admin&#64;hotel.local, staff&#64;hotel.local, guest&#64;hotel.local, password Passw0rd!</p>
        </form>
      </div>
    </div>
  `,
})
export class LoginPage {
  private auth = inject(AuthService);
  private router = inject(Router);

  email = '';
  password = '';
  readonly busy = signal(false);
  readonly error = signal('');

  submit() {
    if (!this.email || !this.password) return;
    this.busy.set(true);
    this.error.set('');
    this.auth.login(this.email.trim(), this.password).subscribe({
      next: (session) => {
        this.auth.store(session);
        this.auth.loadMe().subscribe({
          next: (me) => { this.auth.me.set(me); this.router.navigateByUrl('/'); },
          error: () => { this.busy.set(false); this.error.set('Signed in, but the profile could not be read.'); },
        });
      },
      error: (err) => {
        this.busy.set(false);
        this.error.set(err?.status === 401 ? 'That email and password do not match an account.' : 'Sign in failed. Check the server and try again.');
      },
    });
  }
}
