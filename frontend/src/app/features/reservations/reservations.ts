import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { Api, Paged, Reservation, Room } from '../../core/api';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-reservations',
  imports: [FormsModule, DecimalPipe],
  template: `
    <h1>Reservations</h1>

    @if (!auth.isStaff()) {
      <form class="card inline-form" (ngSubmit)="book()">
        <h2>Book a stay</h2>
        <div class="ds-field">
          <label class="ds-label" for="room">Room</label>
          <select class="ds-input" id="room" name="room" [(ngModel)]="booking.roomId" required>
            <option value="">Choose a room</option>
            @for (room of rooms(); track room.id) {
              <option [value]="room.id">{{ room.roomNumber }} · {{ room.roomTypeName }} · {{ room.pricePerNight | number:'1.0-0' }}</option>
            }
          </select>
        </div>
        <div class="ds-field"><label class="ds-label">Check in</label><input class="ds-input" type="date" name="checkIn" [(ngModel)]="booking.checkIn" required></div>
        <div class="ds-field"><label class="ds-label">Nights</label><input class="ds-input" type="number" name="nights" min="1" [(ngModel)]="booking.nights" required></div>
        <div class="ds-btns"><button class="ds-btn ds-primary" [disabled]="busy()">Book</button></div>
        @if (error()) { <p class="err" role="alert">{{ error() }}</p> }
      </form>
    }

    <section class="card">
      @if (loading()) {
        <p class="muted">Loading reservations...</p>
      } @else if (reservations().length === 0) {
        <p class="muted">No reservations yet.</p>
      } @else {
        <table>
          <thead><tr><th>Guest</th><th>Rooms</th><th>Check in</th><th>Check out</th><th>Status</th><th>Total</th><th></th></tr></thead>
          <tbody>
            @for (reservation of reservations(); track reservation.id) {
              <tr>
                <td>{{ reservation.guestName || 'You' }}</td>
                <td>{{ reservation.roomNumbers.join(', ') }}</td>
                <td>{{ reservation.checkInDate }}</td>
                <td>{{ reservation.checkOutDate }}</td>
                <td><span class="pill" [class.pill-approved]="reservation.status === 'Confirmed'">{{ reservation.status }}</span></td>
                <td>{{ reservation.totalPrice | number:'1.0-0' }}</td>
                <td class="row-actions">
                  @if (reservation.status !== 'Cancelled') {
                    <button class="ds-btn" type="button" (click)="cancel(reservation)">Cancel</button>
                  }
                </td>
              </tr>
            }
          </tbody>
        </table>
      }
    </section>
  `,
})
export class ReservationsPage {
  private api = inject(Api);
  readonly auth = inject(AuthService);

  readonly reservations = signal<Reservation[]>([]);
  readonly rooms = signal<Room[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly error = signal('');

  booking = { roomId: '', checkIn: '', nights: 2 };

  constructor() {
    this.load();
    this.api.get<Paged<Room>>('/rooms', { pageSize: 100 }).subscribe((page) => this.rooms.set(page.items));
  }

  load() {
    this.loading.set(true);
    this.api.get<Paged<Reservation>>('/reservations', { pageSize: 50 }).subscribe({
      next: (page) => { this.reservations.set(page.items); this.loading.set(false); },
      error: () => { this.loading.set(false); this.error.set('Reservations could not be loaded.'); },
    });
  }

  book() {
    if (!this.booking.roomId || !this.booking.checkIn) return;
    this.busy.set(true);
    this.error.set('');
    this.api.post<void>('/reservations', {
      roomIds: [this.booking.roomId],
      checkInDate: this.booking.checkIn,
      stayDays: Number(this.booking.nights),
    }).subscribe({
      next: () => { this.busy.set(false); this.booking = { roomId: '', checkIn: '', nights: 2 }; this.load(); },
      error: (err) => { this.busy.set(false); this.error.set(err?.error?.detail || 'The booking failed.'); },
    });
  }

  cancel(reservation: Reservation) {
    this.api.post<void>(`/reservations/${reservation.id}/cancel`).subscribe({
      next: () => this.load(),
      error: (err) => this.error.set(err?.error?.detail || 'The cancellation failed.'),
    });
  }
}
