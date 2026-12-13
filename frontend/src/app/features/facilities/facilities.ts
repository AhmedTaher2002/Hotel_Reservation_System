import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api, Facility, Paged } from '../../core/api';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-facilities',
  imports: [FormsModule],
  template: `
    <h1>Facilities</h1>

    @if (auth.isStaff()) {
      <form class="card inline-form" (ngSubmit)="create()">
        <h2>Add a facility</h2>
        <div class="ds-field"><label class="ds-label">Name</label><input class="ds-input" name="name" [(ngModel)]="name" required></div>
        <div class="ds-btns"><button class="ds-btn ds-primary" [disabled]="busy() || !name">Add</button></div>
        @if (error()) { <p class="err" role="alert">{{ error() }}</p> }
      </form>
    }

    <section class="card">
      @if (loading()) {
        <p class="muted">Loading facilities...</p>
      } @else if (facilities().length === 0) {
        <p class="muted">No facilities yet.</p>
      } @else {
        <table>
          <thead><tr><th>Facility</th><th>Rooms offering it</th>@if (auth.isStaff()) {<th></th>}</tr></thead>
          <tbody>
            @for (facility of facilities(); track facility.id) {
              <tr>
                <td><strong>{{ facility.name }}</strong></td>
                <td class="muted">{{ facility.roomIds.length }}</td>
                @if (auth.isStaff()) {
                  <td class="row-actions">
                    @if (auth.isAdmin()) { <button class="ds-btn danger-btn" type="button" (click)="remove(facility)">Delete</button> }
                  </td>
                }
              </tr>
            }
          </tbody>
        </table>
      }
    </section>
  `,
})
export class FacilitiesPage {
  private api = inject(Api);
  readonly auth = inject(AuthService);

  readonly facilities = signal<Facility[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly error = signal('');
  name = '';

  constructor() { this.load(); }

  load() {
    this.loading.set(true);
    this.api.get<Paged<Facility>>('/facilities', { pageSize: 100 }).subscribe({
      next: (page) => { this.facilities.set(page.items); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
  }

  create() {
    if (!this.name) return;
    this.busy.set(true);
    this.error.set('');
    this.api.post<void>('/facilities', { name: this.name, roomIds: [] }).subscribe({
      next: () => { this.busy.set(false); this.name = ''; this.load(); },
      error: (err) => { this.busy.set(false); this.error.set(err?.error?.detail || 'The facility could not be added.'); },
    });
  }

  remove(facility: Facility) {
    this.api.del<void>(`/facilities/${facility.id}`).subscribe({ next: () => this.load() });
  }
}
