import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';
import { navigation } from './core/navigation';
import { ThemeService } from './core/theme.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  styleUrl: './app.css',
  template: `
    @if (!auth.isSignedIn()) {
      <router-outlet />
    } @else {
      <div class="shell">
        <div class="scrim" [class.show]="menuOpen()" (click)="menuOpen.set(false)"></div>

        <aside class="side" [class.open]="menuOpen()">
          <a class="brand" routerLink="/"><img src="logo.svg" alt="" width="34" height="34"><span>Grand Horizon</span></a>

          <nav>
            @for (group of visibleGroups(); track group.label) {
              <div class="grp open">
                <div class="sec">
                  <i class="fa-solid grp-ico" [class]="group.icon" aria-hidden="true"></i>{{ group.label }}
                </div>
                <div class="grp-links">
                  @for (link of group.links; track link.path) {
                    <a [routerLink]="link.path" routerLinkActive="on" [routerLinkActiveOptions]="{ exact: link.path === '/' }" (click)="menuOpen.set(false)">
                      <i class="fa-solid" [class]="link.icon" aria-hidden="true"></i><span>{{ link.label }}</span>
                    </a>
                  }
                </div>
              </div>
            }
          </nav>

          <footer class="side-foot">
            <div class="ds-head"><img src="logo.svg" alt="" width="26" height="26"><strong>Dev Squad Solutions</strong></div>
            <div class="ds-tag">Build. Solve. Create.</div>
          </footer>
        </aside>

        <div class="body">
          <header style="display:flex;flex-direction:row;align-items:center;gap:10px;width:100%;padding:10px 20px;background:var(--card);border-bottom:1px solid var(--card-border);position:sticky;top:0;z-index:10">
            <button class="burger" type="button" (click)="menuOpen.set(!menuOpen())" aria-label="Menu" style="display:none">
              <i class="fa-solid fa-bars" aria-hidden="true"></i>
            </button>
            <span style="flex:1 1 auto"></span>
            <button type="button" (click)="theme.toggle()" [attr.aria-label]="theme.theme() === 'dark' ? 'Switch to light' : 'Switch to dark'" style="width:38px;height:38px;border-radius:12px;border:1px solid var(--card-border);background:var(--card);color:var(--ink);display:grid;place-items:center;cursor:pointer">
              <i class="fa-solid" [class]="theme.theme() === 'dark' ? 'fa-sun' : 'fa-moon'" aria-hidden="true"></i>
            </button>
            <span style="display:inline-grid;place-items:center;width:30px;height:30px;border-radius:50%;background:var(--grad);color:#fff;font-size:.8rem">{{ initials() }}</span>
            <span style="display:grid;line-height:1.15">
              <strong style="font-size:.9rem">{{ auth.me()?.name }}</strong>
              <small style="color:var(--mut);font-size:.72rem">{{ auth.role() }}</small>
            </span>
            <button type="button" (click)="signOut()" aria-label="Sign out" title="Sign out" style="width:38px;height:38px;border-radius:12px;border:1px solid var(--card-border);background:var(--card);color:var(--ink);display:grid;place-items:center;cursor:pointer">
              <i class="fa-solid fa-arrow-right-from-bracket" aria-hidden="true"></i>
            </button>
          </header>

          <main><router-outlet /></main>
        </div>
      </div>
    }
  `,
})
export class App {
  readonly auth = inject(AuthService);
  readonly theme = inject(ThemeService);
  private router = inject(Router);
  readonly menuOpen = signal(false);

  readonly visibleGroups = computed(() =>
    navigation
      .map((group) => ({
        ...group,
        links: group.links.filter((link) =>
          link.adminOnly ? this.auth.isAdmin() : link.staffOnly ? this.auth.isStaff() : true,
        ),
      }))
      .filter((group) => group.links.length > 0),
  );

  readonly initials = computed(() => {
    const name = this.auth.me()?.name ?? '';
    return name.slice(0, 2).toUpperCase();
  });

  signOut() {
    this.auth.clear();
    this.router.navigateByUrl('/login');
  }
}
