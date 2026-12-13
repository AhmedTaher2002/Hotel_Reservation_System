import { Injectable, computed, inject, signal } from '@angular/core';
import { Api, Me, Session } from './api';

const TOKEN_KEY = 'hotel.token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = inject(Api);

  private readonly tokenSignal = signal<string | null>(localStorage.getItem(TOKEN_KEY));

  readonly me = signal<Me | null>(null);
  readonly role = computed(() => this.me()?.roles?.[0] ?? null);
  readonly isSignedIn = computed(() => !!this.tokenSignal());
  readonly isStaff = computed(() => ['Admin', 'Staff'].includes(this.role() ?? ''));
  readonly isAdmin = computed(() => this.role() === 'Admin');

  get token(): string | null { return this.tokenSignal(); }

  login(email: string, password: string) {
    return this.api.post<Session>('/auth/login', { email, password });
  }

  register(body: { firstName: string; lastName: string; userName: string; email: string; password: string; phoneNumber?: string }) {
    return this.api.post<Session>('/auth/register', body);
  }

  store(session: Session) { localStorage.setItem(TOKEN_KEY, session.token); this.tokenSignal.set(session.token); }

  loadMe() { return this.api.get<Me>('/auth/me'); }

  clear() { localStorage.removeItem(TOKEN_KEY); this.tokenSignal.set(null); this.me.set(null); }
}
