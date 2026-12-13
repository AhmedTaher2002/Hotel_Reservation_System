import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SlicePipe } from '@angular/common';
import { Api, Offer, Paged, Room } from '../../core/api';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-offers',
  imports: [FormsModule, SlicePipe],
  template: `
    <h1>Offers</h1>

    @if (auth.isStaff()) {
      <form class="card inline-form" (ngSubmit)="create()">
        <h2>New offer</h2>
        <div class="ds-field"><label class="ds-label">Title</label><input class="ds-input" name="title" [(ngModel)]="form.title" required></div>
        <div class="ds-field"><label class="ds-label">Starts</label><input class="ds-input" type="date" name="start" [(ngModel)]="form.startDate" required></div>
        <div class="ds-field"><label class="ds-label">Ends</label><input class="ds-input" type="date" name="end" [(ngModel)]="form.endDate" required></div>
        <div class="ds-field"><label class="ds-label">Discount %</label><input class="ds-input" type="number" name="discount" [(ngModel)]="form.discountPercentage" required></div>
        <div class="ds-btns"><button class="ds-btn ds-primary" [disabled]="busy()">Create offer</button></div>
        @if (error()) { <p class="err" role="alert">{{ error() }}</p> }
      </form>
    }

    <section class="card">
      @if (loading()) {
        <p class="muted">Loading offers...</p>
      } @else if (offers().length === 0) {
        <p class="muted">No offers yet.</p>
      } @else {
        <table>
          <thead><tr><th>Offer</th><th>Window</th><th>Discount</th><th>Rooms</th><th>State</th>@if (auth.isStaff()) {<th></th>}</tr></thead>
          <tbody>
            @for (offer of offers(); track offer.id) {
              <tr>
                <td><strong>{{ offer.title }}</strong></td>
                <td class="muted">{{ offer.startDate | slice:0:10 }} to {{ offer.endDate | slice:0:10 }}</td>
                <td>{{ offer.discountPercentage }}%</td>
                <td class="muted">{{ offer.roomNumbers.length ? offer.roomNumbers.join(', ') : '—' }}</td>
                <td><span class="pill" [class.pill-approved]="offer.isActive">{{ offer.isActive ? 'Active' : 'Paused' }}</span></td>
                @if (auth.isStaff()) {
                  <td class="row-actions">
                    <button class="ds-btn" type="button" (click)="toggle(offer)">{{ offer.isActive ? 'Pause' : 'Activate' }}</button>
                    @if (auth.isAdmin()) { <button class="ds-btn danger-btn" type="button" (click)="remove(offer)">Delete</button> }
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
export class OffersPage {
  private api = inject(Api);
  readonly auth = inject(AuthService);

  readonly offers = signal<Offer[]>([]);
  readonly rooms = signal<Room[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly error = signal('');

  form = { title: '', startDate: '', endDate: '', discountPercentage: 10 };

  constructor() {
    this.load();
    this.api.get<Paged<Room>>('/rooms', { pageSize: 100 }).subscribe((page) => this.rooms.set(page.items));
  }

  load() {
    this.loading.set(true);
    this.api.get<Paged<Offer>>('/offers', { pageSize: 50 }).subscribe({
      next: (page) => { this.offers.set(page.items); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
  }

  create() {
    if (!this.form.title || !this.form.startDate || !this.form.endDate) return;
    this.busy.set(true);
    this.error.set('');
    this.api.post<void>('/offers', {
      title: this.form.title,
      startDate: this.form.startDate,
      endDate: this.form.endDate,
      discountPercentage: Number(this.form.discountPercentage),
      roomIds: [],
    }).subscribe({
      next: () => { this.busy.set(false); this.form = { title: '', startDate: '', endDate: '', discountPercentage: 10 }; this.load(); },
      error: (err) => { this.busy.set(false); this.error.set(err?.error?.detail || 'The offer could not be created.'); },
    });
  }

  toggle(offer: Offer) {
    this.api.put<void>(`/offers/${offer.id}`, { isActive: !offer.isActive }).subscribe({ next: () => this.load() });
  }

  remove(offer: Offer) {
    this.api.del<void>(`/offers/${offer.id}`).subscribe({ next: () => this.load() });
  }
}
