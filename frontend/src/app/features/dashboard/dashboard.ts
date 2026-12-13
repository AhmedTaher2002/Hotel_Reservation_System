import { Component, computed, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Api, Feedback, Offer, Paged, Reservation, Room } from '../../core/api';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DecimalPipe],
  template: `
    <section class="hero-banner">
      <h1 class="hero-h">Good day, {{ auth.me()?.name }}</h1>
      <p>Here is where the hotel stands right now.</p>
    </section>

    <div class="qa-tiles">
      <a class="qa-tile" style="--c:#1e4e8c" routerLink="/rooms"><i class="fa-solid fa-bed" aria-hidden="true"></i>Rooms</a>
      <a class="qa-tile" style="--c:#194073" routerLink="/reservations"><i class="fa-solid fa-calendar-check" aria-hidden="true"></i>Reservations</a>
      <a class="qa-tile" style="--c:#c58a1a" routerLink="/offers"><i class="fa-solid fa-tags" aria-hidden="true"></i>Offers</a>
      @if (auth.isStaff()) {
        <a class="qa-tile" style="--c:#1e4e8c" routerLink="/feedback"><i class="fa-solid fa-comment-dots" aria-hidden="true"></i>Reviews</a>
      }
    </div>

    <div class="tiles">
      <article class="tile" data-tile="val"><h2>{{ rooms().length }}</h2><p>Rooms</p></article>
      <article class="tile" data-tile="sales"><h2>{{ reservations().length }}</h2><p>{{ auth.isStaff() ? 'Reservations' : 'Your stays' }}</p></article>
      <article class="tile" data-tile="month"><h2>{{ activeOffers() }}</h2><p>Active offers</p></article>
      @if (auth.isStaff()) {
        <article class="tile" data-tile="avg"><h2>{{ averageRating() }}</h2><p>Average review</p></article>
      }
    </div>

    <section class="card">
      <h2>Latest reservations</h2>
      @if (loading()) {
        <p class="muted">Loading...</p>
      } @else if (reservations().length === 0) {
        <p class="muted">No reservations yet.</p>
      } @else {
        <table>
          <thead><tr><th>Guest</th><th>Rooms</th><th>Check in</th><th>Check out</th><th>Status</th><th>Total</th></tr></thead>
          <tbody>
            @for (reservation of reservations().slice(0, 5); track reservation.id) {
              <tr>
                <td>{{ reservation.guestName || 'You' }}</td>
                <td>{{ reservation.roomNumbers.join(', ') }}</td>
                <td>{{ reservation.checkInDate }}</td>
                <td>{{ reservation.checkOutDate }}</td>
                <td><span class="pill" [class.pill-approved]="reservation.status === 'Confirmed'">{{ reservation.status }}</span></td>
                <td>{{ reservation.totalPrice | number:'1.0-0' }}</td>
              </tr>
            }
          </tbody>
        </table>
      }
    </section>
  `,
})
export class DashboardPage {
  private api = inject(Api);
  readonly auth = inject(AuthService);

  readonly rooms = signal<Room[]>([]);
  readonly reservations = signal<Reservation[]>([]);
  readonly offers = signal<Offer[]>([]);
  readonly reviews = signal<Feedback[]>([]);
  readonly loading = signal(true);

  readonly activeOffers = computed(() => this.offers().filter((offer) => offer.isActive).length);
  readonly averageRating = computed(() => {
    const rated = this.reviews();
    if (rated.length === 0) return '--';
    return (rated.reduce((sum, review) => sum + review.rating, 0) / rated.length).toFixed(1);
  });

  constructor() {
    this.api.get<Paged<Room>>('/rooms', { pageSize: 100 }).subscribe((page) => this.rooms.set(page.items));
    this.api.get<Paged<Reservation>>('/reservations', { pageSize: 10 }).subscribe({
      next: (page) => { this.reservations.set(page.items); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
    this.api.get<Paged<Offer>>('/offers', { pageSize: 50 }).subscribe((page) => this.offers.set(page.items));
    if (this.auth.isStaff()) {
      this.api.get<Paged<Feedback>>('/feedbacks', { pageSize: 50 }).subscribe((page) => this.reviews.set(page.items));
    }
  }
}
